<%--<%@ Page Title="" Language="C#" MasterPageFile="./user-master.master" AutoEventWireup="true" CodeFile="edit-address.aspx.cs" Inherits="edit_address" %>--%>

<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="edit-address.aspx.cs" Inherits="edit_address" %>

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
                                <a href="/address" class="active"><i class="fa fa-map-marker"></i>My Address</a>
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
                                <h1 class="title">Your Address</h1>
                            </div>
                            <div class="single-form">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                            </div>
                            <div class="myprofile-sec">

                                <div class="single-form">
                                    <label class="form-label">First Name <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Priyanka">--%>
                                    <asp:TextBox runat="server" MaxLength="50" ID="txtFName" class="form-control mb-2 mr-sm-2 font-brandongrotes-l alphaonly" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Last Name <sup>*</sup></label>
                                    <%--                                    <input type="text" value="HM">--%>
                                    <asp:TextBox runat="server" MaxLength="50" ID="txtLName" class="form-control mb-2 mr-sm-2 font-brandongrotes-l alphaonly" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtLName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Address Line1 <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Domlur">--%>
                                    <asp:TextBox runat="server" MaxLength="50" ID="txtAddress1" class="form-control font-brandongrotes-l" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress1" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Address Line2 <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Domlur">--%>
                                    <asp:TextBox runat="server" MaxLength="50" ID="txtAddress2" class="form-control mb-2 mr-sm-2 font-brandongrotes-l" />
                                    <asp:RequiredFieldValidator ID="rfvtxtAddress2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress2" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Landmark</label>
                                    <%--                                    <input type="text">--%>
                                    <asp:TextBox TextMode="MultiLine" Rows="3" class="form-control mb-2 mr-sm-2 font-brandongrotes-l" ID="txtland" runat="server"></asp:TextBox>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">City <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Bangalore">--%>
                                    <asp:TextBox runat="server" MaxLength="30" ID="txtCity" class="form-control mb-2 mr-sm-2 font-brandongrotes-l alphaonly" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCity" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Pincode <sup>*</sup></label>
                                    <%--                                    <input type="text" value="560071">--%>
                                    <asp:TextBox runat="server" MaxLength="6" ID="txtZip" onkeypress="return isNumber(event)" class="form-control mb-2 mr-sm-2 NumberAcceptor font-brandongrotes-l" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtZip" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">State <sup>*</sup></label>
                                    <%--                                    <input type="text" value="Karnataka">--%>
                                    <asp:TextBox runat="server" MaxLength="30" ID="txtState" class="form-control mb-2 mr-sm-2 font-brandongrotes-l alphaonly" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtZip" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Country <sup>*</sup></label>
                                    <%--                                    <input type="text" value="India">--%>
                                    <asp:TextBox runat="server" MaxLength="30" ID="txtCountry" class="form-control mb-2 mr-sm-2 font-brandongrotes-l alphaonly" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCountry" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">Mobile <sup>*</sup></label>
                                    <%--                                    <input type="text" value="9876543210">--%>
                                    <asp:TextBox ID="txtMobile" MaxLength="10" CssClass="form-control font-brandongrotes-l" onkeypress="return isNumber(event)" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtMobile" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revMobNo" runat="server" ErrorMessage="Enter 10 digit valid MobileNo." ValidationExpression="^([0-9]{10})$" ControlToValidate="txtMobile" ValidationGroup="Register" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>

                                </div>
                                <div class="single-form">
                                    <label class="form-label">E-Mail <sup>*</sup></label>
                                    <%--                                    <input type="text" value="priyanka@nextwebi.in">--%>
                                    <asp:TextBox ID="txtEmail" class="form-control font-brandongrotes-l" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Update" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>

                                </div>

                                <div class="single-form">
                                    <%--                                    <button class="btn btn-primary btn-hover-dark rounded-pill">Update</button>--%>
                                    <asp:LinkButton ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" ValidationGroup="Register" CssClass="btn btn-primary btn-hover-dark rounded-pill" Text="Update"></asp:LinkButton>

                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

