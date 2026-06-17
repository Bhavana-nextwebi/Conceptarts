<%--<%@ Page Title="" Language="C#" MasterPageFile="./user-master.master" AutoEventWireup="true" CodeFile="my-addresses.aspx.cs" Inherits="my_addresses" %>--%>

<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="my-addresses.aspx.cs" Inherits="my_addresses" %>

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
                                <a class="active" href="/address"><i class="fa fa-map-marker"></i>My Address</a>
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
                                <h1 class="title">My Address</h1>
                            </div>
                            <div class="account-table text-center table-responsive">
                                <table class="table">
                                    <thead>
                                        <tr>

                                            <th class="address">Address</th>
                                            <th class="action">Action</th>

                                        </tr>
                                    </thead>
                                    <tbody>
                                        <%=strAddress %>
                                        <%-- <tr>
                                            <td>
                                                <div class="adres-sec">
                                                    <h5>My Address :</h5>
                                                    <p>
                                                        #265, 2nd floor, 6th Cross Road<br />
                                                        Indiranagar, 1st Main Rd, Domlur<br />
                                                        Bengaluru, Karnataka<br />
                                                        Pin: 560071
                                                    </p>
                                                </div>
                                            </td>

                                            <td><a href="edit-address.aspx"><i class="fa fa-edit"></i></a></td>
                                        </tr>--%>
                                    </tbody>
                                </table>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

