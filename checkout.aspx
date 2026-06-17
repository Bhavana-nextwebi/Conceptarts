<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="checkout.aspx.cs" Inherits="checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">

                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Checkout</li>
                </ul>
            </div>
        </div>
    </div>

    <!-- Checkout Start -->
    <div class="section section-padding-02 mt-n6">
        <div class="container">


            <!-- Checkout Start -->
            <div class="checkout-wrapper">

                <div class="row">
                    <div class="col-lg-12">
                        <div class="section-title">
                            <h1 class="title">Checkout</h1>
                        </div>
                        <p class="info-header">Returning customer? <a href="/login.aspx" class="" aria-expanded="true">Click here to login</a></p>
                    </div>
                    <div class="col-lg-8">
                        <div class="pr-5">
                            <!-- Checkout Form Start -->
                            <div class="checkout-form">
                                <div class="checkout-title">
                                    <h4 class="title">Billing details</h4>
                                </div>
                                <div class="single-form">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">First name <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtFName1" CssClass="form-control alphaonly" MaxLength="50" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtFName1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">Last name<sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtLName1" CssClass="form-control alphaonly" MaxLength="50" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtLName1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">Email Address <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Proceed" ErrorMessage="Invalid E-mail Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtEmail" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">Contact Number<sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtsMob" MaxLength="10" onkeypress="return isNumber(event)" CssClass="form-control txtsMob" runat="server"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="revtxtsMob" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Proceed"
                                                ErrorMessage="Phone number must be 10 digits"
                                                ControlToValidate="txtsMob"
                                                ValidationExpression="^.{10,}" />
                                            <asp:RequiredFieldValidator ID="rfvtxtsMob" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtsMob" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-sm-12">
                                        <div class="single-form">
                                            <label class="form-label">Address Line1 <sup>*</sup></label>
                                            <asp:TextBox ID="txtAdd1" CssClass="form-control" placeholder="House number and street name" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvtxtAdd1" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtAdd1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-12">
                                        <div class="single-form">
                                            <label class="form-label">Address Line2<sup>*</sup></label>
                                            <asp:TextBox ID="txtAdd2" CssClass="form-control" placeholder="Apartment, suite, unit etc. (optional)" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-12">
                                        <div class="single-form d-none">
                                            <label class="form-label">Town / City <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtCity" CssClass="form-control" runat="server"></asp:TextBox>
                                            <%--                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtCity" ValidationGroup="Proceed" ErrorMessage="Please select city"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">Postcode / ZIP <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtPostCode" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtPostCode" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">State <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtState1" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtState1" ValidationGroup="Proceed" ErrorMessage="Please select state"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">City <sup>*</sup></label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtCity1" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtCity1" ValidationGroup="Proceed" ErrorMessage="Please select city"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="single-form">
                                            <label class="form-label">Landmark(Optional)</label>
                                            <%--                                            <input type="text">--%>
                                            <asp:TextBox ID="txtslAND" CssClass="form-control" runat="server"></asp:TextBox>

                                        </div>
                                    </div>


                                </div>


                            </div>
                            <!-- Checkout Form End -->
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <!-- Checkout Form Start -->
                        <div class="checkout-order">
                            <div class="checkout-title">
                                <h4 class="title">Your Order</h4>
                            </div>

                            <div class="checkout-order-table table-responsive">
                                <div class="prolist-body">
                                    <%=strCarts %>
                                    <%--<div class='plist-sec d-flex'>
                                        <div class='plist-img'>
                                            <a href='product-detail.aspx'>
                                                <img src='assets/img/products/products-lists/pro1-hover.webp' alt='Alternate Text' class='img-fluid'></a>
                                        </div>
                                        <div class='plist-detail'>
                                            <h3><a href='product-detail.aspx'>Beautiful seven running horses canvas big wall painting</a></h3>
                                            <div class='plist-price d-flex justify-content-between'>
                                                <div class='product-price'>
                                                    <span class='old-price'>₹3000</span>
                                                    <span class='sale-price'>₹2500</span>
                                                </div>
                                                <div class='pquy'>
                                                    <h6>QTY: 1</h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="plist-sec d-flex">
                                        <div class="plist-img">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro3-hover.webp" alt="Alternate Text" class="img-fluid"></a>
                                        </div>
                                        <div class="plist-detail">
                                            <h3><a href="product-detail.aspx">Lord shiva with moon on the head wall painting</a></h3>
                                            <div class="plist-price d-flex justify-content-between">
                                                <div class="product-price">
                                                    <span class="old-price">₹4000</span>
                                                    <span class="sale-price">₹3500</span>
                                                </div>
                                                <div class="pquy">
                                                    <h6>QTY: 2</h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                            <div class="couponsec">
                                <label>Have a coupon?</label>
                                <div class="d-flex coupon-form">
                                    <div class="single-form inputsec">
                                        <%--                                        <input type="text" placeholder="Coupon code">--%>
                                        <asp:TextBox ID="txtCoupon" runat="server" CssClass="form-control" placeholder="Coupon code"></asp:TextBox>
                                        <asp:Label ID="lblCoupon" runat="server"></asp:Label>

                                    </div>
                                    <div class="single-form">
                                        <%--                                        <button class="btn btn-hover-dark btn-primary">Apply</button>--%>
                                        <asp:Button ID="btnApply" CssClass="applyCouponBtn btn btn-hover-dark btn-primary" runat="server" Text="Apply" OnClick="btnApply_Click" />
                                        <asp:Button ID="btnRemove" CssClass="RemoveCouponBtn btn btn-hover-dark btn-primary" Visible="false" runat="server" Text="Remove" OnClick="btnRemove_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="prolist-ftr">
                                <h4 class="sub-title">Price Summary</h4>
                                <div class="price-dtl">

                                    <div class="d-flex align-items-center justify-content-between protprice">
                                        <p>Subtotal</p>
                                        <p><%=strSubTotal %></p>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between protprice">
                                        <p>Discount</p>
                                        <p><%=strDiscount %></p>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between protprice protprice-italic">
                                        <p>Shipping</p>
                                        <p><%=strShipping %></p>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between protprice">
                                        <p>Total</p>
                                        <p><%=strTotal %></p>
                                    </div>
                                    <div class="d-flex align-items-center protprice paynowsec">
                                        <%--<div class="paysec">
                                            <input type="radio">
                                            <label>Pay Now</label>
                                        </div>
                                        <div class="paysec">
                                            <input type="radio">
                                            <label>Cash on Delivery</label>
                                        </div>--%>
                                        <div class="form-group chkout">
                                            <asp:RadioButtonList ID="rblTitle" runat="server" Visible="true">
                                                <asp:ListItem Value="Payment Gateway" Selected="True">&nbsp;Pay Now</asp:ListItem>
                                                <asp:ListItem Value="COD" ID="CODBTN">&nbsp;Cash On Delivery</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="reqtype" runat="server" ForeColor="Red" Display="Dynamic" ControlToValidate="rblTitle" SetFocusOnError="true" ValidationGroup="Proceed" ErrorMessage="Please select payment type"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="btn-sec mt-4 checkout-btn ">
                                        <%--                                        <a class="btn btn-primary btn-hover-dark rounded-pill d-block" href="#">Place Order</a>--%>
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-primary btn-hover-dark rounded-pill d-block" OnClick="btnSubmit_Click" ValidationGroup="Proceed" runat="server" Text="Confirm Order" />

                                    </div>

                                </div>

                            </div>
                        </div>
                        <!-- Checkout Form End -->
                    </div>
                </div>

            </div>
            <!-- Checkout End -->
        </div>
    </div>
    <!-- Checkout End -->


</asp:Content>

