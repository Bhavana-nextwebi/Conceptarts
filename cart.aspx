<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="cart.aspx.cs" Inherits="cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner section">
        <div class="container">
            <div class="page-banner-wrapper text-center">
                <h1 class="title">Cart</h1>
                <ul class="breadcrumb justify-content-center">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Cart</li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->


    <!-- Cart Start -->
    <div class="section section-padding-02 mt-n1" id="cart_summary">
        <div class="container">
            <div class="row">
                <div class="col-lg-9">
                    <div class="desk-cart">
                        <!-- Cart Start -->
                        <div class="cart-wrapper">
                            <div class="cart-table table-responsive">
                                <table id="" class="table">
                                    <thead>
                                        <tr>
                                            <th class="product-image">Product</th>
                                            <th class="product-name">Product Name</th>
                                            <th class="product-name">Unit Price</th>
                                            <th class="product-quantity">Quantity</th>
                                            <th class="product-price">Total</th>
                                            <th class="product-action">Remove item</th>
                                        </tr>
                                    </thead>
                                    <tbody class="cartList">
                                        <%-- <tr>
                                            <td class="product-image">
                                                <img src="assets/img/products/products-lists/pro1-hover.webp" alt="">
                                            </td>
                                            <td class="product-name">
                                                <a class="name" href="product-detail.aspx">Beautiful seven running horses canvas big wall painting</a>
                                            </td>
                                            <td class="product-quantity">
                                                <div class="product-quantity d-inline-flex">
                                                    <button type="button" class="sub">-</button>
                                                    <input type="text" value="1" />
                                                    <button type="button" class="add">+</button>
                                                </div>
                                            </td>
                                            <td class="product-price">
                                                <div class="product-price">
                                                    <span class="old-price">₹1950</span>
                                                    <span class="sale-price">₹1000</span>
                                                </div>
                                            </td>
                                            <td class="product-action">
                                                <a class="close" href="#"><span class="material-icons">clear</span></a>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="product-image">
                                                <img src="assets/img/products/products-lists/pro2-hover.webp" alt="">
                                            </td>
                                            <td class="product-name">
                                                <a class="name" href="product-detail.aspx">Lord buddha meditating statue canvas wall painting</a>
                                            </td>
                                            <td class="product-quantity">
                                                <div class="product-quantity d-inline-flex">
                                                    <button type="button" class="sub">-</button>
                                                    <input type="text" value="1" />
                                                    <button type="button" class="add">+</button>
                                                </div>
                                            </td>
                                            <td class="product-price">
                                                <div class="product-price">
                                                    <span class="old-price">₹1950</span>
                                                    <span class="sale-price">₹1000</span>
                                                </div>
                                            </td>
                                            <td class="product-action">
                                                <a class="close" href="#"><span class="material-icons">clear</span></a>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="product-image">
                                                <img src="assets/img/products/products-lists/pro3-hover.webp" alt="">
                                            </td>
                                            <td class="product-name">
                                                <a class="name" href="product-detail.aspx">Lord shiva with moon on the head wall painting</a>
                                            </td>
                                            <td class="product-quantity">
                                                <div class="product-quantity d-inline-flex">
                                                    <button type="button" class="sub">-</button>
                                                    <input type="text" value="1" />
                                                    <button type="button" class="add">+</button>
                                                </div>
                                            </td>
                                            <td class="product-price">
                                                <div class="product-price">
                                                    <span class="old-price">₹1950</span>
                                                    <span class="sale-price">₹1000</span>
                                                </div>
                                            </td>
                                            <td class="product-action">
                                                <a class="close" href="#"><span class="material-icons">clear</span></a>
                                            </td>
                                        </tr>--%>
                                    </tbody>
                                </table>
                            </div>

                        </div>
                        <!-- Cart End -->
                    </div>

                    <div class="mob-cart">
                        <div class="cart-item-sec cartListMobile">
                            <%-- <div class="d-flex cart-first-sec ">
                                <div class="cartimgsec">
                                    <img alt="alternative text" class="img-fluid" src="assets/img/products/products-lists/pro1-hover.webp">
                                </div>
                                <div class="carttextsec">
                                    <h4><a href="product-detail.aspx">Beautiful seven running horses canvas big wall painting</a></h4>
                                    <div class="product-price">
                                        <span class="old-price">₹1950</span>
                                        <span class="sale-price">₹1000</span>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <div class="qty-sec">
                                            <div class="product-quantity d-inline-flex">
                                                <button type="button" class="sub">-</button>
                                                <input type="text" value="1" />
                                                <button type="button" class="add">+</button>
                                            </div>
                                        </div>

                                        <div class="remove-item">
                                            <a class="close" href="#"><span class="material-icons">clear</span></a>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>

                            <%--<div class="d-flex cart-first-sec">
                                <div class="cartimgsec">
                                    <img alt="alternative text" class="img-fluid" src="assets/img/products/products-lists/pro2-hover.webp">
                                </div>
                                <div class="carttextsec">
                                    <h4><a href="product-detail.aspx">Lord buddha meditating statue canvas wall painting</a></h4>
                                    <div class="product-price">
                                        <span class="old-price">₹1950</span>
                                        <span class="sale-price">₹1000</span>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <div class="qty-sec">
                                            <div class="product-quantity d-inline-flex">
                                                <button type="button" class="sub">-</button>
                                                <input type="text" value="1" />
                                                <button type="button" class="add">+</button>
                                            </div>
                                        </div>

                                        <div class="remove-item">
                                            <a class="close" href="#"><span class="material-icons">clear</span></a>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                        </div>
                    </div>
                </div>

                <div class="col-lg-3">
                    <!-- Cart Totals Start -->
                    <div class="cart-totals " id="">
                        <div class="cart-title">
                            <h4 class="sub-title">Cart totals</h4>
                        </div>
                        <div class="cart-total-table">
                            <div class="cart-body">
                                <div class="d-flex align-items-center justify-content-between protprice">
                                    <p>Subtotal</p>
                                    <p class="subTotal">₹9900</p>
                                </div>
                                <div class="d-flex align-items-center justify-content-between protprice protprice-italic">
                                    <p>Shipping charges	</p>
                                    <p class="shipping">₹0</p>
                                </div>
                                <div class="d-flex align-items-center justify-content-between protprice">
                                    <p>Total</p>
                                    <p class="finalPrice">₹9900</p>
                                </div>

                            </div>
                        </div>
                        <div class="cart-total-btn text-center">
                            <div>
                                <a href="checkout.aspx" class="btn btn-dark btn-hover-primary rounded-pill">Proceed To Checkout</a>
                            </div>
                            <div class="mt-4">
                                <a href="/shop/all" class="btn btn-primary btn-hover-dark rounded-pill">Continue shopping</a>
                            </div>
                        </div>
                    </div>
                    <!-- Cart Totals End -->
                </div>

            </div>



        </div>
    </div>
    <section class="ptb-50 section">
        <center>
            <div class="divNoItem">
                <h3 style="color: #ab864f"><strong>There is no item(s) in your shopping cart</strong></h3>
                <div class="mt-4">
                    <a href="/shop/all" class="btn btn-primary btn-hover-dark rounded-pill">Continue shopping</a>
                </div>
            </div>
        </center>
    </section>

    <!-- Cart End -->
</asp:Content>

