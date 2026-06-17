<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="product-detail.aspx.cs" Inherits="product_detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .section-title .title {
            text-transform: capitalize;
            font-size: 40px;
            margin-bottom: 10px;
            color: #1d1e1e;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">

                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="/Default.aspx">Home</a></li>
                    <li class="breadcrumb-item"><a href="/shop/<%=StrCatUrl %>"><%=StrCatName %></a></li>
                    <li class="breadcrumb-item active"><%=strProductName %></li>
                </ul>

            </div>
        </div>
    </div>
    <!-- Page Banner End -->

    <!-- Product Details Start -->
    <div class="section section-padding-02 mt-n10 product-detail-banner">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-12">
                    <!-- Product Details Content Start -->
                    <div class="product-details-wrapper">
                        <div class="row gx-md-10 align-items-xl-center">
                            <div class="col-md-6">
                                <!-- Product Details Images Start -->
                                <div class="product-details-images">
                                    <div class="swiper-container gallery-top">
                                        <div class="swiper-wrapper">
                                            <%=StrProGallery %>

                                            <%--<div class="swiper-slide">
                                                <img src="/assets/img/product-detail/1.jpg" alt="">
                                            </div>
                                            <div class="swiper-slide">
                                                <img src="/assets/img/product-detail/2.jpg" alt="">
                                            </div>
                                            <div class="swiper-slide">
                                                <img src="/assets/img/product-detail/3.jpg" alt="">
                                            </div>--%>
                                        </div>
                                    </div>
                                    <div class="swiper-container gallery-thumbs">
                                        <div class="swiper-wrapper">
                                            <%=StrProGallery %>
                                            <%-- <div class="swiper-slide">
                                                <img src="/assets/img/product-detail/1.jpg" alt="">
                                            </div>
                                            <div class="swiper-slide">
                                                <img src="/assets/img/product-detail/2.jpg" alt="">
                                            </div>
                                            <div class="swiper-slide">
                                                <img src="/assets/img/product-detail/3.jpg" alt="">
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                                <!-- Product Details Images End -->
                            </div>
                            <div class="col-md-6">
                                <!-- Product Details Content Start -->
                                <div class="product-details-content">

                                    <div class="section-title">
                                        <h2 class="title"><%=strProductName %>
                                        </h2>
                                    </div>

                                    <div class="product-price-rating">
                                        <div class="product-price">
                                            <span class="old-price">₹<%=strMrp %></span>
                                            <span class="sale-price">₹<%=strDiscountPrice %></span>
                                        </div>
                                        <div class="product-rating">
                                            <div class="rating-star">
                                                <%--                                                <div class="star" style="width: 80%;"></div>--%>
                                                <%=strRatingData %>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="product-info">
                                        <div class="single-info valuebg">
                                            <span class="label">Size</span>
                                            <span class="value"><%=strSize%></span>
                                        </div>
                                        <div class="single-info valuebg">
                                            <span class="label">Shape</span>
                                            <span class="value"><%=strShape %></span>
                                        </div>
                                        <div class="single-info">
                                            <span class="label">Availability</span>
                                            <%=strStock %> <span class='value stock'></span>
                                        </div>
                                        <div class="single-info">
                                            <span class="label">Product Code</span>
                                            <span class="value"><%=strProductSukCode %></span>
                                        </div>
                                        <%-- <div class="single-info valuebg coupon-code d-none">
                                            <span class="label">Coupon</span>
                                            <span class="value">G3205678</span>
                                        </div>--%>
                                        <div class="single-info">
                                            <span class="label">Quantity</span>
                                            <div class="product-quantity d-inline-flex ">
                                                <button type="button" class="sub">-</button>
                                                <input type="text" readonly id="product_quantity" value="1" />
                                                <button type="button" class="add">+</button>
                                            </div>
                                        </div>
                                    </div>
                                    <%=strAddCart %>
                                    <%-- <div class="product-cart-favourate">
                                        <div class="product-cart">
                                            <a class="slider-btn slider-brd-btn" href="#">Add to Cart</a>
                                        </div>
                                        <div class="product-favourate">
                                            <a class="slider-btn" href="#">Buy Now</a>
                                        </div>
                                    </div>--%>
                                    <div class="pro-share">
                                        <div class="social">
                                            <h5>Social Share</h5>
                                            <a href="https://www.facebook.com/sharer.php?u=<%=Request.Url.AbsoluteUri%>" target="_blank"><i class="fa fa-facebook-f"></i></a>
                                            <a href="https://twitter.com/share?url=<%=Request.Url.AbsoluteUri%>" target="_blank"><i class="fa fa-twitter"></i></a>
                                            <a href="https://www.instagram.com//share?url=<%=Request.Url.AbsoluteUri%>" target="_blank"><i class="fa fa-instagram"></i></a>
                                            <%--                                            <a href="https://www.skype.com/share?url=<%=Request.Url.AbsoluteUri%>"  target="_blank"><i class="fa fa-skype"></i></a>--%>
                                        </div>
                                    </div>
                                    <div class="prod-icons">
                                        <div class="row">
                                            <div class="col-lg-3 col-6">
                                                <div class="icon-sec">
                                                    <img src="/assets/img/product-detail/free-delivery.webp" alt="Alternate Text" />
                                                    <p>
                                                        Free Shipping
                                                    </p>
                                                </div>
                                            </div>
                                            <div class="col-lg-3 col-6">
                                                <div class="icon-sec">
                                                    <img src="/assets/img/product-detail/return-policy.webp" alt="Alternate Text" />
                                                    <p>
                                                        Friendly Return Policy
                                                    </p>
                                                </div>
                                            </div>
                                            <div class="col-lg-3 col-6">
                                                <div class="icon-sec">
                                                    <img src="/assets/img/product-detail/secure-payment.webp" alt="Alternate Text" />
                                                    <p>
                                                        100% Secure Payment
                                                    </p>
                                                </div>
                                            </div>
                                            <div class="col-lg-3 col-6">
                                                <div class="icon-sec">
                                                    <img src="/assets/img/product-detail/discount.webp" alt="Alternate Text" />
                                                    <p>
                                                        Low Price Guarantee
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Product Details Content End -->
                            </div>
                        </div>
                    </div>
                    <!-- Product Details Content End -->
                </div>
            </div>

            <!-- Product Details Tabs Start -->
            <div class="product-details-tabs section-padding">
                <ul class="nav nav-justified">
                    <li class="nav-item"><a class="active" data-bs-toggle="tab" href="#description">Description</a></li>
                    <li class="nav-item"><a data-bs-toggle="tab" href="#information">Information</a></li>
                    <li class="nav-item"><a data-bs-toggle="tab" href="#reviews">Reviews</a></li>
                </ul>
                <div class="tab-content" id="myTabContent">

                    <div class="tab-pane fade show active" id="description">

                        <div class="product-description">
                            <%=strDesc  %>
                            <%--<p>
                                Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. 
                            </p>
                            <p>
                                At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident, similique sunt in culpa qui officia deserunt mollitia animi, id est laborum et dolorum fuga. Et harum quidem rerum facilis est et expedita distinctio. 
                            </p>
                            <h4>Accusamus et iusto odio dignissimos ducimus qui blanditiis</h4>
                            <ul>
                                <li>Et harum quidem rerum facilis est et expedita distinctio. Nam libero tempore, cum soluta nobis est eligendi.</li>
                                <li>Optio cumque nihil impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est.</li>
                                <li>Omnis dolor repellendus. Temporibus autem quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet ut et voluptates repudiandae.</li>
                                <li>Sint et molestiae non recusandae. Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias.</li>
                                <li>Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</li>
                                <li>Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.</li>
                            </ul>--%>
                        </div>
                    </div>
                    <div class="tab-pane fade" id="information">
                        <div class="information">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="information-content">
                                        <%=strInfoDesc %>
                                        <%--<h4 class="title">Additional Information</h4>
                                        <ul>

                                            <li>Material - Paper, Canva</li>
                                            <li>Packaging - 1 pice poly</li>

                                        </ul>
                                        <ul>
                                            <li>Cash on Delivery - Yes</li>
                                            <li>Payment Method - Cash / Credit Card </li>
                                            <li>Other Paymen Method - Wire Transfer</li>
                                            <li>Order Tracking - Yes</li>
                                        </ul>--%>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                    <div class="tab-pane fade" id="reviews">
                        <div class="reviews">
                            <h4 class="reviews-title">Reviews(<%=strTtlReviews %>)</h4>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="reviews-comment">
                                        <ul class="comment-items">
                                            <%=strSubmittedRevies %>
                                            <%-- <li>
                                                <div class="single-comment">

                                                    <div class="comment-content">
                                                        <div class="comment-name-date">
                                                            <h5 class="name">Adam Gilcrist</h5>
                                                            <span class="date">27 October, 2020</span>
                                                        </div>
                                                        <div class="comment-rating">
                                                            <div class="rating-star" style="width: 80%;"></div>
                                                        </div>
                                                        <p>Rationally encounter consequences that extremely again is there anyone who loves or pursues or desires to obtain because</p>
                                                    </div>
                                                </div>
                                            </li>
                                            <li>
                                                <div class="single-comment">

                                                    <div class="comment-content">
                                                        <div class="comment-name-date">
                                                            <h5 class="name">Adam Gilcrist</h5>
                                                            <span class="date">27 October, 2020</span>
                                                        </div>
                                                        <div class="comment-rating">
                                                            <div class="rating-star" style="width: 87%;"></div>
                                                        </div>
                                                        <p>Rationally encounter consequences that extremely again is there anyone who loves or pursues or desires to obtain because</p>
                                                    </div>
                                                </div>
                                            </li>
                                            <li>
                                                <div class="single-comment">

                                                    <div class="comment-content">
                                                        <div class="comment-name-date">
                                                            <h5 class="name">Adam Gilcrist</h5>
                                                            <span class="date">27 October, 2020</span>
                                                        </div>
                                                        <div class="comment-rating">
                                                            <div class="rating-star" style="width: 48%;"></div>
                                                        </div>
                                                        <p>Rationally encounter consequences that extremely again is there anyone who loves or pursues or desires to obtain because</p>
                                                    </div>
                                                </div>
                                            </li>--%>
                                        </ul>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="reviews-form">
                                        <h4 class="form-title">Add a Review</h4>

                                        <div class="reviews-rating">
                                            <label>Your Rating:</label>
                                            <ul id="rating" class="rating">
                                                <li class="star" title='Poor' data-value='1'><i class="fa fa-star-o"></i></li>
                                                <li class="star" title='Poor' data-value='2'><i class="fa fa-star-o"></i></li>
                                                <li class="star" title='Poor' data-value='3'><i class="fa fa-star-o"></i></li>
                                                <li class="star" title='Poor' data-value='4'><i class="fa fa-star-o"></i></li>
                                                <li class="star" title='Poor' data-value='5'><i class="fa fa-star-o"></i></li>
                                            </ul>
                                        </div>
                                        <div class="row">
                                            <div class="single-form">
                                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="single-form">
                                                    <%--                                                    <input type="text" placeholder="Name">--%>
                                                    <asp:TextBox ID="txtName" runat="server" placeholder="Name" CssClass="alphaonly"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtName" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="single-form">
                                                    <%--                                                    <input type="email" placeholder="Email">--%>
                                                    <asp:TextBox ID="txtEmail" placeholder="Email" runat="server"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                    <asp:RequiredFieldValidator ID="rfvtxtEmail" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-sm-12">
                                                <div class="single-form">
                                                    <%--                                                    <textarea placeholder="Your Review"></textarea>--%>
                                                    <asp:TextBox ID="txtMessage" runat="server" placeholder=" Your Review" TextMode="MultiLine" Rows="20"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtMessage" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtMessage" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-sm-12">
                                                <div class="single-form">
                                                    <%--                                                    <button class="btn btn-primary btn-hover-dark rounded-pill">Send</button>--%>
                                                    <asp:LinkButton ID="submit" runat="server" Text="Send" CssClass="btn btn-primary btn-hover-dark rounded-pill" OnClick="submit_Click" ValidationGroup="Contact"></asp:LinkButton>
                                                    <asp:TextBox ID="txtpid" runat="server" Style="display: none !important;" ReadOnly="true"></asp:TextBox>
                                                    <asp:HiddenField ID="Rating" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Product Details Tabs End -->

            <!-- Related Products Start -->
            <div <%=Diaplay %> class="related-products section-padding mt-n2 ">
                <div class="section-title">
                    <h2>Related Products</h2>
                    <div class="linesec"></div>
                </div>
                <div class="product-active">
                    <div class="swiper-container">
                        <div class="swiper-wrapper">
                            <%=strTop5Products %>
                            <%--<div class="swiper-slide">
                                <div class="single-product">
                                    <div class="product-image">
                                        <a href="/">
                                            <img src="/assets/img/products/products-lists/pro1.webp" alt="product">
                                            <img class="hover-image" src="assets/img/products/products-lists/pro1-hover.webp" alt="product">
                                        </a>
                                        <span class="product-label percentage">-10%</span>
                                    </div>
                                    <div class="product-content">
                                        <div class="product-category-action">
                                            <div class="product-category">
                                                <a href="#">Abstract painting</a>
                                            </div>
                                            <div class="product-action">
                                                <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                            </div>
                                        </div>
                                        <h4 class="product-title"><a href="/">Beautiful seven running horses canvas big wall painting</a></h4>
                                        <div class="star-rating" data-rating="5.0">
                                            <div class="rating-counter">(23 reviews)</div>
                                            <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                        </div>
                                        <div class="product-price">
                                            <span class="old-price">₹2000</span>
                                            <span class="sale-price">₹1500</span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="swiper-slide">
                                <!-- Single-Product Start -->
                                <div class="single-product">
                                    <div class="product-image">
                                        <a href="/">
                                            <img src="assets/img/products/products-lists/pro2.webp" alt="product">
                                            <img class="hover-image" src="assets/img/products/products-lists/pro2-hover.webp" alt="product">
                                        </a>

                                    </div>
                                    <div class="product-content">
                                        <div class="product-category-action">
                                            <div class="product-category">
                                                <a href="#">Abstract painting</a>
                                            </div>
                                            <div class="product-action">
                                                <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                            </div>
                                        </div>
                                        <h4 class="product-title"><a href="/">Lord buddha meditating statue canvas wall painting</a></h4>
                                        <div class="star-rating" data-rating="5.0">
                                            <div class="rating-counter">(23 reviews)</div>
                                            <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                        </div>
                                        <div class="product-price">
                                            <span class="old-price">₹3000</span>
                                            <span class="sale-price">₹2500</span>
                                        </div>
                                    </div>
                                </div>
                                <!-- Single-Product End -->
                            </div>
                            <div class="swiper-slide">
                                <!-- Single-Product Start -->
                                <div class="single-product">
                                    <div class="product-image">
                                        <a href="/">
                                            <img src="assets/img/products/products-lists/pro3.webp" alt="product">
                                            <img class="hover-image" src="assets/img/products/products-lists/pro3-hover.webp" alt="product">
                                        </a>

                                    </div>
                                    <div class="product-content">
                                        <div class="product-category-action">
                                            <div class="product-category">
                                                <a href="#">Realism painting</a>
                                            </div>
                                            <div class="product-action">
                                                <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                            </div>
                                        </div>
                                        <h4 class="product-title"><a href="/">Lord shiva with moon on the head wall painting</a></h4>
                                        <div class="star-rating" data-rating="5.0">
                                            <div class="rating-counter">(23 reviews)</div>
                                            <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                        </div>
                                        <div class="product-price">
                                            <span class="old-price">₹4000</span>
                                            <span class="sale-price">₹3500</span>
                                        </div>
                                    </div>
                                </div>
                                <!-- Single-Product End -->
                            </div>
                            <div class="swiper-slide">
                                <!-- Single-Product Start -->
                                <div class="single-product">
                                    <div class="product-image">
                                        <a href="/">
                                            <img src="assets/img/products/products-lists/pro4.webp" alt="product">
                                            <img class="hover-image" src="assets/img/products/products-lists/pro4-hover.webp" alt="product">
                                        </a>
                                        <span class="product-label percentage">-10%</span>
                                    </div>
                                    <div class="product-content">
                                        <div class="product-category-action">
                                            <div class="product-category">
                                                <a href="#">Abstract painting</a>
                                            </div>
                                            <div class="product-action">
                                                <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                            </div>
                                        </div>
                                        <h4 class="product-title"><a href="/">Shahada islamic calligraphy wall painting</a></h4>
                                        <div class="star-rating" data-rating="5.0">
                                            <div class="rating-counter">(33 reviews)</div>
                                            <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                        </div>
                                        <div class="product-price">
                                            <span class="old-price">₹2000</span>
                                            <span class="sale-price">₹1500</span>
                                        </div>
                                    </div>
                                </div>
                                <!-- Single-Product End -->
                            </div>
                            <div class="swiper-slide">
                                <!-- Single-Product Start -->
                                <div class="single-product">
                                    <div class="product-image">
                                        <a href="/">
                                            <img src="assets/img/products/products-lists/pro5.webp" alt="product">
                                            <img class="hover-image" src="assets/img/products/products-lists/pro5-hover.webp" alt="product">
                                        </a>

                                    </div>
                                    <div class="product-content">
                                        <div class="product-category-action">
                                            <div class="product-category">
                                                <a href="#">Abstract painting</a>
                                            </div>
                                            <div class="product-action">
                                                <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                            </div>
                                        </div>
                                        <h4 class="product-title"><a href="/">Lord krishna playing flute premium wall painting</a></h4>
                                        <div class="star-rating" data-rating="5.0">
                                            <div class="rating-counter">(100 reviews)</div>
                                            <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                        </div>
                                        <div class="product-price">
                                            <span class="old-price">₹5000</span>
                                            <span class="sale-price">₹4000</span>
                                        </div>
                                    </div>
                                </div>
                                <!-- Single-Product End -->
                            </div>--%>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Related Products End -->
        </div>
    </div>
    <script src="/Admin/js/jquery-3.3.1.js"></script>

    <script>
        $(document).ready(function () {

            $("#rating li i").click(function () {
                $(this).parent().removeClass("active");
                $(this).parent().addClass("active");
                var value = $(this).parent().attr("data-value");
                $("#<%=Rating.ClientID%>").val(value);
            });

        })
    </script>

    <!-- Product Details End -->
</asp:Content>

