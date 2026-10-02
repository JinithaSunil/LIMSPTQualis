using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class TemplateUpload : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ToString());
        string constr = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DAL.CM _cm = new DAL.CM();

        /* Add ViewState properties to maintain search state across postbacks */
        private string CurrentSearchTerm
        {
            get { return ViewState["SearchTerm"] as string ?? string.Empty; }
            set { ViewState["SearchTerm"] = value; }
        }
        private string CurrentDepartment
        {
            get { return ViewState["Department"] as string ?? string.Empty; }
            set { ViewState["Department"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["RoleId"] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                string roleId = Session["RoleId"].ToString();
                string currentPageUrl = HttpContext.Current.Request.Url.AbsolutePath;
                string pageName = System.IO.Path.GetFileName(currentPageUrl);
                LoadDepartments();
                BindGridView();
            }
        }

        private void LoadDepartments()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
            string query = "SELECT DepartmentID, DepartmentName FROM Department WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlDepartment.DataSource = dt;
                        ddlDepartment.DataTextField = "DepartmentName";
                        ddlDepartment.DataValueField = "DepartmentID";
                        ddlDepartment.DataBind();
                        ddlDepartment.Items.Insert(0, new ListItem("--Select Department--", ""));
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", $"alert('Error loading departments: {ex.Message.Replace("'", "\\'")}');", true);
                    }
                }
            }
        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentSearchTerm = txtSearch.Text.Trim();
            CurrentDepartment = ddlDepartment.SelectedItem.Value;
            BindGridView(CurrentSearchTerm, CurrentDepartment);
        }

        private void BindGridView(string searchTerm = "", string departmentId = "")
        {
            using (SqlConnection connection = new SqlConnection(constr))
            {
                string query = @"SELECT * FROM ReportList rl
                                 INNER JOIN Department d ON d.DepartmentID = rl.DepartmentId
                                 WHERE rl.isActive = 1 AND rl.FormType = 'Record'";

                List<string> conditions = new List<string>();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    conditions.Add("rl.ReportName LIKE @SearchTerm");
                }

                if (!string.IsNullOrEmpty(departmentId)
                    && departmentId != "--Select Department--"
                    && int.TryParse(departmentId, out int deptId))
                {
                    conditions.Add("d.DepartmentID = @DepartmentID");
                }

                // Append with AND (not WHERE) since base query already has WHERE
                if (conditions.Count > 0)
                {
                    query += " AND " + string.Join(" AND ", conditions);
                }

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    }

                    if (!string.IsNullOrEmpty(departmentId)
                        && departmentId != "--Select Department--"
                        && int.TryParse(departmentId, out int deptId2))
                    {
                        command.Parameters.AddWithValue("@DepartmentID", deptId2);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentSearchTerm = txtSearch.Text.Trim();
            CurrentDepartment = ddlDepartment.SelectedItem.Text;
            BindGridView(CurrentSearchTerm, CurrentDepartment);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            CurrentSearchTerm = string.Empty;
            CurrentDepartment = string.Empty;
            ddlDepartment.SelectedIndex = 0;
            txtSearch.Text = "";
            BindGridView();
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            // Pass the current search parameters to maintain filter during pagination
            BindGridView(CurrentSearchTerm, CurrentDepartment);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ItemEdit")
            {
                //int clausesID = Convert.ToInt32(e.CommandArgument);
                string[] arguments = e.CommandArgument.ToString().Split(';');
                string ReportID = arguments[0];
                string DepartmentID = arguments[1];
                string encodedEventID = Convert.ToBase64String(Encoding.UTF8.GetBytes(ReportID));
                string encodedEventID1 = Convert.ToBase64String(Encoding.UTF8.GetBytes(DepartmentID));
                Response.Redirect($"EditTemplateUpload.aspx?rpt={encodedEventID}&dpt={encodedEventID1}");
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            int departmentId;
            if (!int.TryParse(ddlDepartment.SelectedItem?.Value, out departmentId) || departmentId == 0)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Department Not selectd!');</script>");
                return;
            }

            string RecordTemplateName = "";
            DataTable dt = _cm.GetDepartments(departmentId);
            if (dt.Rows.Count > 0)
            {
                RecordTemplateName = dt.Rows[0]["Template"].ToString();
                if (RecordTemplateName == "")
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('No template available for this department.');</script>");
                }
                else
                {
                    string fileName = RecordTemplateName;
                    string filePath = Server.MapPath("~/InputFiles/" + fileName);
                    if (System.IO.File.Exists(filePath))
                    {
                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                        Response.TransmitFile(filePath);
                        Response.End();
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('File not found on server!');</script>");
                    }
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Department Data not found!');</script>");
            }

        }

    }
}