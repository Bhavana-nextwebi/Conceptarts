<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="register.aspx.cs" Inherits="register" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>

    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">
                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Register</li>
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
                        <h1 class="title">Create an account</h1>
                    </div>  
                    <div class="login-register-wrapper">
                        <div class="single-form">
                            <div class="col-md-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>


                        <div class="single-form">
                            <label>First Name</label>
                            <%--<input type="text">--%>
                            <asp:TextBox runat="server" MaxLength="50" class="form-control" ID="txtFName" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                        </div>
                        <div class="single-form">
                            <label>Last Name</label>
                            <%--                            <input type="text">--%>
                            <asp:TextBox runat="server" MaxLength="50" class="form-control" ID="txtLName" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtLName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                        </div>
                        <div class="single-form">
                            <label>Email Address *</label>
                            <%--                            <input type="text">--%>
                            <asp:TextBox runat="server" MaxLength="100" class="form-control" ID="txtEmail" />
                            <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="invalid E-Mail-Adresse" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                        </div>
                        <div class="single-form">
                            <label>Phone No.</label>
                            <asp:TextBox ID="txtMobile" MaxLength="20" CssClass="form-control" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom" TargetControlID="txtMobile" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtMobile" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                        </div>

                        <div class="single-form">
                            <label>Password</label>
                            <%--                            <input type="password">--%>
                            <asp:TextBox runat="server" TextMode="Password" class="form-control" ID="txtPassword" />
                            <%--                            <p class="small-font">(at least 5 characters)</p>--%>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtPassword" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                        </div>
                        <div class="single-form">
                            <label>Confirm Password</label>
                            <%--                            <input type="password">--%>
                            <asp:TextBox runat="server" TextMode="Password" class="form-control" ID="txtConfirm" />
                            <%--                            <p class="small-font">(at least 5 characters)</p>--%>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtConfirm" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cmp1" runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Password doesn't match"> </asp:CompareValidator>


                        </div>



                        <div class="single-form text-center">
                            <%--                            <button class="btn btn-primary btn-hover-dark rounded-pill">Register</button>--%>
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Register" Text="Register" OnClick="btnSubmit_Click" CssClass="btn btn-primary btn-hover-dark rounded-pill" />

                        </div>
                        <div class="d-flex justify-content-center">
                            <p>Already have an account? <a href="/login.aspx">Log in instead!</a></p>
                        </div>
                    </div>
                    <!-- Login & Register End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Login & Register End -->

</asp:Content>

