<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pay-now.aspx.cs" Inherits="pay_now" %>


<!DOCTYPE html>

<html>
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="x-ua-compatible" content="ie=edge">
    <title>Concepts Arts</title>
    <meta name="robots" content="noindex, follow" />
    <meta name="description" content="">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <!-- Favicon -->
    <link rel="shortcut icon" type="image/x-icon" href="/assets/img/favicon.png">

    <link rel="stylesheet" href="/assets/css/vendor/plugins.min.css">
    <link rel="stylesheet" href="/assets/css/style.min.css">
    <link rel="stylesheet" href="/assets/css/custom.css">
    <link href="Admin/plugins/flatpickr/flatpickr.css" rel="stylesheet" type="text/css">
    <style>
        .payment-button {
            background-color: #ab864f;
            color: #fff;
            border-color: #ab864f;
            padding: 8px 50px;
            border-radius: 25px;
            border: 1px solid;
        }
    </style>
    <%-- <asp:ContentPlaceHolder ID="head" runat="server">
    </asp:ContentPlaceHolder>--%>
</head>
<body>

    <div class="alert-success" id="success-alert" style="position: fixed; z-index: 999999999; width: 100%; top: 0; display: none">
        <button type="button" class="close" data-dismiss="alert">x</button>
        <p id="Successmessage" style="text-align: center; margin-bottom: 0px"><strong>Success! </strong>Product successfully added to the shopping cart.</p>
    </div>
    <!-- Header Start -->
    <div class="header section d-none d-lg-block">
        <!-- Header Top Start -->
        <div class="header-top">
            <div class="container">
                <div class="row justify-content-between">
                    <!-- Header info Start -->
                    <div class="col">
                        <div class="header-top-info">
                            <p><i class="icofont-envelope"></i><a href="mailto:info@conceptsarts.com">info@conceptsarts.com</a></p>
                            <p><i class="icofont-phone"></i><a href="tel:+12345879541">+91 98765 43210</a></p>

                        </div>
                    </div>
                    <!-- Header info End -->
                    <div class="col-6">
                        <p><a href="#">Best quality wall art @ conceptarts | 15% off coupon: first15 | free shipping. </a></p>
                    </div>
                    <!-- Header Top Language & Currency Start -->
                    <div class="col-2">
                    </div>
                    <!-- Header Top Language & Currency End -->
                </div>
            </div>
        </div>
        <!-- Header Top End -->

        <!-- Header Bottom Start -->
        <div class="header-bottom">
            <div class="container position-relative">
                <div class="row align-items-center">
                    <div class="col-lg-3">
                        <!-- Header Logo Start -->
                        <div class="header-logo">
                            <a href="/Default.aspx">
                                <img src="/assets/img/concepts-arts-logo.png" alt=""></a>
                        </div>
                        <!-- Header Logo End -->
                    </div>
                    <div class="col-lg-7">
                        <!-- Primary Menu Start -->
                        <div class="primary-menu">
                            <nav>
                                <ul>
                                    <li class="active"><a href="/Default.aspx">Home</a></li>
                                    <li><a href="/about-us.aspx">About us</a></li>
                                    <li><a href="#">Shop</a>
                                        <ul class="sub-menu">
                                            <%= strCategories %>
                                            <%-- <li><a href="product-listing.aspx">Premium Floating Canvas Art</a></li>
                                                <li><a href="product-listing.aspx">Animal/Birds/Pets Paintings</a></li>
                                                <li><a href="product-listing.aspx">Paintings by Art Types</a></li>
                                                <li><a href="product-listing.aspx">Nature Inspired Paintings</a></li>--%>
                                        </ul>

                                    </li>
                                    <%--<li>
                                            <a href="#">Shop</a>
                                            <ul class="mega-sub-menu">
                                                <li>
                                                    <a href="#">Premium Floating Canvas Art</a>
                                                    <ul class="menu-item">
                                                        <li><a href="/">Nature Art</a></li>
                                                        <li><a href="/">Animal/Birds/Pets</a></li>
                                                        <li><a href="/">Religious/Devotional</a></li>

                                                    </ul>
                                                </li>
                                                <li>
                                                    <a href="#">Animal/Birds/Pets Paintings</a>
                                                    <ul class="menu-item">
                                                        <li><a href="/">Horse Paintings</a></li>
                                                        <li><a href="/">Birds Paintings</a></li>
                                                        <li><a href="/">Wild Animals Paintings</a></li>
                                                        <li><a href="/">Pets Paintings</a></li>

                                                    </ul>
                                                </li>
                                                <li>
                                                    <a href="#">Paintings by Art Types</a>
                                                    <ul class="menu-item">
                                                        <li><a href="/">Abstract Art</a></li>
                                                        <li><a href="/">Modern Art</a></li>
                                                        <li><a href="/">Warli Art</a></li>
                                                        <li><a href="/">Madhubani Art</a></li>
                                                        <li><a href="/">Rajasthani Art</a></li>
                                                    </ul>
                                                </li>
                                                <li>
                                                    <a href="#">Nature Inspired Paintings</a>
                                                    <ul class="menu-item">
                                                        <li><a href="/">Sunset/Sunrise Paintings</a></li>
                                                        <li><a href="/">Flower Paintings</a></li>
                                                        <li><a href="/">Tree Paintings</a></li>
                                                        <li><a href="/">Waterfall Paintings</a></li>
                                                        <li><a href="/">Beach Paintings</a></li>
                                                    </ul>
                                                </li>
                                            </ul>
                                        </li>--%>

                                    <li>
                                        <a href="/blogs.aspx">Blog</a>

                                    </li>
                                    <li><a href="/contact-us.aspx">Contact us</a></li>
                                </ul>
                            </nav>
                        </div>
                        <!-- Primary Menu End -->
                    </div>
                    <div class="col-lg-2">
                        <!-- Header Action Start -->
                        <div class="header-action">
                            <a href="<%=strDeskLogin %>" class="action"><i class="icofont-user-alt-7"></i></a>
                            <div class="dropdown">
                                <a class="action" href="/cart.aspx">
                                    <i class="fa fa-shopping-cart"></i>
                                    <span class="num crtQty">0</span>
                                </a>
                            </div>
                        </div>
                        <!-- Header Action End -->
                    </div>
                </div>
            </div>
        </div>
        <!-- Header Bottom End -->
    </div>
    <!-- Header End -->

    <!-- Header Mobile Start -->
    <div class="header-mobile d-lg-none">
        <div class="container">
            <div class="row row-cols-2 align-items-center">
                <div class="col">
                    <!-- Header Logo Start -->
                    <div class="header-logo">
                        <a href="Default.aspx">
                            <img src="assets/img/concepts-arts-logo.png" alt=""></a>
                    </div>
                    <!-- Header Logo End -->
                </div>
                <div class="col">
                    <!-- Header Action Start -->
                    <div class="header-action">
                        <a href="login.aspx" class="action"><i class="icofont-user-alt-7"></i></a>
                        <a href="cart.aspx" class="action">
                            <i class="icofont-cart"></i>
                            <span class="num">02</span>
                        </a>
                        <a href="javascript:;" class="action mobile-menu-open"><i class="icofont-navigation-menu"></i></a>
                    </div>
                    <!-- Header Action End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Header Mobile End -->

    <!-- offcanvas Menu Start -->
    <div class="offcanvas-menu d-lg-none">
        <a class="menu-close" href="javascript:;">
            <span></span>
            <span></span>
        </a>
        <div class="offcanvas-menu-wrapper">
            <!-- Header info Start -->
            <div class="header-top-info">
                <p><i class="icofont-envelope"></i><a href="mailto:info@conceptsarts.com">info@conceptsarts.com</a></p>
                <p><i class="icofont-phone"></i><a href="tel:+12345879541">+91 98765 43210</a></p>

            </div>
            <!-- Header info End -->
            <div class="content">
                <div class="page-banner page-banner1 section">
                    <div class="container">
                        <div class="page-banner-wrapper">

                            <ul class="breadcrumb">
                                <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                                <li class="breadcrumb-item active">PayNow</li>
                            </ul>
                        </div>
                    </div>
                </div>

            </div>

            <!-- Primary Menu Start -->
            <%--<div class="mobile-primary-menu">
                    <nav>
                        <ul>
                            <li class="active"><a href="Default.aspx">Home</a></li>
                            <li><a href="about-us.aspx">About us</a></li>

                            <li>
                                <a href="#">Shop</a>
                                <ul class="mega-sub-menu">
                                    <li>
                                        <a href="#">Premium Floating Canvas Art</a>
                                        <ul class="menu-item">

                                            <li><a href="/">Nature Art</a></li>
                                            <li><a href="/">Animal/Birds/Pets</a></li>
                                            <li><a href="/">Religious/Devotional</a></li>

                                        </ul>
                                    </li>
                                    <li>
                                        <a href="#">Animal/Birds/Pets Paintings</a>
                                        <ul class="menu-item">
                                            <li><a href="/">Horse Paintings</a></li>
                                            <li><a href="/">Birds Paintings</a></li>
                                            <li><a href="/">Wild Animals Paintings</a></li>
                                            <li><a href="/">Pets Paintings</a></li>

                                        </ul>
                                    </li>


                                    <li>
                                        <a href="#">Paintings by Art Types</a>
                                        <ul class="menu-item">
                                            <li><a href="/">Abstract Art</a></li>
                                            <li><a href="/">Modern Art</a></li>
                                            <li><a href="/">Warli Art</a></li>
                                            <li><a href="/">Madhubani Art</a></li>
                                            <li><a href="/">Rajasthani Art</a></li>
                                        </ul>
                                    </li>
                                    <li>
                                        <a href="#">Nature Inspired Paintings</a>
                                        <ul class="menu-item">
                                            <li><a href="/">Sunset/Sunrise Paintings</a></li>
                                            <li><a href="/">Flower Paintings</a></li>
                                            <li><a href="/">Tree Paintings</a></li>
                                            <li><a href="/">Waterfall Paintings</a></li>
                                            <li><a href="/">Beach Paintings</a></li>
                                        </ul>
                                    </li>


                                </ul>
                            </li>
                            <li><a href="blogs.aspx">Blog</a></li>


                            <li><a href="contact-us.aspx">Contact us</a></li>
                        </ul>
                    </nav>
                </div>--%>
            <!-- Primary Menu End -->
        </div>
    </div>
    <!-- offcanvas Menu End -->

    <!-- offcanvas Menu Start -->
    <div class="menu-overlay"></div>
    <div class="section section-padding-02 mt-n6">
        <div class="container">


            <!-- Checkout Start -->
            <div class="checkout-wrapper">

                <div class="row">
                    <div class="col-lg-12">
                        <div class="section-title">
                            <h1 class="title">Pay Now</h1>
                        </div>
                        <div class="row mt-5">
                            <div class="col-lg-6">


                                <div class="pay-details d-flex align-items-center">

                                    <div class="pay-left">
                                        <h4>SubTotal</h4>
                                    </div>
                                    <div class="pay-right">

                                        <h4><%=strSubTotal %></h4>
                                    </div>
                                </div>
                                <div class="pay-details d-flex align-items-center">

                                    <div class="pay-left">
                                        <h4>Coupon Discount</h4>
                                    </div>
                                    <div class="pay-right">

                                        <h4><%=strCoupnDiscount %></h4>
                                    </div>
                                </div>
                                <div class="pay-details d-flex align-items-center">

                                    <div class="pay-left">
                                        <h4>Shipping</h4>
                                    </div>
                                    <div class="pay-right">

                                        <h4><%=strShipping %></h4>
                                    </div>
                                </div>
                                <div class="pay-details d-flex align-items-center">

                                    <div class="pay-left">
                                        <h4>Total Amount</h4>
                                    </div>
                                    <div class="pay-right">

                                        <h4><%=strTotal %></h4>
                                    </div>
                                </div>
                                <hr />
                                <div class="checkout-details-in amount-payable d-flex justify-content-end">
                                    <form runat="server">
                                        <asp:Button ID="btn_pay_now" runat="server" Text="Pay Now" class='payment-button' Style='margin-top: 20px; padding: 8px 20px !important;' OnClick="btn_pay_now_Click"></asp:Button>

                                    </form>
                                    <%--<div class="row w100">
                                        <div class="col-lg-12">
                                            <div class="row w100">

                                                <div class="col-lg-12 col-md-12">
                                                    <form action="payment_status.aspx" method="post">
                                                        <input type="hidden" value="<%=Request.QueryString["order"]%>" name="orderIdd" />
                                                        <input type="hidden" value="<%=buyerAmount %>" name="buyerAmount" />
                                                        <script
                                                            src="https://checkout.razorpay.com/v1/checkout.js"
                                                            data-key="rzp_test_obKqWxOCW5u38m"
                                                            data-amount="<%=buyerAmount %>"
                                                            data-name="Concepts Arts"
                                                            data-description="Concepts Arts Order"
                                                            data-order_id="<%=orderIdd%>"
                                                            data-image="http://localhost:55859/assets/img/favicon.png"
                                                            data-prefill.name="<%=buyerName%>"
                                                            data-prefill.email="<%=buyerEmail%>"
                                                            data-prefill.contact="<%=BuyerMobile%>"
                                                            data-theme.color="#F37254"></script>
                                                        <input type="hidden" value="Hidden Element" id="btnSubmit" name="hidden" />
                                                        <script src="js/jquery-1.12.0.min.js"></script>
                                                        <script>
                                                            $(document).ready(function () {
                                                                $(".razorpay-payment-button").click();
                                                            });
                                                        </script>
                                                    </form>
                                                </div>

                                            </div>
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- offcanvas Menu End -->

    <%--<div>
            <asp:ContentPlaceHolder ID="ContentPlaceHolder1" runat="server">
            </asp:ContentPlaceHolder>
        </div>--%>


    <!-- Footer Start -->
    <div class="section footer-section">

        <!-- Footer Widget Section Start -->
        <div class="footer-widget-section">
            <div class="container">
                <div class="row">
                    <div class="col-lg-3 col-md-5 order-md-1 order-lg-1">
                        <!-- Footer Widget Start -->
                        <div class="footer-widget">
                            <h4 class="footer-widget-title">Get in Touch</h4>
                            <div class="widget-text">
                                <p><i class="icofont-envelope"></i><a href="mailto:info@conceptsarts.com">info@conceptsarts.com</a></p>
                                <p><i class="icofont-phone"></i><a href="tel:+12345879541">+91 98765 43210</a></p>
                            </div>
                            <div class="widget-social">
                                <h5 class="title">Social Link</h5>
                                <div class="social">
                                    <a href="#"><i class="fa fa-facebook-f"></i></a>
                                    <a href="#"><i class="fa fa-twitter"></i></a>
                                    <a href="#"><i class="fa fa-instagram"></i></a>
                                    <a href="#"><i class="fa fa-skype"></i></a>
                                </div>
                            </div>
                        </div>
                        <!-- Footer Widget End -->
                    </div>
                    <div class="col-lg-6 order-md-3 order-lg-2">
                        <div class="widget-link-wrapper">
                            <!-- Footer Widget Start -->
                            <div class="footer-widget">
                                <h4 class="footer-widget-title">Categories</h4>
                                <div class="footer-widget-link">
                                    <ul>
                                        <li><a href="#"><i class="fa fa-angle-double-right"></i>Premium Floating Canvas Art</a></li>
                                        <li><a href="#"><i class="fa fa-angle-double-right"></i>Animal/Birds/Pets Paintings</a></li>
                                        <li><a href="#"><i class="fa fa-angle-double-right"></i>Paintings by Art Types</a></li>
                                        <li><a href="#"><i class="fa fa-angle-double-right"></i>Nature Inspired Paintings</a></li>

                                    </ul>
                                </div>
                            </div>
                            <!-- Footer Widget End -->
                            <!-- Footer Widget Start -->
                            <div class="footer-widget">
                                <h4 class="footer-widget-title">Useful Links</h4>
                                <div class="footer-widget-link  d-flex justify-content-sm-between">
                                    <ul>
                                        <li><a href="about-us.aspx"><i class="fa fa-angle-double-right"></i>About us </a></li>
                                        <li><a href="blogs.aspx"><i class="fa fa-angle-double-right"></i>Blog </a></li>

                                        <li><a href="contact-us.aspx"><i class="fa fa-angle-double-right"></i>Contact us </a></li>

                                    </ul>

                                </div>
                            </div>
                            <!-- Footer Widget End -->
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-7 order-md-2 order-lg-3">
                        <!-- Footer Widget Start -->
                        <div class="footer-widget widget-info">
                            <h4 class="footer-widget-title">Quick Links</h4>

                            <div class="footer-widget-link">
                                <ul>

                                    <li><a href="privacy-policy.aspx"><i class="fa fa-angle-double-right"></i>Privacy Policy</a></li>
                                    <li><a href="terms-and-conditions.aspx"><i class="fa fa-angle-double-right"></i>Terms & Conditions</a></li>
                                    <li><a href="refund-policy.aspx"><i class="fa fa-angle-double-right"></i>Refund Policy</a></li>


                                </ul>
                            </div>

                        </div>
                        <!-- Footer Widget End -->
                    </div>
                </div>
            </div>
        </div>
        <!-- Footer Widget Section End -->

        <!-- Footer Copyright Start -->
        <div class="footer-copyright">
            <div class="container">
                <div class="copyright-payment">
                    <div class="copyright-text">
                        <p>
                            Copyright
                                <script>document.write(new Date().getFullYear())</script>
                            &copy; <a href="/">ConceptsArts</a>. All Rights Reserved
                        </p>
                    </div>
                    <div class="payment-method">
                        <p><a href="https://www.nextwebi.com/" target="_blank">Design & Developed by Nextwebi</a></p>
                    </div>
                </div>
            </div>
        </div>
        <!-- Footer Copyright End -->


    </div>
    <!-- Footer End -->

    <!-- Back to Top Start -->
    <a href="#" class="back-to-top"><i class="fa fa-angle-up"></i></a>
    <!-- Back to Top End -->




    <!-- JS
    ============================================ -->
    <script src="Admin/plugins/flatpickr/flatpickr.js"></script>
    <script>
        var f1 = flatpickr(document.getElementsByClassName('datepicker'), {
            //enableTime: true,
            /*dateFormat: "d/M/Y",*/
            dateFormat: "d/M/Y",
            //minDate: new Date(),
        });
    </script>
    <script>
        var f1 = flatpickr(document.getElementsByClassName('datepickerCurrent'), {
            minDate: "today",
            dateFormat: "d/M/Y",
        });
    </script>
    <!-- Modernizer & jQuery JS -->
    <script src="/assets/js/vendor/modernizr-3.11.2.min.js"></script>
    <script src="/assets/js/vendor/jquery-3.5.1.min.js"></script>
    <script src="/assets/js/CAcustom.js"></script>


    <!--====== Use the minified version files listed below for better performance and remove the files listed above ======-->
    <script src="/assets/js/plugins.min.js"></script>


    <!-- Main JS -->
    <script src="/assets/js/main.js"></script>


</body>
</html>
