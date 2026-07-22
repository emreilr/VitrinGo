using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using ProjeWBT.Helpers;

namespace ProjeWBT
{
    public partial class _Default : Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtMainSearch;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.Panel pnlActiveFilter;
        protected global::System.Web.UI.WebControls.Label lblFilterInfo;
        protected global::System.Web.UI.WebControls.Repeater rptCategories;
        protected global::System.Web.UI.WebControls.PlaceHolder phShowcase;
        protected global::System.Web.UI.WebControls.Repeater rptFeaturedAds;
        protected global::System.Web.UI.WebControls.Literal litListTitle;
        protected global::System.Web.UI.WebControls.Panel pnlNoAds;
        protected global::System.Web.UI.WebControls.Repeater rptRecentAds;
        protected global::System.Web.UI.WebControls.DropDownList ddlCityFilter;
        protected global::System.Web.UI.WebControls.TextBox txtMinPrice;
        protected global::System.Web.UI.WebControls.TextBox txtMaxPrice;
        protected global::System.Web.UI.WebControls.DropDownList ddlSortBy;
        protected global::System.Web.UI.WebControls.CheckBox chkHideSold;
        protected global::System.Web.UI.WebControls.Button btnApplyFilters;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
                ProcessFilters();
            }
        }

        private void BindCategories()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("SELECT CategoryId, CategoryName, IconCss FROM Categories ORDER BY CategoryId ASC");
                rptCategories.DataSource = dt;
                rptCategories.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error binding categories: " + ex.Message);
            }
        }

        private void ProcessFilters()
        {
            string categoryIdStr = Request.QueryString["category"];
            string searchQuery = Request.QueryString["search"];
            string cityFilter = Request.QueryString["city"];
            string minPriceStr = Request.QueryString["minprice"];
            string maxPriceStr = Request.QueryString["maxprice"];
            string sortOrder = Request.QueryString["sort"];
            string hideSoldStr = Request.QueryString["hidesold"];

            // Sync controls on page load (if not a postback)
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(cityFilter)) ddlCityFilter.SelectedValue = cityFilter;
                if (!string.IsNullOrEmpty(minPriceStr)) txtMinPrice.Text = minPriceStr;
                if (!string.IsNullOrEmpty(maxPriceStr)) txtMaxPrice.Text = maxPriceStr;
                if (!string.IsNullOrEmpty(sortOrder)) ddlSortBy.SelectedValue = sortOrder;
                if (!string.IsNullOrEmpty(hideSoldStr)) chkHideSold.Checked = hideSoldStr.ToLower() == "true";
            }

            bool hasCategoryFilter = !string.IsNullOrEmpty(categoryIdStr);
            bool hasSearchFilter = !string.IsNullOrEmpty(searchQuery);
            bool hasCityFilter = !string.IsNullOrEmpty(cityFilter);
            bool hasMinPriceFilter = !string.IsNullOrEmpty(minPriceStr);
            bool hasMaxPriceFilter = !string.IsNullOrEmpty(maxPriceStr);
            bool hasSortFilter = !string.IsNullOrEmpty(sortOrder) && sortOrder != "date_desc";
            bool hasHideSoldFilter = !string.IsNullOrEmpty(hideSoldStr) && hideSoldStr.ToLower() == "true";

            bool isFilteringActive = hasCategoryFilter || hasSearchFilter || hasCityFilter || 
                                     hasMinPriceFilter || hasMaxPriceFilter || hasSortFilter || hasHideSoldFilter;

            if (isFilteringActive)
            {
                phShowcase.Visible = false; // Hide featured showcase when filtering
                pnlActiveFilter.Visible = true;

                string filterText = "";
                string sqlQuery = @"
                    SELECT a.AdId, a.Title, a.Price, a.ImageUrl, a.City, a.CreatedDate, a.IsSold, c.CategoryName 
                    FROM Ads a
                    INNER JOIN Categories c ON a.CategoryId = c.CategoryId
                    WHERE 1 = 1";

                System.Collections.Generic.List<OleDbParameter> paramList = new System.Collections.Generic.List<OleDbParameter>();

                if (hasCategoryFilter)
                {
                    sqlQuery += " AND a.CategoryId = ?";
                    paramList.Add(new OleDbParameter("?", Convert.ToInt32(categoryIdStr)));

                    // Get category name for filter label
                    object catName = DbHelper.ExecuteScalar(
                        "SELECT CategoryName FROM Categories WHERE CategoryId = ?", 
                        new OleDbParameter("?", Convert.ToInt32(categoryIdStr)));
                    if (catName != null)
                    {
                        filterText += "Category: " + catName.ToString() + " | ";
                    }
                }

                if (hasSearchFilter)
                {
                    sqlQuery += " AND (a.Title LIKE ? OR a.Description LIKE ?)";
                    string searchPattern = "%" + searchQuery + "%";
                    paramList.Add(new OleDbParameter("?", searchPattern));
                    paramList.Add(new OleDbParameter("?", searchPattern));
                    
                    filterText += "Search: \"" + searchQuery + "\" | ";
                    
                    // Sync the main search textbox value
                    if (!IsPostBack) txtMainSearch.Text = searchQuery;
                }

                if (hasCityFilter)
                {
                    sqlQuery += " AND a.City = ?";
                    paramList.Add(new OleDbParameter("?", cityFilter));
                    filterText += "Location: " + cityFilter + " | ";
                }

                double minPrice;
                if (hasMinPriceFilter && double.TryParse(minPriceStr, out minPrice))
                {
                    sqlQuery += " AND a.Price >= ?";
                    paramList.Add(new OleDbParameter("?", minPrice));
                    filterText += "Min: " + minPriceStr + " TL | ";
                }

                double maxPrice;
                if (hasMaxPriceFilter && double.TryParse(maxPriceStr, out maxPrice))
                {
                    sqlQuery += " AND a.Price <= ?";
                    paramList.Add(new OleDbParameter("?", maxPrice));
                    filterText += "Max: " + maxPriceStr + " TL | ";
                }

                if (hasHideSoldFilter)
                {
                    sqlQuery += " AND a.IsSold = False";
                    filterText += "Available Only | ";
                }

                if (hasSortFilter)
                {
                    string sortLabel = "Newest First";
                    if (sortOrder == "date_asc") sortLabel = "Oldest First";
                    else if (sortOrder == "price_asc") sortLabel = "Price: Low to High";
                    else if (sortOrder == "price_desc") sortLabel = "Price: High to Low";
                    filterText += "Sort: " + sortLabel + " | ";
                }

                if (filterText.EndsWith(" | "))
                {
                    filterText = filterText.Substring(0, filterText.Length - 3);
                }

                // Add sorting clause
                string orderClause = " ORDER BY a.AdId DESC";
                if (!string.IsNullOrEmpty(sortOrder))
                {
                    switch (sortOrder.ToLower())
                    {
                        case "date_asc":
                            orderClause = " ORDER BY a.AdId ASC";
                            break;
                        case "price_asc":
                            orderClause = " ORDER BY a.Price ASC";
                            break;
                        case "price_desc":
                            orderClause = " ORDER BY a.Price DESC";
                            break;
                        case "date_desc":
                        default:
                            orderClause = " ORDER BY a.AdId DESC";
                            break;
                    }
                }
                sqlQuery += orderClause;

                DataTable dt = DbHelper.ExecuteDataTable(sqlQuery, paramList.ToArray());
                
                lblFilterInfo.Text = filterText;
                litListTitle.Text = "Filter & Search Results";

                rptRecentAds.DataSource = dt;
                rptRecentAds.DataBind();

                pnlNoAds.Visible = dt.Rows.Count == 0;
            }
            else
            {
                phShowcase.Visible = true;
                pnlActiveFilter.Visible = false;
                litListTitle.Text = "Recent Listings";
                
                BindFeaturedAds();
                BindRecentAds();
            }
        }

        private void BindFeaturedAds()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(@"
                    SELECT TOP 8 AdId, Title, Price, ImageUrl, City, CreatedDate, IsSold 
                    FROM Ads 
                    WHERE IsFeatured = True 
                    ORDER BY AdId DESC");
                
                rptFeaturedAds.DataSource = dt;
                rptFeaturedAds.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error binding featured ads: " + ex.Message);
            }
        }

        private void BindRecentAds()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(@"
                    SELECT TOP 20 a.AdId, a.Title, a.Price, a.ImageUrl, a.City, a.CreatedDate, a.IsSold, c.CategoryName 
                    FROM Ads a
                    INNER JOIN Categories c ON a.CategoryId = c.CategoryId
                    ORDER BY a.AdId DESC");
                
                rptRecentAds.DataSource = dt;
                rptRecentAds.DataBind();

                pnlNoAds.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error binding recent ads: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtMainSearch.Text.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                Response.Redirect("~/Default.aspx?search=" + Server.UrlEncode(query));
            }
            else
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            string categoryIdStr = Request.QueryString["category"];
            string searchQuery = Request.QueryString["search"];

            string city = ddlCityFilter.SelectedValue;
            string minPrice = txtMinPrice.Text.Trim();
            string maxPrice = txtMaxPrice.Text.Trim();
            string sortBy = ddlSortBy.SelectedValue;
            bool hideSold = chkHideSold.Checked;

            System.Collections.Generic.List<string> urlParts = new System.Collections.Generic.List<string>();
            
            if (!string.IsNullOrEmpty(categoryIdStr)) urlParts.Add("category=" + Server.UrlEncode(categoryIdStr));
            if (!string.IsNullOrEmpty(searchQuery)) urlParts.Add("search=" + Server.UrlEncode(searchQuery));
            if (!string.IsNullOrEmpty(city)) urlParts.Add("city=" + Server.UrlEncode(city));
            if (!string.IsNullOrEmpty(minPrice)) urlParts.Add("minprice=" + Server.UrlEncode(minPrice));
            if (!string.IsNullOrEmpty(maxPrice)) urlParts.Add("maxprice=" + Server.UrlEncode(maxPrice));
            if (!string.IsNullOrEmpty(sortBy)) urlParts.Add("sort=" + Server.UrlEncode(sortBy));
            if (hideSold) urlParts.Add("hidesold=true");

            string redirectUrl = "~/Default.aspx";
            if (urlParts.Count > 0)
            {
                redirectUrl += "?" + string.Join("&", urlParts);
            }
            Response.Redirect(redirectUrl);
        }
    }
}