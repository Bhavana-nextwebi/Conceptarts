<%--<%@ Page Title="" Language="C#" MasterPageFile="./user-master.master" AutoEventWireup="true" CodeFile="my-profile.aspx.cs" Inherits="my_profile" %>--%>

<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="my-profile.aspx.cs" Inherits="my_profile" %>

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
                                <a class="active" href="/account"><i class="fa fa-user"></i>My Profile</a>
                            </li>
                            <li>
                                <a href="/orders"><i class="fa fa-shopping-cart"></i>My Orders</a>
                            </li>

                            <li>
                                <a href="/address"><i class="fa fa-map-marker"></i>My Address</a>
                            </li>
                            <li>
                                <a href="/changepassword"><i class="fa fa-edit"></i>Change Password</a>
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
                                <h1 class="title">My Profile</h1>
                            </div>
                            <div class="single-form">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                            </div>
                            <div class="myprofile-sec">
                                <div class="single-form checkbox-sec">
                                    <label class="form-label">Gender</label>
                                    <div>
                                        <%--<div class="gensec">
                                            <input type="radio">
                                            <label>Male</label>
                                        </div>
                                        <div class="paysec">
                                            <input type="radio" checked="checked">
                                            <label>Female</label>
                                        </div>--%>
                                        <asp:RadioButtonList ID="rblTitle" RepeatDirection="Horizontal" runat="server" class="form-control d-flex align-items-center">
                                            <asp:ListItem>Male</asp:ListItem>
                                            <asp:ListItem>Female</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                </div>
                                <div class="single-form">
                                    <label class="form-label">First Name <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Priyanka">--%>
                                    <asp:TextBox runat="server" MaxLength="50" CssClass="form-control alphaonly" ID="txtFName" />
                                    <asp:RequiredFieldValidator ID="reqtxtFName" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Last Name <sup>*</sup></label>
                                    <%--                                    <input type="text" value="HM">--%>
                                    <asp:TextBox runat="server" MaxLength="50" class="form-control alphaonly" ID="txtLName" />
                                    <asp:RequiredFieldValidator ID="reqtxtLName" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtLName" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                </div>
                                <div class="single-form">
                                    <label class="form-label">Mobile number <sup>*</sup></label>
                                    <%--                                    <input type="text" value="9876543210">--%>
                                    <asp:TextBox ID="txtMobile" ReadOnly="true" CssClass="form-control" MaxLength="10" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="reqtxtMobile" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtMobile" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">E-Mail <sup>*</sup></label>
                                    <%--                                    <input type="text" value="priyanka@nextwebi.in">--%>
                                    <asp:TextBox ID="txtEmail" class="form-control font-brandongrotes-l" runat="server" ReadOnly="true"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Birth Date</label>
                                    <%--                                    <input type="date">--%>
                                    <asp:TextBox ID="txtDate" TextMode="Date" value="" placeholder="dd-mm-yyyy" runat="server" class="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtDate" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <%--                                    <button class="btn btn-primary btn-hover-dark rounded-pill">Update</button>--%>
                                    <asp:LinkButton ID="Update" runat="server" OnClick="Update_Click" CssClass="btn btn-primary btn-hover-dark rounded-pill" Text="Update" ValidationGroup="Update"></asp:LinkButton>

                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

