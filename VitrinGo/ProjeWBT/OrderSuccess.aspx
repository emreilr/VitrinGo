<%@ Page Title="Order Success" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="ProjeWBT.OrderSuccess" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-8 col-lg-6">
            <div class="auth-card text-center" style="margin-top: 20px; padding: 3rem 2rem;">
                <!-- Animated Success Icon -->
                <div class="mb-4">
                    <i class="fa-solid fa-circle-check text-success" style="font-size: 5rem; filter: drop-shadow(0 4px 10px rgba(16, 185, 129, 0.2));"></i>
                </div>

                <h2 class="font-weight-800 text-primary mb-2">Order Confirmed!</h2>
                <p class="text-muted mb-4">Your payment was successfully processed by iyzico. A confirmation email has been sent to your registered address.</p>

                <!-- Order Details Receipt Card -->
                <div class="bg-light p-4 rounded text-start mb-4 shadow-inner" style="border-radius: var(--radius-md); border: 1px solid var(--border);">
                    <h5 class="font-weight-700 text-dark mb-3 border-bottom pb-2"><i class="fa-solid fa-file-invoice"></i> Receipt Details</h5>
                    
                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Order ID:</div>
                        <div class="col-7 font-weight-700 text-dark">#<asp:Label ID="lblOrderId" runat="server"></asp:Label></div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">iyzico Payment ID:</div>
                        <div class="col-7 text-dark font-mono"><asp:Label ID="lblPaymentId" runat="server"></asp:Label></div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Order Date:</div>
                        <div class="col-7 text-dark"><asp:Label ID="lblOrderDate" runat="server"></asp:Label></div>
                    </div>
                    <div class="row mb-3 border-bottom pb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Payment Status:</div>
                        <div class="col-7"><span class="badge bg-success-light text-success font-weight-700" style="background-color: #ecfdf5; border-radius: 4px; padding: 4px 8px; font-size: 0.75rem;">SUCCESS</span></div>
                    </div>

                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Product:</div>
                        <div class="col-7 text-dark font-weight-600"><asp:Label ID="lblProductTitle" runat="server"></asp:Label></div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Seller:</div>
                        <div class="col-7 text-dark"><asp:Label ID="lblSellerName" runat="server"></asp:Label></div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-5 text-muted style-sm font-weight-600">Shipping Address:</div>
                        <div class="col-7 text-dark"><asp:Label ID="lblShippingAddress" runat="server"></asp:Label></div>
                    </div>
                    <div class="row">
                        <div class="col-5 text-muted style-sm font-weight-600">Total Amount:</div>
                        <div class="col-7 font-weight-800 text-primary fs-5"><asp:Label ID="lblTotalAmount" runat="server"></asp:Label></div>
                    </div>
                </div>

                <!-- Navigation buttons -->
                <div class="d-flex flex-column flex-sm-row gap-3 justify-content-center">
                    <a href="MyOrders.aspx" class="btn btn-warning py-2.5 px-4 font-weight-700 text-dark" style="border-radius: 8px; font-weight:700;"><i class="fa-solid fa-basket-shopping"></i> View My Purchases</a>
                    <a href="Default.aspx" class="btn btn-outline-secondary py-2.5 px-4 font-weight-600" style="border-radius: 8px;"><i class="fa-solid fa-house"></i> Back to Homepage</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
