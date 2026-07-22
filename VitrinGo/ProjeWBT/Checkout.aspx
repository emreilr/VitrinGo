<%@ Page Title="Secure Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="ProjeWBT.Checkout" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <!-- Breadcrumb -->
        <nav aria-label="breadcrumb" class="mb-4">
            <ol class="breadcrumb bg-transparent p-0 m-0">
                <li class="breadcrumb-item"><a href="Default.aspx" class="text-decoration-none text-warning"><i class="fa-solid fa-house"></i> Home</a></li>
                <li class="breadcrumb-item"><asp:HyperLink ID="lnkBreadcrumbAd" runat="server" CssClass="text-decoration-none text-muted"></asp:HyperLink></li>
                <li class="breadcrumb-item active" aria-current="page">Secure Payment</li>
            </ol>
        </nav>

        <div class="row">
            <!-- Left: Payment Form -->
            <div class="col-lg-7 mb-4">
                <div class="auth-card" style="margin-top: 0; padding: 2rem;">
                    <!-- iyzico Branding Header -->
                    <div class="d-flex justify-between align-items-center mb-4 pb-3" style="border-bottom: 2px solid var(--border);">
                        <div>
                            <h3 class="font-weight-700 m-0 text-primary">Secure Payment</h3>
                            <small class="text-muted"><i class="fa-solid fa-lock text-success"></i> Secured by iyzico</small>
                        </div>
                        <div class="text-end">
                            <!-- Premium simulated iyzico logo using CSS/Text -->
                            <span class="fs-4 font-weight-800" style="color: #3f6cf5; letter-spacing: -1px;">iyzi<span style="color: #0ea5e9;">co</span></span>
                        </div>
                    </div>

                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger alert-dismissible fade show" role="alert">
                        <asp:Label ID="lblError" runat="server"></asp:Label>
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </asp:Panel>
                    <!-- Shipping Address Form -->
                    <div class="mb-3">
                        <label for="txtShippingAddress" class="form-label font-weight-600">Shipping Address</label>
                        <asp:TextBox ID="txtShippingAddress" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Enter your full shipping/delivery address here..." Required="true"></asp:TextBox>
                    </div>

                    <!-- Credit Card Mock Form -->
                    <div class="mb-3">
                        <label for="txtCardHolder" class="form-label font-weight-600">Cardholder Name</label>
                        <asp:TextBox ID="txtCardHolder" runat="server" CssClass="form-control" placeholder="John Smith" Required="true"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label for="txtCardNumber" class="form-label font-weight-600">Card Number</label>
                        <div class="input-group">
                            <span class="input-group-text bg-white border-end-0"><i class="fa-solid fa-credit-card text-muted"></i></span>
                            <asp:TextBox ID="txtCardNumber" runat="server" CssClass="form-control border-start-0" placeholder="4111 1111 1111 1111" MaxLength="19" Required="true" onkeyup="formatCardNumber(this)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-6 mb-3">
                            <label class="form-label font-weight-600">Expiration Date</label>
                            <div class="row g-2">
                                <div class="col-6">
                                    <asp:DropDownList ID="ddlExpMonth" runat="server" CssClass="form-select" Required="true">
                                        <asp:ListItem Value="" Text="Month"></asp:ListItem>
                                        <asp:ListItem Value="01" Text="01 - Jan"></asp:ListItem>
                                        <asp:ListItem Value="02" Text="02 - Feb"></asp:ListItem>
                                        <asp:ListItem Value="03" Text="03 - Mar"></asp:ListItem>
                                        <asp:ListItem Value="04" Text="04 - Apr"></asp:ListItem>
                                        <asp:ListItem Value="05" Text="05 - May"></asp:ListItem>
                                        <asp:ListItem Value="06" Text="06 - Jun"></asp:ListItem>
                                        <asp:ListItem Value="07" Text="07 - Jul"></asp:ListItem>
                                        <asp:ListItem Value="08" Text="08 - Aug"></asp:ListItem>
                                        <asp:ListItem Value="09" Text="09 - Sep"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="10 - Oct"></asp:ListItem>
                                        <asp:ListItem Value="11" Text="11 - Nov"></asp:ListItem>
                                        <asp:ListItem Value="12" Text="12 - Dec"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-6">
                                    <asp:DropDownList ID="ddlExpYear" runat="server" CssClass="form-select" Required="true">
                                        <asp:ListItem Value="" Text="Year"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="col-sm-6 mb-3">
                            <label for="txtCVV" class="form-label font-weight-600">Security Code (CVV)</label>
                            <asp:TextBox ID="txtCVV" runat="server" CssClass="form-control" placeholder="123" MaxLength="3" Required="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="form-check mb-4">
                        <input class="form-check-input" type="checkbox" value="" id="chkTerms" required="true" checked="checked" />
                        <label class="form-check-label text-muted style-sm" for="chkTerms">
                            I accept the 3D Secure checkout conditions and pre-sale informational terms.
                        </label>
                    </div>

                    <asp:Button ID="btnPay" runat="server" CssClass="btn w-100 py-3 text-white font-weight-700" style="background-color: #3f6cf5; border-radius: 8px; font-weight:700;" Text="Pay Now with iyzico" OnClick="btnPay_Click" />
                    
                    <div class="text-center mt-3">
                        <small class="text-muted"><i class="fa-solid fa-shield-halved"></i> 256-Bit SSL Encrypted Connection</small>
                    </div>
                </div>
            </div>

            <!-- Right: Order Summary -->
            <div class="col-lg-5">
                <div class="detail-sidebar-card shadow-sm border-0 bg-white" style="border-radius: 12px; padding: 2rem;">
                    <h4 class="font-weight-700 mb-3" style="font-size: 1.2rem; border-bottom: 2px solid var(--border); padding-bottom: 8px;">Order Summary</h4>
                    
                    <div class="d-flex gap-3 mb-4">
                        <div style="width: 100px; height: 75px; background-color: #f1f5f9; border-radius: 8px; overflow: hidden;">
                            <asp:Image ID="imgAd" runat="server" style="width: 100%; height: 100%; object-fit: cover;" />
                        </div>
                        <div>
                            <h5 class="font-weight-600 m-0" style="font-size: 1rem;"><asp:Label ID="lblAdTitle" runat="server"></asp:Label></h5>
                            <small class="text-muted"><i class="fa-solid fa-location-dot"></i> <asp:Label ID="lblCity" runat="server"></asp:Label></small>
                        </div>
                    </div>

                    <div class="detail-info-row">
                        <span>Seller</span>
                        <span><asp:Label ID="lblSellerName" runat="server"></asp:Label></span>
                    </div>

                    <div class="detail-info-row">
                        <span>Original Price</span>
                        <span><asp:Label ID="lblOriginalPrice" runat="server"></asp:Label></span>
                    </div>

                    <div class="detail-info-row">
                        <span>Delivery fee</span>
                        <span class="text-success font-weight-600">Free Delivery</span>
                    </div>

                    <div class="d-flex justify-between align-items-center mt-4 pt-3" style="border-top: 2px solid var(--border);">
                        <span class="font-weight-700 fs-5">Total Payment</span>
                        <span class="font-weight-800 fs-4 text-primary"><asp:Label ID="lblTotalPrice" runat="server"></asp:Label></span>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Credit card formatting script -->
    <script type="text/javascript">
        function formatCardNumber(input) {
            let value = input.value.replace(/\s+/g, '').replace(/[^0-9]/gi, '');
            let formatted = '';
            for (let i = 0; i < value.length; i++) {
                if (i > 0 && i % 4 === 0) {
                    formatted += ' ';
                }
                formatted += value[i];
            }
            input.value = formatted;
        }
    </script>
</asp:Content>
