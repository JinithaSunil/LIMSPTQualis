using System;
using System.Web.Routing;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using LIMS.DAL;
using Syncfusion.Licensing;
using System.IO;
using System.Diagnostics;

namespace LIMS
{
	public class Global : System.Web.HttpApplication
    {
        public static readonly string SyncfusionLicenseKey = "Ngo9BigBOggjHTQxAR8/V1JAaF5cX2pCd1p/TH5YfUNzdUVEY1ZUTXxaS1ZhSXxVdkJgWX1dcnJWRGFVUER9XEY=";
        public class LoggedUser
		{
			public string EmployeeName { get; set; }
			public string UserName { get; set; }
			public DateTime LoginTime { get; set; }
			public DateTime LastActivity { get; set; }
		}
		public static List<LoggedUser> LoggedUsers = new List<LoggedUser>();
        //protected void Application_AcquireRequestState(object sender, EventArgs e)
        //{
        //	if (HttpContext.Current.Session != null &&
        //		HttpContext.Current.Session["UserName"] != null)
        //	{
        //		string user = HttpContext.Current.Session["UserName"].ToString();

        //		lock (LoggedUsers)
        //		{
        //			var u = LoggedUsers.FirstOrDefault(x => x.UserName == user);
        //			if (u != null)
        //			{
        //				u.LastActivity = DateTime.Now;
        //			}
        //		}
        //	}
        //	try
        //	{
        //		string userId = "";
        //		string userName = "";

        //		if (Session != null)
        //		{
        //			userId = Convert.ToString(Session["UserID"]);
        //			userName = Convert.ToString(Session["UserName"]);
        //		}

