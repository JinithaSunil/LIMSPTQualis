using LIMS.DAL;
using LIMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LIMS
{
    public partial class PTQualisMaster : System.Web.UI.MasterPage
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ToString());
        string constr = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        DataAccessLayer dal = new DataAccessLayer();
        DAL.CM _cm = new DAL.CM();
        public decimal TimeDifference { get; private set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("===== MASTER PAGE START =====");

            System.Diagnostics.Debug.WriteLine(
                "Session ID: " + Session.SessionID);

            System.Diagnostics.Debug.WriteLine(
                "Email: " + Convert.ToString(Session["Email"]));

            System.Diagnostics.Debug.WriteLine(
                "UserID: " + Convert.ToString(Session["UserID"]));

            System.Diagnostics.Debug.WriteLine(
                "OrganizationID: " + Convert.ToString(Session["OrganizationID"]));

            System.Diagnostics.Debug.WriteLine(
                "Session Keys: " + Session.Count);

            if (Session["TimeDifference"] == null)
            {
                int organizationID = Convert.ToInt32(
                    Session["OrganizationID"]);

                TimeDifference = _cm.GetTimeDifference(organizationID);

                Session["TimeDifference"] = TimeDifference;
            }
            else
            {
                TimeDifference = Convert.ToDecimal(
                    Session["TimeDifference"]);
            }
            CM.TimeDifference = Convert.ToDecimal(Session["TimeDifference"]);

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddDays(-1));
            Response.Cache.SetNoStore();

            try
            {
                if (Session["Email"] == null)
                {
                    Response.Redirect("Login.aspx");
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    LoadUserRoles();
                    if (!IsPostBack)
                    {
                        int userID =Convert.ToInt32(Session["UserID"]);
                        string str1 = @"SELECT * FROM Employees e
                                        INNER JOIN Users u ON u.employeeID = e.ID
                                        Where u.UserID ='" + userID + "' ";

                        SqlDataAdapter sda = new SqlDataAdapter(str1, con);
                        con.Open();
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            var cem = Session["Email"].ToString();
                            var fem = dt.Rows[0]["Email"].ToString();

                            if (cem != fem)
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert(' Session Expired!! '); </script>");
                                Response.Redirect("Login.aspx");
                            }

                            if (cem == fem)
                            {
                                if (Session["RoleID"] == null)
                                {
                                    Response.Redirect("Login.aspx");
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Role Not Getting'); setTimeout(function() { window.location = 'Login.aspx'; }, 100); </script>");
                                }
                                else
                                {
                                    DynamicMenuRepeater.DataSource = FetchMenuItemsFromDatabase(Session["RoleID"].ToString());
                                    DynamicMenuRepeater.DataBind();

                                    List<SMTPDataModel> SMTPGetDataList = dal.SMTPDataListDisplay();
                                    if (SMTPGetDataList == null)
                                    {
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('No active SMTP records found.'); </script>");
                                    }
                                    else
                                    {
                                        foreach (var item in SMTPGetDataList)
                                        {
                                            var port = item.SMTP_PORT;
                                            Session["SMTP_PORT"] = item.SMTP_PORT;
                                            Session["SMTP_NAME"] = item.SMTP_NAME;
                                            Session["SMTP_EMAIL"] = item.SMTP_EMAIL;
                                            Session["SMTP_PASSWORD"] = item.SMTP_PASSWORD;
                                            Session["SMTP_URL"] = item.SMTP_URL;
                                            Session["FROM_EMAIL"] = item.SMTP_EMAIL;
                                            Session["Project_URL"] = item.SMTP_URL;
                                            Session["WebsiteURL"] = item.WebsiteURL;
                                        }
                                    }


                                    lblUserName.Text = Session["EmployeeName"].ToString();
                                    lblUserEmail.Text = Session["Email"].ToString();

                                    //if (dt.Rows[0]["CompanyLogo"].ToString().Length > 1)
                                    //{
                                    //    var IMG1 = dt.Rows[0]["CompanyLogo"].ToString();
                                    //    imagePreview.ImageUrl = Session["WebsiteURL"].ToString() + "/UploadImages/" + IMG1;
                                    //    imagePreview1.ImageUrl = Session["WebsiteURL"].ToString() + "/UploadImages/" + IMG1;
                                    //}
                                    //else
                                    //{
                                    //    imagePreview.ImageUrl = "assets/images/DefaultProfilePic.png";
                                    //    imagePreview1.ImageUrl = "assets/images/logo-icon.png";
                                    //}
                                }
                            }
                        }
                        con.Close();
                        


                    }
                }
                base.OnInit(e);
            }
            catch (Exception ex)
            {
                if (!(ex is System.Threading.ThreadAbortException))
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script> alert('Error: " + ex.Message.Replace("'", "\\'") + "'); </script>");
                }
            }
        }
        public List<Models.MenuItem> FetchMenuItemsFromDatabase(string roleId)
        {
            Dictionary<int, Models.MenuItem> menuMap = new Dictionary<int, Models.MenuItem>();

            using (SqlConnection connection = new SqlConnection(constr))
            {
                string query = @"SELECT * 
                         FROM Menus ms 
                         INNER JOIN IconTB itb ON itb.IconId = ms.MenuIcon";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                // -------- PASS 1: Load menus ----------
                while (reader.Read())
                {
                    string[] roleIds = reader["RoleId"].ToString().Split(',');

                    if (!roleIds.Contains(roleId))
                        continue;

                    int menuId = Convert.ToInt32(reader["MenuId"]);

                    if (!menuMap.ContainsKey(menuId))
                    {
                        menuMap[menuId] = new Models.MenuItem
                        {
                            MenuId = menuId,
                            ParentMenuId = Convert.ToInt32(reader["ParentMenuId"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            Url = reader["Url"].ToString(),
                            RoleId = reader["RoleId"].ToString(),
                            MenuIcon = reader["MenuIcon"].ToString(),
                            Position = Convert.ToInt32(reader["Position"]),
                            IconId = Convert.ToInt32(reader["IconId"]),
                            IconName = reader["IconName"].ToString(),
                            IconClassName = reader["IconClassName"].ToString(),
                            OpenInNewTab = Convert.ToBoolean(reader["OpenInNewTab"]),
                            SubItems = new List<Models.MenuItem>()
                        };
                    }
                }
                reader.Close();
            }

            // -------- PASS 2: Build hierarchy ----------
            List<Models.MenuItem> menuItems = new List<Models.MenuItem>();

            foreach (var item in menuMap.Values)
            {
                if (item.ParentMenuId == 0)
                {
                    menuItems.Add(item);
                }
                else if (menuMap.ContainsKey(item.ParentMenuId))
                {
                    menuMap[item.ParentMenuId].SubItems.Add(item);
                }
            }

            // -------- Sorting ----------
            menuItems = menuItems.OrderBy(x => x.Position).ToList();
            foreach (var menu in menuItems)
            {
                menu.SubItems = menu.SubItems.OrderBy(x => x.Position).ToList();
            }

            return menuItems;
        }
        protected bool HasActiveChild(List<LIMS.Models.MenuItem> items)
        {
            if (items == null || !items.Any())
                return false;

            string currentPath = Request.Path.ToLower();

            foreach (var item in items)
            {
                if (IsCurrentPage(item.Url))
                    return true;

                if (item.SubItems != null && item.SubItems.Any())
                {
                    if (item.SubItems.Any(subItem => IsCurrentPage(subItem.Url)))
                        return true;
                }
            }
            return false;
        }

        protected bool IsCurrentPage(string url)
        {
            if (string.IsNullOrEmpty(url) || url == "javascript:void(0);")
                return false;

            string currentPath = Request.Path.ToLower();

            if (!string.IsNullOrEmpty(url))
            {
                url = url.ToLower();

                if (currentPath.Contains("://"))
                    currentPath = new Uri(currentPath).AbsolutePath;
                if (url.Contains("://"))
                    url = new Uri(url).AbsolutePath;

                string currentPage = System.IO.Path.GetFileName(currentPath);
                string urlPage = System.IO.Path.GetFileName(url);

                return currentPage.Equals(urlPage, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        private void LoadUserRoles()
        {
            phRoles.Controls.Clear();
            string EmployeeID = Session["EmployeeID"].ToString();
            string activeRole = Session["ActiveRole"].ToString();

            DataTable dt = _cm.GetUserRolesNew(EmployeeID);
            if (dt.Rows.Count == 1)
            {
                phSwitchRoleSection.Visible = false;
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    string roleName = row["RoleName"].ToString();
                    string roleID = row["RoleID"].ToString();
                    string department = row["DeptCode"].ToString();

                    LinkButton lb = new LinkButton();
                    lb.Text = roleName;
                    lb.CommandArgument = roleID + "|" + roleName + "|" + department;
                    lb.CssClass = "role-menu";
                    lb.Click += ChangeRole_Click;

                    if (roleName == activeRole)
                    {
                        lb.Text = "<i class='material-icons' style='font-size:10px;'>check</i> " + roleName +"-"+ department;
                    }
                    else
                    {
                        lb.Text = "<i class='material-icons' style='font-size:10px;'>fiber_manual_record</i> " + roleName + "-" + department;
                    }

                    lb.Attributes["style"] = "display:block;padding:10px 15px;color:#333;text-decoration:none;";

                    phRoles.Controls.Add(lb);
                }
            }

        }
        protected void ChangeRole_Click(object sender, EventArgs e)
        {
            LinkButton lb = (LinkButton)sender;

            string[] roleData = lb.CommandArgument.Split('|');

            string roleID = roleData[0];
            string roleName = roleData[1];
            string department = roleData[2];

            Session["RoleID"] = roleID;
            Session["ActiveRole"] = roleName;
            Session["Department"] = department;
            Response.Redirect(Request.RawUrl);
        }
       
    }

}
