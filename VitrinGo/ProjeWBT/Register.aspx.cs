using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class Register : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlError;
        protected global::System.Web.UI.WebControls.Label lblError;
        protected global::System.Web.UI.WebControls.Panel pnlSuccess;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.TextBox txtUsername;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.TextBox txtPasswordConfirm;
        protected global::System.Web.UI.WebControls.Button btnRegister;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string passwordConfirm = txtPasswordConfirm.Text;

            // Basic checks
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || 
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || 
                string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please fill in all fields.";
                pnlError.Visible = true;
                return;
            }

            if (password != passwordConfirm)
            {
                lblError.Text = "Passwords do not match.";
                pnlError.Visible = true;
                return;
            }

            try
            {
                // Check if username or email already exists (OleDb positional parameters)
                string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = ? OR Email = ?";
                OleDbParameter[] checkParams = new OleDbParameter[]
                {
                    new OleDbParameter("?", username),
                    new OleDbParameter("?", email)
                };

                int count = Convert.ToInt32(DbHelper.ExecuteScalar(checkUserQuery, checkParams));
                if (count > 0)
                {
                    lblError.Text = "This username or email address is already in use.";
                    pnlError.Visible = true;
                    return;
                }

                // Insert User
                string hashedPassword = DbHelper.HashPassword(password);
                string insertQuery = @"
                    INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, CreatedDate) 
                    VALUES (?, ?, ?, ?, ?, Now())";

                OleDbParameter[] insertParams = new OleDbParameter[]
                {
                    new OleDbParameter("?", username),
                    new OleDbParameter("?", hashedPassword),
                    new OleDbParameter("?", email),
                    new OleDbParameter("?", fullName),
                    new OleDbParameter("?", phone)
                };

                int rowsAffected = DbHelper.ExecuteNonQuery(insertQuery, insertParams);

                if (rowsAffected > 0)
                {
                    pnlError.Visible = false;
                    pnlSuccess.Visible = true;
                    btnRegister.Enabled = false;

                    // Automatically redirect to login after a delay
                    ScriptManager.RegisterStartupScript(this, GetType(), "redirect", "setTimeout(function(){ window.location.href='Login.aspx'; }, 2000);", true);
                }
                else
                {
                    lblError.Text = "Registration failed. Please try again.";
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
