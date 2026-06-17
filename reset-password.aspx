<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="reset-password.aspx.cs" Inherits="reset_password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">
                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Reset Password</li>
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
                        <h1 class="title">Reset Password</h1>
                    </div>
                    <div class="login-register-wrapper">

                        <%--<div class="section-title">
                            <h1 class="title">Reset Password</h1>
                        </div>--%>
                        <div class="myprofile-sec">
                            <div class="single-form">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                            </div>

                            <div class="single-form">
                                <label class="form-label">New Password <sup>*</sup></label>
                                <%--                                    <input type="password">--%>
                                <asp:TextBox ID="txtPassword" TextMode="Password" class="form-control" runat="server" />
                                <%--<asp:regularexpressionvalidator id="RegExp1" runat="server" display="Dynamic" forecolor="Red" setfocusonerror="true" validationgroup="Reset"
                                        errormessage="The password length must be at least 5 characters"
                                        controltovalidate="txtPassword"
                                        validationexpression="^.{5,}" />--%>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtPassword" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>
                            <div class="single-form">
                                <label class="form-label">Confirm New Password<sup>*</sup></label>
                                <%--                                    <input type="password">--%>
                                <asp:TextBox ID="txtPasswordConfirm" TextMode="Password" class="form-control" runat="server"></asp:TextBox>
                                <asp:CompareValidator ID="cfv1" runat="server" Display="Dynamic" ForeColor="Red" ControlToCompare="txtPassword" ControlToValidate="txtPasswordConfirm" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Password does not match"></asp:CompareValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtPasswordConfirm" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>

                            <div class="single-form">
                                <%--                                <button class="btn btn-primary btn-hover-dark rounded-pill">Change Password</button>--%>
                                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Reset" Text="Reset" OnClick="btnSubmit_Click" class="btn btn-primary btn-hover-dark rounded-pill" />

                            </div>
                        </div>

                    </div>
                    <!-- Login & Register End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Login & Register End -->
</asp:Content>

