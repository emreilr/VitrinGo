<%@ Page Title="Ad Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdDetails.aspx.cs" Inherits="ProjeWBT.AdDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <!-- Breadcrumb -->
    <nav aria-label="breadcrumb" class="mb-4">
        <ol class="breadcrumb bg-transparent p-0 m-0">
            <li class="breadcrumb-item"><a href="Default.aspx" class="text-decoration-none text-warning"><i class="fa-solid fa-house"></i> Home</a></li>
            <li class="breadcrumb-item"><asp:HyperLink ID="hlCategory" runat="server" CssClass="text-decoration-none text-muted"></asp:HyperLink></li>
            <li class="breadcrumb-item active" aria-current="page"><asp:Label ID="lblBreadcrumbTitle" runat="server"></asp:Label></li>
        </ol>
    </nav>

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="text-center py-5 bg-white border rounded shadow-sm" style="border-radius: 12px;">
        <i class="fa-solid fa-circle-exclamation fa-3x text-danger mb-3"></i>
        <p class="text-muted fs-5 mb-0">Ad not found or it may have been deleted.</p>
        <a href="Default.aspx" class="btn btn-warning mt-3"><i class="fa-solid fa-arrow-left"></i> Return to Homepage</a>
    </asp:Panel>

    <asp:PlaceHolder ID="phContent" runat="server">
        <div class="detail-container">
            <div class="detail-header">
                <h1><asp:Label ID="lblTitle" runat="server"></asp:Label></h1>
                <div class="detail-meta">
                    <span><i class="fa-solid fa-hashtag text-warning"></i> Ad ID: <strong class="text-dark"><asp:Label ID="lblAdId" runat="server"></asp:Label></strong></span>
                    <span><i class="fa-solid fa-calendar-day text-warning"></i> Date: <asp:Label ID="lblDate" runat="server"></asp:Label></span>
                    <span><i class="fa-solid fa-eye text-warning"></i> Views: <asp:Label ID="lblViews" runat="server" Text="128"></asp:Label></span>
                </div>
            </div>
            
            <div class="detail-body">
                <div class="row">
                    <!-- Left: Images and Description -->
                    <div class="col-lg-8">
                        <div class="detail-img-box mb-4 shadow-sm">
                            <asp:Image ID="imgAd" runat="server" CssClass="detail-img" />
                        </div>

                        <div class="description-section">
                            <h3 class="font-weight-700 mb-3" style="font-size: 1.25rem; border-bottom: 2px solid var(--border); padding-bottom: 8px;">Description</h3>
                            <p class="text-dark" style="white-space: pre-line; line-height: 1.8;">
                                <asp:Label ID="lblDescription" runat="server"></asp:Label>
                            </p>
                        </div>
                    </div>

                    <!-- Right: Info Panel & Ad Column -->
                    <div class="col-lg-4">
                        <div class="detail-sidebar-card shadow-sm border-0 bg-white" style="border-radius: 12px;">
                            <div class="detail-price">
                                <asp:Label ID="lblPrice" runat="server"></asp:Label>
                            </div>

                            <div class="detail-info-row">
                                <span>Category</span>
                                <span><asp:Label ID="lblCategory" runat="server"></asp:Label></span>
                            </div>
                            <div class="detail-info-row">
                                <span>Location</span>
                                <span><asp:Label ID="lblCity" runat="server"></asp:Label></span>
                            </div>
                            <div class="detail-info-row">
                                <span>Ad Type</span>
                                <span>Individual / By Owner</span>
                            </div>

                            <div class="seller-box">
                                <div class="seller-avatar">
                                    <asp:Label ID="lblAvatarLetter" runat="server"></asp:Label>
                                </div>
                                <div>
                                    <div class="seller-name"><asp:Label ID="lblSellerName" runat="server"></asp:Label></div>
                                    <small class="text-muted">Joined: 2024</small>
                                </div>
                            </div>

                            <a id="btnContactPhone" runat="server" class="btn-contact"><i class="fa-solid fa-phone"></i> Call: <asp:Label ID="lblPhone" runat="server"></asp:Label></a>
                            
                            <asp:HyperLink ID="lnkBuyNow" runat="server" CssClass="btn-iyzico-buy" Visible="false">
                                <i class="fa-solid fa-credit-card"></i> Buy Now (iyzico)
                            </asp:HyperLink>
                            
                            <asp:Panel ID="pnlSoldOut" runat="server" CssClass="btn-sold-disabled" Visible="false">
                                <i class="fa-solid fa-ban"></i> SOLD OUT
                            </asp:Panel>
                        </div>

                        <!-- Sidebar Google AdSpace Placeholder (300x250) -->
                        <div class="ad-banner-wrapper">
                            <div class="ad-banner ad-banner-300">
                                <!-- Google AdSense Code -->
                                <ins class="adsbygoogle"
                                     style="display:block"
                                     data-ad-client="ca-pub-1234567890123456"
                                     data-ad-slot="1000000005"
                                     data-ad-format="auto"
                                     data-full-width-responsive="true"></ins>
                                <script>
                                     (adsbygoogle = window.adsbygoogle || []).push({});
                                </script>

                                <!-- Local Fake Ad Fallback (Visible locally) -->
                                <a href="Default.aspx" class="local-ad-fallback local-ad-fallback-300" style="background: linear-gradient(135deg, #f59e0b 0%, #b45309 100%);">
                                    <div class="local-ad-content">
                                        <i class="fa-solid fa-tags local-ad-icon" style="color: #fef3c7; font-size: 2.5rem;"></i>
                                        <div class="local-ad-text">
                                            <h5 class="local-ad-title">Discover Best Deals</h5>
                                            <p class="local-ad-desc">Browse thousands of hot deals in real estate, mobile phones, computers, and home goods.</p>
                                        </div>
                                    </div>
                                    <span class="local-ad-btn" style="background-color: #ffffff; color: #b45309 !important;">Start Shopping</span>
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:PlaceHolder>
</asp:Content>
