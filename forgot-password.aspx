<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="forgot-password.aspx.cs" Inherits="forgot_password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">
                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Forgot Password</li>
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
                        <h1 class="title">Forgot Your Password? </h1>
                    </div>
                    <div class="login-register-wrapper">
                        <div class="single-form">
                            <p>
                                Please enter the e-mail address with which you have registered. We will send your new password to this address.
                            </p>
                        </div>
                        <div class="single-form">
                            <div class="col-md-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="single-form">
                            <label>Email address</label>
                            <asp:TextBox runat="server" class="form-control" ID="txtEmail" />
                            <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Invalid E-mail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                        </div>
                        <div class="single-form text-center">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Reset" Text="Submit" OnClick="btnSubmit_Click" class="btn btn-primary btn-hover-dark rounded-pill"></asp:Button>
                        </div>
                    </div>
                    <!-- Login & Register End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Login & Register End -->
</asp:Content>

