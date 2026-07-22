using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class Login : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlError;
        protected global::System.Web.UI.WebControls.Label lblError;
        protected global::System.Web.UI.WebControls.TextBox txtUsername;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.Button btnLogin;

        protected void Page_Load(object sender, EventArgs e)
        {
            // If already logged in, redirect to home
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please fill in all fields.";
                pnlError.Visible = true;
                return;
            }

            try
            {
                string hashedPassword = DbHelper.HashPassword(password);
                string query = "SELECT UserId, Username, FullName FROM Users WHERE Username = ? AND PasswordHash = ?";
                
                OleDbParameter[] parameters = new OleDbParameter[]
                {
                    new OleDbParameter("?", username),
                    new OleDbParameter("?", hashedPassword)
                };

                DataTable dt = DbHelper.ExecuteDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    Session["UserId"] = row["UserId"];
                    Session["Username"] = row["Username"];
                    Session["FullName"] = row["FullName"];

                    // Redirect to return url if present, otherwise to home page
                    string returnUrl = Request.QueryString["returnUrl"];
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        Response.Redirect(returnUrl);
                    }
                    else
                    {
                        Response.Redirect("~/Default.aspx");
                    }
                }
                else
                {
                    lblError.Text = "Invalid username or password.";
                    pnlError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "A system error occurred: " + ex.Message;
                pnlError.Visible = true;
            }
        }
    }
}
