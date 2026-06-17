<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Admin_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" />
    <title>Login | Concepts Arts</title>
    <link rel="icon" type="image/x-icon" href="/assets/img/favicon.png" />

    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="https://fonts.googleapis.com/css?family=Nunito:400,600,700" rel="stylesheet" />
    <link href="css/bootstrap/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="css/plugins.css" rel="stylesheet" type="text/css" />
    <link href="css/authentication/form-1.css" rel="stylesheet" type="text/css" />
    <!-- END GLOBAL MANDATORY STYLES -->
    <link rel="stylesheet" type="text/css" href="css/forms/theme-checkbox-radio.css" />
    <link rel="stylesheet" type="text/css" href="css/forms/switches.css" />
    <style>
        .btnlog {
            padding: 0px 20px !important;
            border-radius: 2px;
        }

        .field-wrapper.keep-logged-in {
            margin-top: 20px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="form-container">
                <div class="form-form">
                    <div class="form-form-wrap">
                        <div class="form-container">
                            <div class="form-content">
                                <h1 class="text-center">Log In to
                                    <br />
                                    <a href="/admin"><span class="brand-name">Concepts Arts</span></a></h1>
                                <p class="signup-link"></p>
                                <div class="text-left">
                                    <div class="form">
                                        <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                        <div id="username-field" class="field-wrapper input">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-user">
                                                <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
                                            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="Username" />
                                        </div>
                                        <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtUserName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        <div id="password-field" class="field-wrapper input mb-2">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-lock">
                                                <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect><path d="M7 11V7a5 5 0 0 1 10 0v4"></path></svg>
                                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control password" placeholder="Password" />
                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtPassword" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        <div class="d-sm-flex justify-content-between">
                                            <div class="field-wrapper toggle-pass">
                                                <p class="d-inline-block">Show Password</p>
                                                <label class="switch s-primary">
                                                    <input type="checkbox" id="toggle-password" class="d-none" />
                                                    <span class="slider round"></span>
                                                </label>
                                            </div>
                                            <div class="field-wrapper">
                                                <asp:Button runat="server" ID="btnLogin" CssClass="btn btn-primary btnlog" OnClick="btnLogin_Click" ValidationGroup="Login" Text="Log In"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="d-sm-flex justify-content-between mt-2" id="divOTP" runat="server" visible="false">
                                            <div class="field-wrapper input toggle-pass">
                                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-shield">
                                                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path></svg>
                                                <asp:TextBox ID="txtOTP" runat="server" MaxLength="6" CssClass="form-control" placeholder="Enter OTP"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqotp" runat="server" ControlToValidate="txtOTP" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="OTP" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ValidationGroup="OTP" SetFocusOnError="true" ControlToValidate="txtOTP" Display="Dynamic" ForeColor="Red" ErrorMessage="Numbers are allowed" ValidationExpression="^\d+"></asp:RegularExpressionValidator>
                                            </div>
                                            <div class="field-wrapper">
                                                <asp:Button runat="server" ID="btnVerify" CssClass="btn btn-primary btnlog mt-4" OnClick="btnVerify_Click" ValidationGroup="OTP" Text="Verify"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="field-wrapper text-left keep-logged-in">
                                            <div class="n-chk new-checkbox checkbox-outline-primary">
                                                <label class="new-control new-checkbox checkbox-outline-primary">
                                                    <%--<asp:CheckBox runat="server" ID="chkKeep" CssClass="new-control-input" />--%>
                                                    <input runat="server" id="chkLogKeep" type="checkbox" class="new-control-input" />
                                                    <span class="new-control-indicator"></span>Keep me logged in
                                               
                                                </label>
                                            </div>
                                        </div>
                                        <div class="field-wrapper">
                                            <a href="password-recovery.aspx" class="forgot-pass-link">Forgot Password?</a>
                                        </div>
                                    </div>
                                </div>
                                <p class="terms-conditions text-center">
                                    © <%:DateTime.Now.Year %> All Rights Reserved. <a href="/admin">Concepts Arts</a>.
                               
                                </p>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="form-image" style="border-left: 1px solid #e6e6e6; text-align: center;">
                    <img src="/assets/img/concepts-arts-logo.png" class="img-fluid DashboardLogo" />
                </div>
            </div>
        </div>
        <script src="js/jquery-3.3.1.min.js"></script>
        <script type="text/javascript">  
            $(document).ready(function () {
                $(document).on("keypress", function (e) {
                    if (e.which == 13) { document.getElementById("<%=btnLogin.ClientID %>").click(); }
                });
            });
        </script>
        <script src="js/bootstrap/popper.min.js"></script>
        <script src="js/bootstrap/bootstrap.min.js"></script>
        <script src="js/authentication/login.js"></script>
    </form>
</body>
</html>
