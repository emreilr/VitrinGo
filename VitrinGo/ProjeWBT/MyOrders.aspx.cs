using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class MyOrders : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlNoPurchases;
        protected global::System.Web.UI.WebControls.PlaceHolder phPurchases;
        protected global::System.Web.UI.WebControls.Repeater rptPurchases;
        protected global::System.Web.UI.WebControls.Panel pnlNoSales;
        protected global::System.Web.UI.WebControls.PlaceHolder phSales;
        protected global::System.Web.UI.WebControls.Repeater rptSales;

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
                LoadPurchases();
                LoadSales();
            }
        }

        private void LoadPurchases()
        {
            try
            {
                int currentUserId = Convert.ToInt32(Session["UserId"]);

                // Correct nested joins for MS Access OLEDB
                string query = @"
                    SELECT o.OrderId, o.AdId, o.OrderDate, o.TotalPrice, o.PaymentId, o.ShippingAddress,
                           a.Title, a.ImageUrl, c.CategoryName, u.FullName as SellerName
                    FROM (((Orders o
                    INNER JOIN Ads a ON o.AdId = a.AdId)
                    INNER JOIN Categories c ON a.CategoryId = c.CategoryId)
                    INNER JOIN Users u ON o.SellerUserId = u.UserId)
                    WHERE o.BuyerUserId = ?
                    ORDER BY o.OrderId DESC";

                OleDbParameter[] parameters = new OleDbParameter[]
                {
                    new OleDbParameter("?", currentUserId)
                };

                DataTable dt = DbHelper.ExecuteDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptPurchases.DataSource = dt;
                    rptPurchases.DataBind();
                    phPurchases.Visible = true;
                    pnlNoPurchases.Visible = false;
                }
                else
                {
                    phPurchases.Visible = false;
                    pnlNoPurchases.Visible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading purchases: " + ex.Message);
                phPurchases.Visible = false;
                pnlNoPurchases.Visible = true;
            }
        }

        private void LoadSales()
        {
            try
            {
                int currentUserId = Convert.ToInt32(Session["UserId"]);

                // Correct nested joins for MS Access OLEDB
                string query = @"
                    SELECT o.OrderId, o.AdId, o.OrderDate, o.TotalPrice, o.PaymentId, o.ShippingAddress,
                           a.Title, a.ImageUrl, c.CategoryName, u.FullName as BuyerName
                    FROM (((Orders o
                    INNER JOIN Ads a ON o.AdId = a.AdId)
                    INNER JOIN Categories c ON a.CategoryId = c.CategoryId)
                    INNER JOIN Users u ON o.BuyerUserId = u.UserId)
                    WHERE o.SellerUserId = ?
                    ORDER BY o.OrderId DESC";

                OleDbParameter[] parameters = new OleDbParameter[]
                {
                    new OleDbParameter("?", currentUserId)
                };

                DataTable dt = DbHelper.ExecuteDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptSales.DataSource = dt;
                    rptSales.DataBind();
                    phSales.Visible = true;
                    pnlNoSales.Visible = false;
                }
                else
                {
                    phSales.Visible = false;
                    pnlNoSales.Visible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading sales: " + ex.Message);
                phSales.Visible = false;
                pnlNoSales.Visible = true;
            }
        }
    }
}
