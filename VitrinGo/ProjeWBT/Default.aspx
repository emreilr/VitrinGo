<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ProjeWBT._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <!-- Hero Search Section -->
    <div class="hero-search-section shadow-sm" id="search">
        <h1 class="hero-search-title">Discover Your <span>Dream Home, Car, or Product</span></h1>
        <p class="lead text-light opacity-75">Easily find and contact sellers among thousands of classified advertisements</p>
        <div class="hero-search-box mt-4">
            <i class="fa-solid fa-magnifying-glass search-icon"></i>
            <asp:TextBox ID="txtMainSearch" runat="server" CssClass="form-control" placeholder="What are you looking for? (Keyword, ad ID, or brand)"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" CssClass="btn-search" Text="Search" OnClick="btnSearch_Click" />
        </div>
    </div>

    <!-- Active Filters Alert -->
    <asp:Panel ID="pnlActiveFilter" runat="server" Visible="false" CssClass="alert alert-info d-flex justify-content-between align-items-center mb-4 shadow-sm" style="border-radius: 12px; border: none; background: #e0f2fe; color: #0369a1;">
        <div>
            <i class="fa-solid fa-filter me-2"></i>
            <asp:Label ID="lblFilterInfo" runat="server" Font-Bold="true"></asp:Label>
        </div>
        <a href="Default.aspx" class="btn btn-sm btn-outline-info border-0" style="color: #0369a1;"><i class="fa-solid fa-times-circle"></i> Clear Filters</a>
    </asp:Panel>

    <!-- Categories Grid Section -->
    <div class="category-list-wrapper" id="categories">
        <h2 class="category-title"><i class="fa-solid fa-tags"></i> Categories</h2>
        <div class="category-grid">
            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <a href="Default.aspx?category=<%# Eval("CategoryId") %>" class="category-item">
                        <i class="<%# Eval("IconCss") %> category-icon"></i>
                        <span class="category-name"><%# Eval("CategoryName") %></span>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- Ad Space and Main Content -->
    <div class="row">
        <div class="col-lg-9">
            <!-- Showcase / Vitrin Section (Shown only if no filters are active) -->
            <asp:PlaceHolder ID="phShowcase" runat="server">
                <div class="showcase-section">
                    <div class="showcase-header">
                        <h2 class="showcase-title"><i class="fa-solid fa-fire text-warning"></i> Featured Showcase</h2>
                    </div>
                    <div class="ad-grid">
                        <asp:Repeater ID="rptFeaturedAds" runat="server">
                            <ItemTemplate>
                                <a href="AdDetails.aspx?id=<%# Eval("AdId") %>" class="ad-card">
                                    <div class="ad-card-badge">Featured</div>
                                    <%# Convert.ToBoolean(Eval("IsSold")) ? "<div class='sold-badge'>SOLD</div>" : "" %>
                                    <div class="ad-card-img-wrapper">
                                        <img src='<%# string.IsNullOrEmpty(Eval("ImageUrl").ToString()) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : Eval("ImageUrl") %>' class="ad-card-img" alt='<%# Eval("Title") %>' />
                                    </div>
                                    <div class="ad-card-body">
                                        <h3 class="ad-card-title"><%# Eval("Title") %></h3>
                                        <div class="ad-card-price"><%# string.Format("{0:N2} TL", Eval("Price")) %></div>
                                    </div>
                                    <div class="ad-card-footer">
                                        <span><i class="fa-solid fa-location-dot"></i> <%# Eval("City") %></span>
                                        <span><%# string.Format("{0:MM/dd/yyyy}", Eval("CreatedDate")) %></span>
                                    </div>
                                </a>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </asp:PlaceHolder>

            <!-- Inline banner ad between Showcase and Recent Listings -->
            <div class="ad-banner-wrapper">
                <div class="ad-banner ad-banner-728">
                    <!-- Google AdSense Code -->
                    <ins class="adsbygoogle"
                         style="display:block"
                         data-ad-client="ca-pub-1234567890123456"
                         data-ad-slot="1000000003"
                         data-ad-format="auto"
                         data-full-width-responsive="true"></ins>
                    <script>
                         (adsbygoogle = window.adsbygoogle || []).push({});
                    </script>

                    <!-- Local Fake Ad Fallback (Visible locally) -->
                    <a href="MyOrders.aspx" class="local-ad-fallback local-ad-fallback-728" style="background: linear-gradient(135deg, #6366f1 0%, #4338ca 100%);">
                        <div class="local-ad-content">
                            <i class="fa-solid fa-shield-halved local-ad-icon" style="color: #c7d2fe;"></i>
                            <div class="local-ad-text">
                                <h5 class="local-ad-title">Secure Payments via iyzico</h5>
                                <p class="local-ad-desc">Shop with complete peace of mind. Your money is protected by secure escrow.</p>
                            </div>
                        </div>
                        <span class="local-ad-btn">My Orders</span>
                    </a>
                </div>
            </div>

            <!-- Recent Listings Section -->
            <div class="showcase-section">
                <div class="showcase-header">
                    <h2 class="showcase-title"><i class="fa-solid fa-list-ul"></i> <asp:Literal ID="litListTitle" runat="server" Text="Recent Listings"></asp:Literal></h2>
                </div>
                
                <!-- Filtering & Sorting Bar -->
                <div class="filter-bar p-3 mb-4 bg-white border rounded shadow-sm" style="border-radius: 12px; border: 1px solid var(--border);">
                    <div class="row g-3 align-items-end">
                        <!-- City Filter -->
                        <div class="col-lg-2 col-md-4 col-sm-6">
                            <label class="form-label font-weight-600 style-xs text-muted mb-1"><i class="fa-solid fa-location-dot"></i> Location</label>
                            <asp:DropDownList ID="ddlCityFilter" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Value="" Text="All Locations"></asp:ListItem>
                                <asp:ListItem Value="London" Text="London"></asp:ListItem>
                                <asp:ListItem Value="New York" Text="New York"></asp:ListItem>
                                <asp:ListItem Value="Los Angeles" Text="Los Angeles"></asp:ListItem>
                                <asp:ListItem Value="Chicago" Text="Chicago"></asp:ListItem>
                                <asp:ListItem Value="Houston" Text="Houston"></asp:ListItem>
                                <asp:ListItem Value="Miami" Text="Miami"></asp:ListItem>
                                <asp:ListItem Value="Boston" Text="Boston"></asp:ListItem>
                                <asp:ListItem Value="San Francisco" Text="San Francisco"></asp:ListItem>
                                <asp:ListItem Value="Seattle" Text="Seattle"></asp:ListItem>
                                <asp:ListItem Value="Austin" Text="Austin"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <!-- Price Min -->
                        <div class="col-lg-2 col-md-4 col-sm-3">
                            <label class="form-label font-weight-600 style-xs text-muted mb-1"><i class="fa-solid fa-tags"></i> Min Price (TL)</label>
                            <asp:TextBox ID="txtMinPrice" runat="server" CssClass="form-control form-control-sm" type="number" placeholder="Min Price"></asp:TextBox>
                        </div>
                        
                        <!-- Price Max -->
                        <div class="col-lg-2 col-md-4 col-sm-3">
                            <label class="form-label font-weight-600 style-xs text-muted mb-1"><i class="fa-solid fa-tags"></i> Max Price (TL)</label>
                            <asp:TextBox ID="txtMaxPrice" runat="server" CssClass="form-control form-control-sm" type="number" placeholder="Max Price"></asp:TextBox>
                        </div>
                        
                        <!-- Sort By -->
                        <div class="col-lg-2 col-md-4 col-sm-6">
                            <label class="form-label font-weight-600 style-xs text-muted mb-1"><i class="fa-solid fa-arrow-down-sort-alpha"></i> Sort By</label>
                            <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Value="date_desc" Text="Newest First"></asp:ListItem>
                                <asp:ListItem Value="date_asc" Text="Oldest First"></asp:ListItem>
                                <asp:ListItem Value="price_asc" Text="Price: Low to High"></asp:ListItem>
                                <asp:ListItem Value="price_desc" Text="Price: High to Low"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <!-- Hide Sold Checkbox -->
                        <div class="col-lg-2 col-md-4 col-sm-6 d-flex align-items-center mb-md-2" style="padding-bottom: 6px;">
                            <div class="form-check">
                                <asp:CheckBox ID="chkHideSold" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label font-weight-600 style-xs text-muted" for="MainContent_chkHideSold" style="user-select: none; cursor: pointer;">
                                    Hide Sold Items
                                </label>
                            </div>
                        </div>

                        <!-- Filter Action Buttons -->
                        <div class="col-lg-2 col-md-4 col-sm-6 d-flex gap-2">
                            <asp:Button ID="btnApplyFilters" runat="server" CssClass="btn btn-warning btn-sm w-100 font-weight-700 text-dark" style="border-radius: 6px; font-weight:700; height: 31px;" Text="Apply Filters" OnClick="btnApplyFilters_Click" />
                            <a href="Default.aspx" class="btn btn-outline-secondary btn-sm w-100 font-weight-600 d-flex align-items-center justify-content-center" style="border-radius: 6px; height: 31px;"><i class="fa-solid fa-rotate-left me-1"></i> Reset</a>
                        </div>
                    </div>
                </div>
                
                <asp:Panel ID="pnlNoAds" runat="server" Visible="false" CssClass="text-center py-5 bg-white border rounded shadow-sm" style="border-radius: 12px;">
                    <i class="fa-solid fa-box-open fa-3x text-muted mb-3"></i>
                    <p class="text-muted fs-5 mb-0">No listings found matching your search criteria.</p>
                </asp:Panel>

                <div class="listing-table-container table-responsive">
                    <table class="listing-table table table-hover mb-0">
                        <thead>
                            <tr>
                                <th style="width: 100px;">Image</th>
                                <th>Ad Title</th>
                                <th style="width: 150px;">Price</th>
                                <th style="width: 180px;">Location</th>
                                <th style="width: 120px;">Date</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptRecentAds" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <a href="AdDetails.aspx?id=<%# Eval("AdId") %>">
                                                <img src='<%# string.IsNullOrEmpty(Eval("ImageUrl").ToString()) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : Eval("ImageUrl") %>' class="listing-thumb" alt='<%# Eval("Title") %>' />
                                            </a>
                                        </td>
                                        <td>
                                            <a href="AdDetails.aspx?id=<%# Eval("AdId") %>" class="listing-title d-block">
                                                <%# Eval("Title") %>
                                                <%# Convert.ToBoolean(Eval("IsSold")) ? "<span class='badge bg-danger ms-1 text-uppercase text-white' style='font-size: 0.65rem; padding: 2px 5px; border-radius: 4px;'>SOLD</span>" : "" %>
                                            </a>
                                            <small class="text-muted"><%# Eval("CategoryName") %></small>
                                        </td>
                                        <td>
                                            <strong class="text-primary"><%# string.Format("{0:N2} TL", Eval("Price")) %></strong>
                                        </td>
                                        <td>
                                            <span class="text-muted"><i class="fa-solid fa-location-dot"></i> <%# Eval("City") %></span>
                                        </td>
                                        <td>
                                            <span class="text-muted"><%# string.Format("{0:MM/dd/yyyy}", Eval("CreatedDate")) %></span>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Sidebar (Desktop only) -->
        <div class="col-lg-3 d-none d-lg-block">
            <div class="detail-sidebar-card shadow-sm border-0 bg-white" style="border-radius: 12px;">
                <h4 class="font-weight-700 mb-3" style="font-size: 1.1rem;"><i class="fa-solid fa-circle-question text-warning"></i> How to Post an Ad</h4>
                <p class="text-muted style-sm mb-3">Create an account and post your listing in minutes to reach millions of potential buyers.</p>
                <a href="AddAd.aspx" class="btn btn-warning w-100 py-2 font-weight-700 text-dark" style="border-radius: 8px; font-weight: 700;"><i class="fa-solid fa-plus-circle"></i> Post Ad Now</a>
            </div>

            <!-- Sidebar Square Ad Space -->
            <div class="ad-banner-wrapper">
                <div class="ad-banner ad-banner-300">
                    <!-- Google AdSense Code -->
                    <ins class="adsbygoogle"
                         style="display:block"
                         data-ad-client="ca-pub-1234567890123456"
                         data-ad-slot="1000000004"
                         data-ad-format="auto"
                         data-full-width-responsive="true"></ins>
                    <script>
                         (adsbygoogle = window.adsbygoogle || []).push({});
                    </script>

                    <!-- Local Fake Ad Fallback (Visible locally) -->
                    <a href="Register.aspx" class="local-ad-fallback local-ad-fallback-300" style="background: linear-gradient(135deg, #ec4899 0%, #be185d 100%);">
                        <div class="local-ad-content">
                            <i class="fa-solid fa-gift local-ad-icon" style="color: #fbcfe8; font-size: 2.5rem;"></i>
                            <div class="local-ad-text">
                                <h5 class="local-ad-title">Join ClassifiedsWBT</h5>
                                <p class="local-ad-desc">Create your free account today and unlock exclusive member benefits, ad promotion, and direct seller chat.</p>
                            </div>
                        </div>
                        <span class="local-ad-btn">Sign Up Now</span>
                    </a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
