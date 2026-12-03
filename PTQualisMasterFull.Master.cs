using LIMS.DAL;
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
    public partial class PTQualisMasterFull : System.Web.UI.MasterPage
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["CM"].ToString());
        string date = DateTime.Today.ToString("dd-MMM-yyyy");
        string time = DateTime.Now.ToString("h:mm:ss tt");
        string CreateDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string UpdateDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        DAL.CM _cm = new DAL.CM();
        string constr = ConfigurationManager.ConnectionStrings["CM"].ConnectionString;
        //DataAccessLayer dal = new DataAccessLayer();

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


            try
            {
                if (Session["UserID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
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
                                   
                                }
                            }
                        }
                        con.Close();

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

        private void RedirectToLogin()
        {
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }


        public List<Models.MenuItem> FetchMenuItemsFromDatabase(string roleId)
        {
            List<Models.MenuItem> menuItems = new List<Models.MenuItem>();

            using (SqlConnection connection = new SqlConnection(constr))
            {
                /*string query = "SELECT [MenuId], [ParentMenuId], [Title], [Description], [Url], [RoleId], [MenuIcon], [Position] FROM [Menus]";*/
                string query = "SELECT * FROM Menus ms INNER JOIN IconTB itb ON itb.IconId = ms.MenuIcon";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                Dictionary<int, Models.MenuItem> menuMap = new Dictionary<int, Models.MenuItem>();
                while (reader.Read())
                {
                    string[] roleIds = reader["RoleId"].ToString().Split(',');

                    /* Check if the desired roleId exists in the roleIds list*/
                    if (roleIds.Contains(roleId))
                    {
                        Models.MenuItem menuItem = new Models.MenuItem
                        {
                            MenuId = Convert.ToInt32(reader["MenuId"]),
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

                            SubItems = new List<Models.MenuItem>()
                        };

                        int menuId = menuItem.MenuId;
                        int parentMenuId = menuItem.ParentMenuId;

                        if (!menuMap.ContainsKey(menuId))
                        {
                            menuMap.Add(menuId, menuItem);
                        }
                        else
                        {
                            menuMap[menuId] = menuItem;
                        }

                        if (parentMenuId == 0)
                        {
                            menuItems.Add(menuItem);
                        }
                        else
                        {
                            if (menuMap.ContainsKey(parentMenuId))
                            {
                                menuMap[parentMenuId].SubItems.Add(menuItem);
                            }
                        }
                    }
                }

                reader.Close();
            }

            // Sort the top-level menu items by position
            menuItems = menuItems.OrderBy(item => item.Position).ToList();

            // Sort the sub-items of each top-level menu item by position
            foreach (var menuItem in menuItems)
            {
                menuItem.SubItems = menuItem.SubItems.OrderBy(subItem => subItem.Position).ToList();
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
        public decimal GetTimeDifference()
        {
            return Session["TimeDifference"] != null
                ? Convert.ToDecimal(Session["TimeDifference"])
                : 0;
        }

    }

}
