using System;
using System.IO;
using System.Data;
using System.Data.OleDb;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class AddAd : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlError;
        protected global::System.Web.UI.WebControls.Label lblError;
        protected global::System.Web.UI.WebControls.Panel pnlSuccess;
        protected global::System.Web.UI.WebControls.TextBox txtTitle;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.TextBox txtPrice;
        protected global::System.Web.UI.WebControls.TextBox txtCity;
        protected global::System.Web.UI.WebControls.FileUpload fuImage;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.CheckBox chkIsFeatured;
        protected global::System.Web.UI.WebControls.Button btnSubmit;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Authentication check
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindCategoryDropdown();
            }
        }

        private void BindCategoryDropdown()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryId ASC");
                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryId";
                ddlCategory.DataBind();

                ddlCategory.Items.Insert(0, new ListItem("Select Category...", ""));
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading categories: " + ex.Message;
                pnlError.Visible = true;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string categoryIdStr = ddlCategory.SelectedValue;
            string priceStr = txtPrice.Text.Trim();
            string city = txtCity.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool isFeatured = chkIsFeatured.Checked;
            int userId = Convert.ToInt32(Session["UserId"]);

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(categoryIdStr) || 
                string.IsNullOrEmpty(priceStr) || string.IsNullOrEmpty(city) || 
                string.IsNullOrEmpty(description))
            {
                lblError.Text = "Please fill in all required fields.";
                pnlError.Visible = true;
                return;
            }

            double price;
            if (!double.TryParse(priceStr, out price))
            {
                lblError.Text = "Please enter a valid price.";
                pnlError.Visible = true;
                return;
            }

            string imageUrl = "";

            try
            {
                // File upload handling
                if (fuImage.HasFile)
                {
                    string fileExtension = Path.GetExtension(fuImage.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".jfif" || fileExtension == ".png")
                    {
                        // Ensure size is under 5MB (5 * 1024 * 1024 bytes)
                        if (fuImage.PostedFile.ContentLength <= 5242880)
                        {
                            // Ensure Uploads folder exists
                            string uploadDir = Server.MapPath("~/Uploads/");
                            if (!Directory.Exists(uploadDir))
                            {
                                Directory.CreateDirectory(uploadDir);
                            }

                            string uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                            string savePath = Path.Combine(uploadDir, uniqueFileName);
                            
                            fuImage.SaveAs(savePath);
                            imageUrl = "/Uploads/" + uniqueFileName;
                        }
                        else
                        {
                            lblError.Text = "File size must be under 5MB.";
                            pnlError.Visible = true;
                            return;
                        }
                    }
                    else
                    {
                        lblError.Text = "Only JPG, JPEG, JFIF, and PNG files are accepted.";
                        pnlError.Visible = true;
                        return;
                    }
                }
                else
                {
                    // Fallback default image link (Unsplash search or default placeholder)
                    imageUrl = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80";
                }

                // Insert into Access Database using OleDb Connection
                using (OleDbConnection conn = new OleDbConnection(DbHelper.GetConnectionString()))
                {
                    conn.Open();

                    string insertQuery = @"
                        INSERT INTO Ads (Title, [Description], Price, ImageUrl, CategoryId, UserId, City, CreatedDate, IsFeatured) 
                        VALUES (?, ?, ?, ?, ?, ?, ?, Now(), ?)";

                    int newAdId = 0;

                    using (OleDbCommand cmd = new OleDbCommand(insertQuery, conn))
                    {
                        // Parameters must be in the exact order as they appear in the query with explicit OLEDB Types
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = title;
                        cmd.Parameters.Add("?", OleDbType.LongVarWChar).Value = description;
                        cmd.Parameters.Add("?", OleDbType.Double).Value = price;
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = imageUrl;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(categoryIdStr);
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = userId;
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = city;
                        cmd.Parameters.Add("?", OleDbType.Boolean).Value = isFeatured;

                        cmd.ExecuteNonQuery();
                    }

                    // Query identity in the same connection session
                    using (OleDbCommand cmdIdentity = new OleDbCommand("SELECT @@IDENTITY", conn))
                    {
                        object result = cmdIdentity.ExecuteScalar();
                        if (result != null)
                        {
                            newAdId = Convert.ToInt32(result);
                        }
                    }

                    if (newAdId > 0)
                    {
                        pnlError.Visible = false;
                        pnlSuccess.Visible = true;
                        btnSubmit.Enabled = false;

                        ScriptManager.RegisterStartupScript(this, GetType(), "redirect", "setTimeout(function(){ window.location.href='AdDetails.aspx?id=" + newAdId + "'; }, 2000);", true);
                    }
                    else
                    {
                        lblError.Text = "An error occurred while publishing the ad.";
                        pnlError.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "System error: " + ex.Message;
                pnlError.Visible = true;
            }
        }
    }
}
