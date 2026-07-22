using System;
using System.Data;
using System.Data.OleDb;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class Checkout : Page
    {
        protected global::System.Web.UI.WebControls.HyperLink lnkBreadcrumbAd;
        protected global::System.Web.UI.WebControls.Panel pnlError;
        protected global::System.Web.UI.WebControls.Label lblError;
        protected global::System.Web.UI.WebControls.TextBox txtCardHolder;
        protected global::System.Web.UI.WebControls.TextBox txtCardNumber;
        protected global::System.Web.UI.WebControls.TextBox txtShippingAddress;
        protected global::System.Web.UI.WebControls.DropDownList ddlExpMonth;
        protected global::System.Web.UI.WebControls.DropDownList ddlExpYear;
        protected global::System.Web.UI.WebControls.TextBox txtCVV;
        protected global::System.Web.UI.WebControls.Button btnPay;
        protected global::System.Web.UI.WebControls.Image imgAd;
        protected global::System.Web.UI.WebControls.Label lblAdTitle;
        protected global::System.Web.UI.WebControls.Label lblCity;
        protected global::System.Web.UI.WebControls.Label lblSellerName;
        protected global::System.Web.UI.WebControls.Label lblOriginalPrice;
        protected global::System.Web.UI.WebControls.Label lblTotalPrice;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Authentication check
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                PopulateExpirationYears();
                LoadOrderSummary();
            }
        }

        private void PopulateExpirationYears()
        {
            int currentYear = DateTime.Now.Year;
            for (int i = 0; i <= 10; i++)
            {
                string yearStr = (currentYear + i).ToString();
                ddlExpYear.Items.Add(new ListItem(yearStr, yearStr));
            }
            ddlExpYear.Items.Insert(0, new ListItem("Year", ""));
        }

        private void LoadOrderSummary()
        {
            string idStr = Request.QueryString["id"];
            int adId;
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out adId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            try
            {
                string query = @"
                    SELECT a.AdId, a.Title, a.Price, a.ImageUrl, a.City, a.IsSold, a.UserId as SellerUserId,
                           c.CategoryId, c.CategoryName, u.FullName 
                    FROM (Ads a
                    INNER JOIN Categories c ON a.CategoryId = c.CategoryId)
                    INNER JOIN Users u ON a.UserId = u.UserId
                    WHERE a.AdId = ?";

                OleDbParameter[] parameters = new OleDbParameter[]
                {
                    new OleDbParameter("?", adId)
                };

                DataTable dt = DbHelper.ExecuteDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    bool isSold = Convert.ToBoolean(row["IsSold"]);
                    int sellerUserId = Convert.ToInt32(row["SellerUserId"]);
                    int categoryId = Convert.ToInt32(row["CategoryId"]);
                    int currentUserId = Convert.ToInt32(Session["UserId"]);

                    // Validation checks: Is Sold? Is Category supported? Is owner trying to buy?
                    if (isSold || (categoryId != 3 && categoryId != 4 && categoryId != 5) || currentUserId == sellerUserId)
                    {
                        Response.Redirect("~/AdDetails.aspx?id=" + adId);
                        return;
                    }

                    // Bind page elements
                    lblAdTitle.Text = row["Title"].ToString();
                    lblCity.Text = row["City"].ToString();
                    lblSellerName.Text = row["FullName"].ToString();
                    
                    double price = Convert.ToDouble(row["Price"]);
                    string formattedPrice = string.Format("{0:N2} TL", price);
                    lblOriginalPrice.Text = formattedPrice;
                    lblTotalPrice.Text = formattedPrice;

                    string imageUrl = row["ImageUrl"].ToString();
                    imgAd.ImageUrl = string.IsNullOrEmpty(imageUrl) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : imageUrl;

                    // Breadcrumb link
                    lnkBreadcrumbAd.Text = row["Title"].ToString();
                    lnkBreadcrumbAd.NavigateUrl = "~/AdDetails.aspx?id=" + adId;
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading order summary: " + ex.Message);
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            string idStr = Request.QueryString["id"];
            int adId;
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out adId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            string cardHolder = txtCardHolder.Text.Trim();
            string cardNumber = txtCardNumber.Text.Replace(" ", "").Trim();
            string expMonth = ddlExpMonth.SelectedValue;
            string expYear = ddlExpYear.SelectedValue;
            string cvv = txtCVV.Text.Trim();
            string shippingAddress = txtShippingAddress.Text.Trim();

            // Simple payment details validation
            if (string.IsNullOrEmpty(cardHolder) || string.IsNullOrEmpty(cardNumber) || 
                string.IsNullOrEmpty(expMonth) || string.IsNullOrEmpty(expYear) || string.IsNullOrEmpty(cvv) ||
                string.IsNullOrEmpty(shippingAddress))
            {
                lblError.Text = "Please fill in all credit card and shipping address fields.";
                pnlError.Visible = true;
                return;
            }

            if (cardNumber.Length < 15 || cardNumber.Length > 16)
            {
                lblError.Text = "Please enter a valid 15 or 16 digit card number.";
                pnlError.Visible = true;
                return;
            }

            if (cvv.Length != 3)
            {
                lblError.Text = "Please enter a valid 3-digit security code (CVV).";
                pnlError.Visible = true;
                return;
            }

            try
            {
                int currentUserId = Convert.ToInt32(Session["UserId"]);
                int sellerUserId = 0;
                double price = 0;

                // 1. Fetch details again to get values & check sold status before finalizing
                string detailsQuery = "SELECT UserId, Price, IsSold FROM Ads WHERE AdId = ?";
                using (OleDbConnection conn = new OleDbConnection(DbHelper.GetConnectionString()))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(detailsQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = adId;
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool alreadySold = Convert.ToBoolean(reader["IsSold"]);
                                if (alreadySold)
                                {
                                    lblError.Text = "This item has already been sold.";
                                    pnlError.Visible = true;
                                    return;
                                }

                                sellerUserId = Convert.ToInt32(reader["UserId"]);
                                price = Convert.ToDouble(reader["Price"]);
                            }
                            else
                            {
                                Response.Redirect("~/Default.aspx");
                                return;
                            }
                        }
                    }

                    // 2. Insert Order and Update Ad Status within same connection session
                    string insertOrderQuery = @"
                        INSERT INTO Orders (AdId, BuyerUserId, SellerUserId, OrderDate, PaymentStatus, PaymentId, TotalPrice, ShippingAddress) 
                        VALUES (?, ?, ?, Now(), ?, ?, ?, ?)";
                    
                    string mockPaymentId = "PAY-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
                    string paymentStatus = "SUCCESS";

                    using (OleDbCommand cmdOrder = new OleDbCommand(insertOrderQuery, conn))
                    {
                        cmdOrder.Parameters.Add("?", OleDbType.Integer).Value = adId;
                        cmdOrder.Parameters.Add("?", OleDbType.Integer).Value = currentUserId;
                        cmdOrder.Parameters.Add("?", OleDbType.Integer).Value = sellerUserId;
                        cmdOrder.Parameters.Add("?", OleDbType.VarWChar).Value = paymentStatus;
                        cmdOrder.Parameters.Add("?", OleDbType.VarWChar).Value = mockPaymentId;
                        cmdOrder.Parameters.Add("?", OleDbType.Double).Value = price;
                        cmdOrder.Parameters.Add("?", OleDbType.VarWChar).Value = shippingAddress;

                        cmdOrder.ExecuteNonQuery();
                    }

                    // Update Ad as Sold
                    using (OleDbCommand cmdAd = new OleDbCommand("UPDATE Ads SET IsSold = True WHERE AdId = ?", conn))
                    {
                        cmdAd.Parameters.Add("?", OleDbType.Integer).Value = adId;
                        cmdAd.ExecuteNonQuery();
                    }

                    // Retrieve OrderId
                    int orderId = 0;
                    using (OleDbCommand cmdIdentity = new OleDbCommand("SELECT @@IDENTITY", conn))
                    {
                        object identityObj = cmdIdentity.ExecuteScalar();
                        if (identityObj != null)
                        {
                            orderId = Convert.ToInt32(identityObj);
                        }
                    }

                    if (orderId > 0)
                    {
                        // Redirect to success invoice page
                        Response.Redirect("~/OrderSuccess.aspx?orderId=" + orderId);
                    }
                    else
                    {
                        lblError.Text = "An error occurred during order insertion.";
                        pnlError.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Payment processing error: " + ex.Message;
                pnlError.Visible = true;
            }
        }
    }
}
