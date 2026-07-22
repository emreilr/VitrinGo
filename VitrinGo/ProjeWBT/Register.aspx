<%@ Page Title="Sign Up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ProjeWBT.Register" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-8 col-lg-6">
            <div class="auth-card">
                <div class="auth-header">
                    <h2><i class="fa-solid fa-user-plus text-warning"></i> Create New Account</h2>
                    <p class="text-muted">Sign up now and start posting free classified ads.</p>
                </div>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger alert-dismissible fade show" role="alert">
                    <asp:Label ID="lblError" runat="server"></asp:Label>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success" role="alert">
                    Registration successful! Redirecting to login page...
                </asp:Panel>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label for="txtFullName" class="form-label font-weight-600">Full Name</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-address-card"></i></span>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Your Full Name" Required="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label for="txtUsername" class="form-label font-weight-600">Username</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-user"></i></span>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Unique username" Required="true"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label for="txtEmail" class="form-label font-weight-600">Email Address</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-envelope"></i></span>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="example@mail.com" Required="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label for="txtPhone" class="form-label font-weight-600">Phone Number</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-phone"></i></span>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="e.g. 05XX XXX XX XX" Required="true"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-4">
                        <label for="txtPassword" class="form-label font-weight-600">Password</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-key"></i></span>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Password" Required="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-6 mb-4">
                        <label for="txtPasswordConfirm" class="form-label font-weight-600">Confirm Password</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="fa-solid fa-key text-muted"></i></span>
                            <asp:TextBox ID="txtPasswordConfirm" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm your password" Required="true"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="d-grid mb-3">
                    <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-warning py-2 text-dark font-weight-700" Text="Sign Up" OnClick="btnRegister_Click" style="border-radius: 8px; font-weight: 700;" />
                </div>

                <div class="text-center">
                    <p class="mb-0 text-muted">Already have an account? <a href="Login.aspx" class="text-decoration-none text-warning font-weight-600">Sign In</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
