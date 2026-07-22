<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="ProjeWBT.MyOrders" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <!-- Breadcrumb -->
        <nav aria-label="breadcrumb" class="mb-4">
            <ol class="breadcrumb bg-transparent p-0 m-0">
                <li class="breadcrumb-item"><a href="Default.aspx" class="text-decoration-none text-warning"><i class="fa-solid fa-house"></i> Home</a></li>
                <li class="breadcrumb-item active" aria-current="page">My Orders & Sales</li>
            </ol>
        </nav>

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="font-weight-800 text-primary m-0"><i class="fa-solid fa-receipt text-warning"></i> My Orders & Sales</h2>
        </div>

        <!-- Bootstrap Tabs -->
        <ul class="nav nav-tabs mb-4" id="orderTabs" role="tablist" style="border-bottom: 2px solid var(--border);">
            <li class="nav-item" role="presentation">
                <button class="nav-link active font-weight-700 py-3 px-4" id="purchases-tab" data-bs-toggle="tab" data-bs-target="#purchases" type="button" role="tab" aria-controls="purchases" aria-selected="true" style="border: none; border-bottom: 3px solid transparent; background: transparent; color: var(--text-muted);">
                    <i class="fa-solid fa-basket-shopping me-2"></i> My Purchases
                </button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link font-weight-700 py-3 px-4" id="sales-tab" data-bs-toggle="tab" data-bs-target="#sales" type="button" role="tab" aria-controls="sales" aria-selected="false" style="border: none; border-bottom: 3px solid transparent; background: transparent; color: var(--text-muted);">
                    <i class="fa-solid fa-hand-holding-dollar me-2"></i> My Sales
                </button>
            </li>
        </ul>

        <!-- Tab Content -->
        <div class="tab-content" id="orderTabsContent">
            <!-- Purchases Tab -->
            <div class="tab-pane fade show active" id="purchases" role="tabpanel" aria-labelledby="purchases-tab">
                <asp:Panel ID="pnlNoPurchases" runat="server" Visible="false" CssClass="text-center py-5 bg-white border rounded shadow-sm" style="border-radius: 12px;">
                    <i class="fa-solid fa-cart-shopping fa-3x text-muted mb-3"></i>
                    <p class="text-muted fs-5 mb-3">You haven't purchased any items yet.</p>
                    <a href="Default.aspx" class="btn btn-warning px-4 py-2 font-weight-700 text-dark" style="border-radius: 8px;"><i class="fa-solid fa-magnifying-glass"></i> Browse Products</a>
                </asp:Panel>

                <asp:PlaceHolder ID="phPurchases" runat="server">
                    <div class="listing-table-container table-responsive">
                        <table class="listing-table table table-hover mb-0">
                            <thead>
                                <tr>
                                    <th style="width: 100px;">Image</th>
                                    <th>Product</th>
                                    <th>Seller</th>
                                    <th>Date</th>
                                    <th>Total Paid</th>
                                    <th>Payment ID</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptPurchases" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <a href="AdDetails.aspx?id=<%# Eval("AdId") %>">
                                                    <img src='<%# string.IsNullOrEmpty(Eval("ImageUrl").ToString()) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : Eval("ImageUrl") %>' class="listing-thumb" alt='<%# Eval("Title") %>' />
                                                </a>
                                            </td>
                                            <td>
                                                <a href="AdDetails.aspx?id=<%# Eval("AdId") %>" class="listing-title d-block"><%# Eval("Title") %></a>
                                                <small class="text-muted d-block"><%# Eval("CategoryName") %></small>
                                                <small class="text-secondary d-block mt-1"><i class="fa-solid fa-truck text-muted me-1"></i> Ship to: <%# Eval("ShippingAddress") %></small>
                                            </td>
                                            <td>
                                                <span class="text-dark font-weight-600"><%# Eval("SellerName") %></span>
                                            </td>
                                            <td>
                                                <span class="text-muted"><%# string.Format("{0:MM/dd/yyyy HH:mm}", Eval("OrderDate")) %></span>
                                            </td>
                                            <td>
                                                <strong class="text-success"><%# string.Format("{0:N2} TL", Eval("TotalPrice")) %></strong>
                                            </td>
                                            <td>
                                                <code class="text-muted font-mono" style="font-size: 0.85rem;"><%# Eval("PaymentId") %></code>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </asp:PlaceHolder>
            </div>

            <!-- Sales Tab -->
            <div class="tab-pane fade" id="sales" role="tabpanel" aria-labelledby="sales-tab">
                <asp:Panel ID="pnlNoSales" runat="server" Visible="false" CssClass="text-center py-5 bg-white border rounded shadow-sm" style="border-radius: 12px;">
                    <i class="fa-solid fa-store fa-3x text-muted mb-3"></i>
                    <p class="text-muted fs-5 mb-0">None of your listed items have been sold yet.</p>
                </asp:Panel>

                <asp:PlaceHolder ID="phSales" runat="server">
                    <div class="listing-table-container table-responsive">
                        <table class="listing-table table table-hover mb-0">
                            <thead>
                                <tr>
                                    <th style="width: 100px;">Image</th>
                                    <th>Product</th>
                                    <th>Buyer</th>
                                    <th>Date</th>
                                    <th>Earnings</th>
                                    <th>Payment ID</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptSales" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <a href="AdDetails.aspx?id=<%# Eval("AdId") %>">
                                                    <img src='<%# string.IsNullOrEmpty(Eval("ImageUrl").ToString()) ? "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=600&auto=format&fit=crop&q=80" : Eval("ImageUrl") %>' class="listing-thumb" alt='<%# Eval("Title") %>' />
                                                </a>
                                            </td>
                                            <td>
                                                <a href="AdDetails.aspx?id=<%# Eval("AdId") %>" class="listing-title d-block"><%# Eval("Title") %></a>
                                                <small class="text-muted d-block"><%# Eval("CategoryName") %></small>
                                                <small class="text-secondary d-block mt-1"><i class="fa-solid fa-truck text-muted me-1"></i> Ship to: <%# Eval("ShippingAddress") %></small>
                                            </td>
                                            <td>
                                                <span class="text-dark font-weight-600"><%# Eval("BuyerName") %></span>
                                            </td>
                                            <td>
                                                <span class="text-muted"><%# string.Format("{0:MM/dd/yyyy HH:mm}", Eval("OrderDate")) %></span>
                                            </td>
                                            <td>
                                                <strong class="text-primary"><%# string.Format("{0:N2} TL", Eval("TotalPrice")) %></strong>
                                            </td>
                                            <td>
                                                <code class="text-muted font-mono" style="font-size: 0.85rem;"><%# Eval("PaymentId") %></code>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </asp:PlaceHolder>
            </div>
        </div>
    </div>

    <!-- Script to toggle active visual border bottom on tabs -->
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function() {
            var tabs = document.querySelectorAll('#orderTabs button');
            tabs.forEach(function(tab) {
                tab.addEventListener('shown.bs.tab', function(event) {
                    tabs.forEach(t => {
                        t.style.borderBottomColor = 'transparent';
                        t.style.color = 'var(--text-muted)';
                    });
                    event.target.style.borderBottomColor = 'var(--accent)';
                    event.target.style.color = 'var(--primary)';
                });
            });
            // Initial styling for active tab
            var activeTab = document.querySelector('#orderTabs button.active');
            if (activeTab) {
                activeTab.style.borderBottomColor = 'var(--accent)';
                activeTab.style.color = 'var(--primary)';
            }
        });
    </script>
</asp:Content>
