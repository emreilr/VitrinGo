<%@ Page Title="Sign In" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProjeWBT.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6 col-lg-5">
            <div class="auth-card">
                <div class="auth-header">
                    <h2><i class="fa-solid fa-user-lock text-warning"></i> Sign In</h2>
                    <p class="text-muted">Sign in to post advertisements and contact sellers.</p>
                </div>
                
                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger alert-dismissible fade show" role="alert">
                    <asp:Label ID="lblError" runat="server"></asp:Label>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </asp:Panel>

                <div class="mb-3">
                    <label for="txtUsername" class="form-label font-weight-600">Username</label>
                    <div class="input-group">
                        <span class="input-group-text"><i class="fa-solid fa-user"></i></span>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter your username" Required="true"></asp:TextBox>
                    </div>
                </div>

                <div class="mb-4">
                    <label for="txtPassword" class="form-label font-weight-600">Password</label>
                    <div class="input-group">
                        <span class="input-group-text"><i class="fa-solid fa-key"></i></span>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter your password" Required="true"></asp:TextBox>
                    </div>
                </div>

                <div class="d-grid mb-3">
                    <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-warning py-2 text-dark font-weight-700" Text="Sign In" OnClick="btnLogin_Click" style="border-radius: 8px; font-weight: 700;" />
                </div>

                <div class="text-center">
                    <p class="mb-0 text-muted">Don't have an account? <a href="Register.aspx" class="text-decoration-none text-warning font-weight-600">Sign Up Now</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
