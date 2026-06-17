<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">
                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Login</li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->
    <!-- Login & Register Start -->
    <div class="section ptb-50">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-6">
                    <!-- Login & Register Start -->
                    <div class="section-title text-center mb-5">
                        <h1 class="title">Login</h1>
                    </div>
                    <div class="login-register-wrapper">
                        <div class="single-form">
                            <div class="col-md-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>

                        <div class="single-form">
                            <label>Username or email *</label>
                            <%--                            <input type="text">--%>
                            <asp:TextBox ID="txtEmail" class="form-control" runat="server"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>

                        </div>
                        <div class="single-form">
                            <label>Password</label>
                            <%--                            <input type="password">--%>
                            <asp:TextBox ID="txtPassword" TextMode="Password" class="form-control" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtPassword" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>

                        </div>

                        <div class="single-form text-center lgn-btn">
<%--                            <button class="btn btn-primary btn-hover-dark rounded-pill">Login</button>--%>
                            <asp:LinkButton ID="btnSubmit" runat="server" ValidationGroup="Login" OnClick="btnSubmit_Click" class="btn btn-primary btn-hover-dark rounded-pill"><i class="fa fa-lock left"></i>&nbsp;Login</asp:LinkButton>

                        </div>
                        <div class="login-ftr">
                            <p><a href="forgot-password.aspx">Lost your password?</a></p>
                            <p>No account? <a href="register.aspx">Create one here.</a></p>
                        </div>
                    </div>
                    <!-- Login & Register End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Login & Register End -->
</asp:Content>

