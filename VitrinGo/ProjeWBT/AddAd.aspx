<%@ Page Title="Post Free Ad" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddAd.aspx.cs" Inherits="ProjeWBT.AddAd" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-9 col-lg-8">
            <div class="auth-card">
                <div class="auth-header">
                    <h2><i class="fa-solid fa-plus-circle text-warning"></i> Post Free Ad</h2>
                    <p class="text-muted">Fill in the details of your item or service to publish your ad instantly.</p>
                </div>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger alert-dismissible fade show" role="alert">
                    <asp:Label ID="lblError" runat="server"></asp:Label>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success" role="alert">
                    Ad published successfully! Redirecting to details page...
                </asp:Panel>

                <div class="mb-3">
                    <label for="txtTitle" class="form-label font-weight-600">Ad Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="e.g. Clean iPhone 13 Pro from Owner" Required="true" MaxLength="150"></asp:TextBox>
                    <small class="text-muted">A clear and striking title attracts more potential buyers.</small>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label for="ddlCategory" class="form-label font-weight-600">Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" Required="true"></asp:DropDownList>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label for="txtPrice" class="form-label font-weight-600">Price (TL)</label>
                        <div class="input-group">
                            <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" type="number" step="0.01" placeholder="Enter price" Required="true"></asp:TextBox>
                            <span class="input-group-text">TL</span>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label for="txtCity" class="form-label font-weight-600">City / District</label>
                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="e.g. London (Greenwich)" Required="true" MaxLength="50"></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label for="fuImage" class="form-label font-weight-600">Ad Image</label>
                        <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
                        <small class="text-muted">Supported formats: JPG, JPEG, JFIF, PNG. Max 5MB.</small>
                    </div>
                </div>

                <div class="mb-4">
                    <label for="txtDescription" class="form-label font-weight-600">Detailed Description</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6" placeholder="Describe the condition, specifications, and any defects of your product or service..." Required="true"></asp:TextBox>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <div class="form-check pt-2">
                            <asp:CheckBox ID="chkIsFeatured" runat="server" CssClass="form-check-input" />
                            <label class="form-check-label font-weight-600" for="<%= chkIsFeatured.ClientID %>">
                                Publish as Featured Showcase Ad
                            </label>
                        </div>
                    </div>
                    <div class="col-md-6 text-md-end mb-3">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-warning py-2 px-4 text-dark font-weight-700" Text="Publish Ad" OnClick="btnSubmit_Click" style="border-radius: 8px; font-weight: 700;" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
