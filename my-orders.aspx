<%--<%@ Page Title="" Language="C#" MasterPageFile="./user-master.master" AutoEventWireup="true" CodeFile="my-orders.aspx.cs" Inherits="my_orders" %>--%>

<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="my-orders.aspx.cs" Inherits="my_orders" %>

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
                                <a class="active" href="/orders"><i class="fa fa-shopping-cart"></i>My Orders</a>
                            </li>

                            <li>
                                <a href="/address"><i class="fa fa-map-marker"></i>My Address</a>
                            </li>
                            <li>
                                <a href="/changepassword"><i class="fa fa-edit"></i>Change Password</a>
                            </li>
                            <li>
                                <a href="/"><i class="fa fa-sign-out"></i>Logout</a>
                            </li>
                        </ul>
                    </div>
                </div>
                <div class="col-lg-9 col-sm-8">
                    <div class="right-sec">
                        <div class="innersec">

                            <div class="section-title">
                                <h1 class="title">My Orders</h1>
                            </div>
                            <div class="account-table text-center table-responsive">
                                <table class="table">
                                    <thead>
                                        <tr>
                                            <th class="no">No</th>
                                            <%--                                            <th class="name">Name</th>--%>
                                            <th class="date">Date</th>
                                            <th class="status">Status</th>
                                            <th class="total">Total</th>
                                            <th class="action">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <%=strUserOrders %>
                                        <%--<tr>
                                            <td>1</td>
                                            <td>Lord buddha meditating statue canvas wall painting</td>
                                            <td>Dec 10, 2022</td>
                                            <td>Pending</td>
                                            <td>₹1000</td>
                                            <td><a href='#'>View</a></td>
                                        </tr>
                                        <tr>
                                            <td>2</td>
                                            <td>Lord shiva with moon on the head wall painting</td>
                                            <td>Dec 22, 2022</td>
                                            <td>Approved</td>
                                            <td>₹450</td>
                                            <td><a href="#">View</a></td>
                                        </tr>
                                        <tr>
                                            <td>3</td>
                                            <td>Shahada islamic calligraphy wall painting</td>
                                            <td>Nov 22, 2022</td>
                                            <td>On Hold</td>
                                            <td>₹990</td>
                                            <td><a href="#">View</a></td>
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