        //		System.IO.File.AppendAllText(
        //			@"C:\inetpub\logs\requests.log",
        //			DateTime.Now +
        //			" | " + Request.RawUrl +
        //			" | " + userId +
        //			" : " + userName +
        //			Environment.NewLine);
        //	}
        //	catch { }
        //}
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session != null)
                {
                    var s = HttpContext.Current.Session;

                    string logPath = HttpContext.Current.Server.MapPath(
                        "~/App_Data/session-debug.log");

                    string log =
                          DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                          " | URL: " + Request.RawUrl +
                          " | SessionID: " + s.SessionID +
                          " | Count: " + s.Count +
                          " | UserID: " + Convert.ToString(s["UserID"]) +
                          " | ProcessID: " +
                          System.Diagnostics.Process.GetCurrentProcess().Id +
                          " | AppDomainID: " +
                          AppDomain.CurrentDomain.Id +
                          Environment.NewLine;

                    File.AppendAllText(logPath, log);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }
        protected void Application_Start(object sender, EventArgs e) 		
		{
            SyncfusionLicenseProvider.RegisterLicense(SyncfusionLicenseKey);
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            try
            {
                string log =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                    " | SESSION STARTED" +
                    " | URL: " + Request.RawUrl +
                    " | SessionID: " + Session.SessionID +
                    " | ProcessID: " +
                    System.Diagnostics.Process.GetCurrentProcess().Id +
                    " | AppDomainID: " +
                    AppDomain.CurrentDomain.Id +
                    Environment.NewLine;

                File.AppendAllText(
                    Server.MapPath("~/App_Data/session-debug.log"), log);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e) 
		{
			//System.IO.File.AppendAllText(
	  // @"C:\inetpub\logs\requests.log",
	  // DateTime.Now + " | " + Request.RawUrl + Environment.NewLine);
		}

		protected void Application_AuthenticateRequest(object sender, EventArgs e) 
		{

		}
        //protected void Application_Error(object sender, EventArgs e)
        //{
        //    Exception ex = Server.GetLastError();

        //    while (ex != null)
        //    {
        //        Response.Write("<hr/>");
        //        Response.Write("<b>" + ex.GetType().FullName + "</b><br/>");
        //        Response.Write(ex.Message + "<br/><br/>");
        //        Response.Write("<pre>" + ex.StackTrace + "</pre>");

        //        ex = ex.InnerException;
        //    }

        //    Response.End();
        //}
        //protected void Application_Error(object sender, EventArgs e)
        //{
        //	Exception ex = Server.GetLastError();

        //	string message = ex.Message;
        //	string stackTrace = ex.StackTrace;

        //	// For inner exception (very important)
        //	if (ex.InnerException != null)
        //	{
        //		message += " | Inner: " + ex.InnerException.Message;
        //	}
        //	Guid errorId = Guid.NewGuid();

        //	ErrorLogger.LogError(errorId, ex);

        //	Server.ClearError();

        //	Session["ErrorMessage"] = ex.Message + "," + ex.Source + "," + ex.StackTrace;
        //          string logPath = Server.MapPath("~/ErrorLog/ApplicationErrors.txt");

        //          message =
        //              "Date: " + DateTime.Now + Environment.NewLine +
        //              "URL: " + Request.Url + Environment.NewLine +
        //              "User: " + (Session?["UserName"] ?? "Anonymous") + Environment.NewLine +
        //              "Error: " + ex.Message + Environment.NewLine +
        //              "StackTrace: " + ex.StackTrace + Environment.NewLine +
        //              "InnerException: " + ex.InnerException?.ToString() + Environment.NewLine +
        //              "--------------------------------------------------" +
        //              Environment.NewLine;

        //          File.AppendAllText(logPath, message);

        //          //Response.Redirect("~/Error.aspx?id=" + errorId);
        //      }
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();

            if (ex == null)
                return;

            Guid errorId = Guid.NewGuid();

            // Find nested ASP.NET parser exception
            Exception currentEx = ex;
            HttpParseException parseEx = null;

            while (currentEx != null)
            {
                parseEx = currentEx as HttpParseException;

                if (parseEx != null)
                    break;

                currentEx = currentEx.InnerException;
            }

            string fileName = "";
            int lineNumber = 0;

            // Get ASPX parser error location
            if (parseEx != null)
            {
                fileName = parseEx.VirtualPath;
                lineNumber = parseEx.Line;
            }
            else
            {
                // Get C# source file and line number
                StackTrace trace = new StackTrace(ex, true);

                foreach (StackFrame frame in trace.GetFrames() ?? new StackFrame[0])
                {
                    if (frame.GetFileLineNumber() > 0)
                    {
                        fileName = frame.GetFileName();
                        lineNumber = frame.GetFileLineNumber();
                        break;
                    }
                }
            }

            // Get username safely
            string userName = "Anonymous";

            try
            {
                HttpContext context = HttpContext.Current;

                if (context != null && context.Session != null)
                {
                    userName = Convert.ToString(context.Session["UserName"]);

                    if (string.IsNullOrWhiteSpace(userName))
                        userName = "Anonymous";
                }
            }
            catch
            {
                userName = "Session Unavailable";
            }

            string logPath = Server.MapPath("~/ErrorLog/ApplicationErrors.txt");

            string message =
                "Error ID: " + errorId + Environment.NewLine +
                "Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
                "URL: " + (Request.Url != null ? Request.Url.ToString() : "") + Environment.NewLine +
                "User: " + userName + Environment.NewLine +
                "File: " + fileName + Environment.NewLine +
                "Line Number: " + lineNumber + Environment.NewLine +
                "Error: " + ex.Message + Environment.NewLine +
                "Exception Type: " + ex.GetType().FullName + Environment.NewLine +
                "StackTrace: " + ex.StackTrace + Environment.NewLine +
                "InnerException: " + (ex.InnerException != null ? ex.InnerException.ToString() : "None") + Environment.NewLine +
                "--------------------------------------------------" +
                Environment.NewLine;

            // Write error log
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                File.AppendAllText(logPath, message);
                ErrorLogger.LogError(errorId, ex);
                Server.ClearError();
            }
            catch
            {
                // Do not allow logging errors to replace original exception
            }

            // Database logging
            try
            {
                ErrorLogger.LogError(errorId, ex);
            }
            catch
            {
                // Continue even if database logging fails
            }

            // Clear original error
            Server.ClearError();

            // Store error message safely
            try
            {
                HttpContext context = HttpContext.Current;

                if (context != null && context.Session != null)
                {
                    context.Session["ErrorMessage"] = ex.Message;
                }
            }
            catch
            {
                // Session unavailable
            }

            // Optional:
            // Response.Redirect("~/Error.aspx?id=" + errorId);
        }
        void Session_End(object sender, EventArgs e)
		{
			string user = Session["UserName"] as string;
			lock (Global.LoggedUsers)
			{
				Global.LoggedUsers.RemoveAll(u => u.UserName == user);
			}
		}

		protected void Application_End(object sender, EventArgs e) 
		{

		}
	}
}