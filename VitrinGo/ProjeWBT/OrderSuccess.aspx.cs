using System;
using System.Data;
using System.Data.OleDb;
using System.Web;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class OrderSuccess : Page
    {
        protected global::System.Web.UI.WebControls.Label lblOrderId;
        protected global::System.Web.UI.WebControls.Label lblPaymentId;
        protected global::System.Web.UI.WebControls.Label lblOrderDate;
        protected global::System.Web.UI.WebControls.Label lblProductTitle;
        protected global::System.Web.UI.WebControls.Label lblSellerName;
        protected global::System.Web.UI.WebControls.Label lblTotalAmount;
        protected global::System.Web.UI.WebControls.Label lblShippingAddress;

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
                LoadOrderReceipt();
            }
        }

        private void LoadOrderReceipt()
        {
            string orderIdStr = Request.QueryString["orderId"];
            int orderId;
            if (string.IsNullOrEmpty(orderIdStr) || !int.TryParse(orderIdStr, out orderId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            try
            {
                int currentUserId = Convert.ToInt32(Session["UserId"]);

                string query = @"
                    SELECT o.OrderId, o.PaymentId, o.OrderDate, o.TotalPrice, o.ShippingAddress,
                           a.Title as ProductTitle, u.FullName as SellerName 
                    FROM ((Orders o
                    INNER JOIN Ads a ON o.AdId = a.AdId)
                    INNER JOIN Users u ON o.SellerUserId = u.UserId)
                    WHERE o.OrderId = ? AND o.BuyerUserId = ?";

                OleDbParameter[] parameters = new OleDbParameter[]
                {
                    new OleDbParameter("?", orderId),
                    new OleDbParameter("?", currentUserId)
                };

                DataTable dt = DbHelper.ExecuteDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblOrderId.Text = row["OrderId"].ToString();
                    lblPaymentId.Text = row["PaymentId"].ToString();
                    lblOrderDate.Text = string.Format("{0:MMM dd, yyyy HH:mm}", row["OrderDate"]);
                    lblProductTitle.Text = row["ProductTitle"].ToString();
                    lblSellerName.Text = row["SellerName"].ToString();
                    lblShippingAddress.Text = HttpUtility.HtmlEncode(row["ShippingAddress"].ToString()).Replace("\n", "<br/>");
                    lblTotalAmount.Text = string.Format("{0:N2} TL", row["TotalPrice"]);
                }
                else
                {
                    // If order not found or doesn't belong to buyer
                    Response.Redirect("~/Default.aspx");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading success invoice receipt: " + ex.Message);
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}
