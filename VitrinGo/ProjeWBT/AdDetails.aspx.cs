using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class AdDetails : Page
    {
        protected global::System.Web.UI.WebControls.HyperLink hlCategory;
        protected global::System.Web.UI.WebControls.Label lblBreadcrumbTitle;
        protected global::System.Web.UI.WebControls.Panel pnlNotFound;
        protected global::System.Web.UI.WebControls.PlaceHolder phContent;
        protected global::System.Web.UI.WebControls.Label lblTitle;
        protected global::System.Web.UI.WebControls.Label lblAdId;
        protected global::System.Web.UI.WebControls.Label lblDate;
        protected global::System.Web.UI.WebControls.Label lblViews;
        protected global::System.Web.UI.WebControls.Image imgAd;
        protected global::System.Web.UI.WebControls.Label lblDescription;
        protected global::System.Web.UI.WebControls.Label lblPrice;
        protected global::System.Web.UI.WebControls.Label lblCategory;
        protected global::System.Web.UI.WebControls.Label lblCity;
        protected global::System.Web.UI.WebControls.Label lblAvatarLetter;
        protected global::System.Web.UI.WebControls.Label lblSellerName;
        protected global::System.Web.UI.HtmlControls.HtmlAnchor btnContactPhone;
        protected global::System.Web.UI.WebControls.Label lblPhone;
        protected global::System.Web.UI.WebControls.HyperLink lnkBuyNow;
        protected global::System.Web.UI.WebControls.Panel pnlSoldOut;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdDetails();
            }
        }

        private void LoadAdDetails()
        {
            string idStr = Request.QueryString["id"];
            int adId;
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out adId))
            {
                phContent.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            try
            {
                string query = @"
                    SELECT a.AdId, a.Title, a.Description, a.Price, a.ImageUrl, a.City, a.CreatedDate, a.IsSold, a.UserId as SellerUserId,
                           c.CategoryId, c.CategoryName, u.FullName, u.Phone 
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
                    phContent.Visible = true;
                    pnlNotFound.Visible = false;

                    DataRow row = dt.Rows[0];

                    // Bind Labels
                    lblTitle.Text = row["Title"].ToString();
                    lblAdId.Text = row["AdId"].ToString();
                    lblDate.Text = string.Format("{0:MMM dd, yyyy}", row["CreatedDate"]);
                    lblDescription.Text = row["Description"].ToString();
                    lblPrice.Text = string.Format("{0:N2} TL", row["Price"]);
                    lblCategory.Text = row["CategoryName"].ToString();
                    lblCity.Text = row["City"].ToString();
                    lblSellerName.Text = row["FullName"].ToString();
                    
                    string phone = row["Phone"].ToString();
                    lblPhone.Text = phone;
                    btnContactPhone.HRef = "tel:" + phone.Replace(" ", "");

                    // Image
                    string imageUrl = row["ImageUrl"].ToString();
                    imgAd.ImageUrl = string.IsNullOrEmpty(imageUrl) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : imageUrl;

                    // Breadcrumbs
                    lblBreadcrumbTitle.Text = row["Title"].ToString();
                    hlCategory.Text = row["CategoryName"].ToString();
                    hlCategory.NavigateUrl = "Default.aspx?category=" + row["CategoryId"].ToString();

                    // Avatar Letter
                    string sellerName = row["FullName"].ToString();
                    lblAvatarLetter.Text = !string.IsNullOrEmpty(sellerName) ? sellerName.Substring(0, 1).ToUpper() : "?";

                    // iyzico Buy Now Button Logic for Categories 3, 4, 5
                    bool isSold = Convert.ToBoolean(row["IsSold"]);
                    int sellerUserId = Convert.ToInt32(row["SellerUserId"]);
                    int categoryId = Convert.ToInt32(row["CategoryId"]);

                    if (isSold)
                    {
                        pnlSoldOut.Visible = true;
                        lnkBuyNow.Visible = false;
                    }
                    else if (categoryId == 3 || categoryId == 4 || categoryId == 5)
                    {
                        // Check if user is logged in
                        if (Session["UserId"] != null)
                        {
                            int currentUserId = Convert.ToInt32(Session["UserId"]);
                            if (currentUserId != sellerUserId)
                            {
                                lnkBuyNow.NavigateUrl = "~/Checkout.aspx?id=" + adId;
                                lnkBuyNow.Visible = true;
                            }
                        }
                        else
                        {
                            // Redirect to login first with returnUrl
                            lnkBuyNow.NavigateUrl = "~/Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl);
                            lnkBuyNow.Visible = true;
                        }
                    }
                }
                else
                {
                    phContent.Visible = false;
                    pnlNotFound.Visible = true;
                }
            }
            catch (Exception ex)
            {
                phContent.Visible = false;
                pnlNotFound.Visible = true;
                System.Diagnostics.Debug.WriteLine("Error loading ad details: " + ex.Message);
            }
        }
    }
}
