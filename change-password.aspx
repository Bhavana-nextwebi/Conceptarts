<%--<%@ Page Title="" Language="C#" MasterPageFile="./user-master.master" AutoEventWireup="true" CodeFile="change-password.aspx.cs" Inherits="change_password" %>--%>

<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="change-password.aspx.cs" Inherits="change_password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="ptb-100 bg-light-grey section">
        <div class="container">
            <div class="row">
                <div class="col-lg-3 col-sm-4">
                    <div class="my-account-menu mt-6">
                        <ul class="nav account-menu-list flex-column" role="tablist">
                            <li>
                                <a href="/account"><i class="fa fa-user"></i>My Profile</a>
                            </li>
                            <li>
                                <a href="/orders"><i class="fa fa-shopping-cart"></i>My Orders</a>
                            </li>

                            <li>
                                <a href="/address"><i class="fa fa-map-marker"></i>My Address</a>
                            </li>
                            <li>
                                <a class="active" href="/changepassword"><i class="fa fa-edit"></i>Change Password</a>
                            </li>
                            <li>
                                <%--                                <a href="/"><i class="fa fa-sign-out"></i>Logout</a>--%>
                                <asp:LinkButton ID="logout" runat="server" OnClick="logout_Click"><i class="fa fa-sign-out"></i>Logout</asp:LinkButton>

                            </li>
                        </ul>
                    </div>
                </div>
                <div class="col-lg-9 col-sm-8">
                    <div class="right-sec">
                        <div class="innersec">

                            <div class="section-title">
                                <h1 class="title">Change Password</h1>
                            </div>
                            <div class="myprofile-sec">
                                <div class="single-form">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="single-form">
                                    <label class="form-label">Current password <sup>*</sup></label>
                                    <%--                                    <input type="password">--%>
                                    <asp:TextBox ID="txtOld" TextMode="Password" MaxLength="20" CssClass="form-control" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegExp1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Password length must be at least 5 characters" ControlToValidate="txtOld" ValidationExpression="^.{5,}" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtOld" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">New Password <sup>*</sup></label>
                                    <%--                                    <input type="password">--%>
                                    <asp:TextBox ID="txtNew" TextMode="Password" MaxLength="20" CssClass="form-control" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Password length must be at least 5 characters" ControlToValidate="txtNew" ValidationExpression="^.{5,}" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtNew" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>

                                <div class="single-form">
                                    <%--                                    <button class="btn btn-primary btn-hover-dark rounded-pill">Update</button>--%>
                                    <asp:LinkButton ID="btnSubmit" runat="server" ValidationGroup="Change" OnClick="btnSubmit_Click" class="btn btn-primary btn-hover-dark rounded-pill" Text="Change Password"></asp:LinkButton>

                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

