
$(document).ready(function () {
    GetUserCart();
    BindProducts();
    /*------------- Detail page to Cart ----------------*/
    $(document.body).one("click", ".btnAddToCartP", function (e) {

        e.preventDefault();
        $(".btnAddToCartP").empty();
        $(".btnAddToCartP").append("Please wait...");
        var id = $(this).attr('data-id');
        //var pid = $("#ddlPriceSize").val();
        var qty = $("#product_quantity").val();

        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/AddToCart",
            async: false,
            data: "{id:'" + id + "', qty:'" + qty + "'}",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                if (res.d.length > 0)
                    window.location.href = "/cart.aspx";
            }
        });

        $(".btnAddToCartP").empty();
        $(".btnAddToCartP").append("<i class='zmdi zmdi-shopping-cart'></i>Add to cart");
    });

    $(document.body).on("click", ".qPlus", function () {
        var val = $("#product_quantity").val();
        if (!isNaN(val)) {
            $("#product_quantity").val(parseInt(val) + 1);
        }
    });
    $(document.body).on("click", ".qMinus", function () {
        var val = $("#product_quantity").val();
        if (!isNaN(val)) {
            if (parseInt(val) > 1) {
                $("#product_quantity").val(parseInt(val) - 1);
            }
        }
    });

    /*------------- Listing page to Cart ----------------*/
    $(document.body).on("click", ".btnToCart", function (e) {

        e.preventDefault();
        var id = $(this).attr('data-id');
        //var pid = $(this).attr('data-pid');

        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/AddToCart",
            async: false,
            data: "{id:'" + id + "', qty:'1'}",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {

                if (res.d.length > 0) {
                    //CartDetailBindMini(res.d);
                    CartDetailBind(res.d);
                    CartDetailBindMobile(res.d);
                    $("#success-alert").css("display", "block");
                    $("#Successmessage").empty();
                    $("#Successmessage").append("<strong>Success! </strong>Product added to cart successfully.");
                    $("#success-alert").fadeTo(2000, 500).slideUp(500, function () {
                        $("#success-alert").slideUp(500);
                    });
                }
            }
        });
    });

    /*------------- Cart ----------------*/
    $(document.body).on("click", ".cPlus", function (e) {

        e.preventDefault();
        var id = $(this).attr('id').split('_')[1];
        var val = $("#cQty_" + id).val();
        if (!isNaN(val)) {
            $("#cQty_" + id).val(parseInt(val) + 1);
            UpdateCart(id, $("#cQty_" + id).val());
        }
    });

    $(document.body).on("click", ".removeCart", function () {
        var id = $(this).attr('data-id');
        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/RemoveCart",
            data: "{id:'" + id + "' }",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                CartDetailBind(res.d);
                CartDetailBindMobile(res.d);
                CartDetailBindMini(res.d);
                CartDetailBindPopup(res.d);
            }
        });
    });

    $(document.body).on("click", ".cMinus", function (e) {

        e.preventDefault();
        var id = $(this).attr('id').split('_')[1];
        var val = $("#cQty_" + id).val();
        if (!isNaN(val)) {
            $("#cQty_" + id).val(parseInt(val) - 1);
            if ((parseInt(val) - 1) < 1) {
                RemoveCart(id);
            }
            else {
                UpdateCart(id, $("#cQty_" + id).val());
            }
        }
    });

    /*------------- Listing page Filters ----------------*/
    $(document.body).on("click", ".clschk input", function () {

        var $elem = $(this);
        var $hasClass = $elem.hasClass("checkeddata");
        $elem.parent().find("input:checkbox").removeClass("checkeddata");
        $(".chkshoplst_mob input").removeClass("checkeddata");
        if (!$hasClass) {
            $elem.addClass("checkeddata");
            $(".chkshoplst_mob").find("[datac-name='" + $elem.attr("data-id") + "']").addClass("checkeddata");
        }
        BindProducts();
    });
    $(document.body).on('change', ".sortby_product_list", function () {

        var txt = $(this).attr("data-text");

        $(".sortby_product_list option").each(function () {
            $(this).removeClass("selected");
        });
        $(this).addClass("selected");
        BindProducts();
    });
    $(document.body).on("click", ".js-Price", function () {
        var Price = $(this).attr("data-val");
        $(".js-Price").each(function () {
            $(this).removeClass("selected");
        });
        $(this).addClass("selected");
        BindProducts();
    });

    /*------------- Pagination Starts ----------------*/
    $(document.body).on('click', ".pVClick", function () {

        var ele = $(this);//.parent();
        $(".vPagination li a").removeClass("active");
        ele.addClass("active");
        BindProducts();
    });
    $(document.body).on('click', ".prVClick", function () {
        var ele = $(this);//.parent();
        $(".vPagination li a").removeClass("active");
        ele.addClass("active");
        BindProducts();
    });
    $(document.body).on('click', ".nxVClick", function () {
        var ele = $(this);//.parent();
        $(".vPagination li a").removeClass("active");
        ele.addClass("active");

        BindProducts();
    });
    /*------------- Pagination Ends ----------------*/

});

/*------------- Binding Listing page Products ----------------*/
function BindProducts() {

    var pno = "1";
    var sc = "";
    var sort = "";
    sort = $(".sortby_product_list .selected").text();
    var prc = $(".product_price .selected").attr("data-val") === undefined || $(".product_price .selected").attr("data-val") === "" ? "" : $(".product_price .selected").attr("data-val");
    var typ = GetUrlIndex1();

    $(".clschk .checkeddata").each(function () {
        sc += $(this).attr("data-id") + "|";
    });

    if ($(".vPagination li a").hasClass("active")) {
        pno = $(".vPagination li a.active").attr("data-val");
    }

    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/GetProductDetails",
        data: "{Sort:'" + sort + "',Price:'" + prc + "',Category:'" + sc + "',typ:'" + typ + "',Pno:'" + pno + "'}",
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            var products = res.d;
            var strStayList = "";
            var strClear = "";
            var productCount = 0;
            for (var i = 0; i < products.length; i++) {


                var typeUrl = products[i].Category;
                var url = typeUrl + "/" + products[i].ProductUrl;

                var act = products[i].ProductActualPrice === "" ? 0 : parseFloat(products[i].ProductActualPrice);
                var dis = products[i].ProductDiscountPrice === "" ? 0 : parseFloat(products[i].ProductDiscountPrice);
                var taggg = ""; var disPrice = "";
                var per = Math.round(parseFloat(100) - (parseFloat(dis) / (parseFloat(act) / parseFloat(100))));
                if (per > 0) {
                    disPrice = "<span class='old-price'>₹" + parseFloat(act).toFixed(2) + "</span>";
                    taggg = "<span class='product-label percentage'>-" + per + "%</span>";
                } else {
                    taggg = "<span class='product-label percentage'>New</span>";
                }

                var Stock = products[i].InStock === "Yes" ? "<a href='javascript:void(0)' class='action btnToCart' data-tooltip='tooltip' data-placement='top' title='Add to Cart' data-id='" + products[i].Id + "'><i class='fa fa-shopping-cart'></i></a>" : "<a href='javascript:void(0)' class='action outstock' data-tooltip='tooltip' data-placement='top' title='Out of stock' data-id='" + products[i].Id + "'><i class='fa fa-shopping-cart'></i></a>";


                productCount = products[0].ProductCount == "" ? 0 : parseInt(products[0].ProductCount);
                strStayList += "<div class='col-lg-4 col-sm-6'>";
                strStayList += "<div class='single-product'>";
                strStayList += "<div class='product-image'>";
                strStayList += "<a href='/" + url + "'>";
                strStayList += "<img src='/" + products[i].ProductImage + "' alt='product'>";
                strStayList += "<img class='hover-image' src='/" + products[i].ProductHoverImage + "' alt='product'>";
                strStayList += "</a>";
                strStayList += taggg
                strStayList += "</div>";
                strStayList += "<div class='product-content'>";
                strStayList += " <div class='product-category-action'>";
                strStayList += "<div class='product-category'>";
                strStayList += "<a href='javascript:void(0)'>" + products[i].ProductTag + "</a>";
                strStayList += "</div>";
                strStayList += "<div class='product-action'>";
                strStayList += Stock
                strStayList += "</div>";
                strStayList += "</div>";
                strStayList += "<h4 class='product-title'><a href='/" + url + "'>" + products[i].ProductName + "</a></h4>";
                //strStayList += "<div class='star-rating' data-rating='5.0'>";
                //strStayList += "<div class='rating-counter'>(23 reviews)</div>";
                //strStayList += "<span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span>";
                //strStayList += "</div>";
                strStayList += "<div class='product-price'>";
                strStayList += disPrice + "<span class='sale-price'>₹" + parseFloat(dis).toFixed(2) + "</span>";
                strStayList += "</div>";
                strStayList += "</div>";
                strStayList += "</div>";
                strStayList += "</div>";

            };
            $(".plist").empty();
            $(".clsclear").empty();
            if (products.length > 0) {
                BindLPage(6, parseInt(pno), productCount);
                $(".plist").append(strStayList);
                $(".vapagination").show();
                $(".clsborder").show();
            }
            else {
                $(".plist").append("</br></br></br><center><h3>(0) results found.....</h3></center>");
                $(".vapagination").hide();
                $(".clsborder").hide();
            }

        }
    });

}

/*------------- Binding Pagination ----------------*/
function BindLPage(pageS, cPage, pCount) {

    $(".vPagination").empty();
    var noOfPagesCreated = ~~(parseFloat(pCount) / parseInt(pageS));
    var isExtra = (parseFloat(pCount) % parseInt(pageS)) === 0 ? 0 : 1;
    noOfPagesCreated = noOfPagesCreated + isExtra;
    var pagesss = "";
    var np = parseInt(cPage) % 5 === 0 ? (parseInt(cPage) / parseInt(5) - 1) : parseInt(cPage) / parseInt(5);
    var nearestNextP = (~~np + 1) * 5;
    var pLength = noOfPagesCreated < parseInt(nearestNextP) ? noOfPagesCreated : parseInt(nearestNextP);
    var startPage = (parseInt(nearestNextP) - 4);
    var a = 1;
    var b = 1;
    for (var i = startPage; i <= pLength; i++) {
        if (cPage != i) {
            pagesss += "<li class='page-item'><a href='javascript:void(0);' class='page-link pVClick' data-val='" + (i) + "'>" + (i) + "</a></li>";
        }
        else {
            b = i;
            pagesss += "<li class='page-item'><a href='javascript:void(0);' class='page-link  pVClick active' data-val='" + (i) + "'>" + (i) + "</a></li>";
        }
        a = i;
    }
    if (noOfPagesCreated > pLength) {
        pagesss += "<li  class='page-item'><a href='javascript:void(0);' class='page-link pVClick' data-val='" + (pLength + 1) + "'>...</a></li>";
        pagesss += "<li  class='page-item'><a href='javascript:void(0);' class='page-link pVClick' data-val='" + (noOfPagesCreated) + "'>" + (noOfPagesCreated) + "</a></li>";
    }
    var prvPg = startPage == 1 ? 1 : startPage - 1;
    var pgnPrev = "";
    var pgnNext = "";
    if (pLength >= 2) {
        if (cPage == 1) {
            var val = (cPage + 1);
            pgnNext = "<li  class='page-item'><a data-val='" + val + "' class='next page-link nxVClick' href='javascript:void();'><i class='fa fa-angle-double-right''></i></a></li>";
        }
        else if (cPage == a) {
            var val = (a - 1);
            pgnPrev = "<li  class='page-item'><a data-val='" + val + "' class='prev page-link prVClick' href='javascript:void();'><i class='fa fa-angle-double-left''></i></a></li>";
        }
        else if (cPage > 1 && cPage < a) {
            var val1 = b - 1;
            var val2 = b + 1;
            pgnPrev = "<li  class='page-item'><a data-val='" + val1 + "' class='prev page-link prVClick' href='javascript:void();'><i class='fa fa-angle-double-left''></i></a></li>";
            pgnNext = "<li  class='page-item'><a data-val='" + val2 + "' class='next page-link nxVClick' href='javascript:void();'><i class='fa fa-angle-double-right''></i></a></li>";
        }
    }
    $(".vPagination").append(pgnPrev + pagesss + pgnNext);
};

/*------------- Binding Cart ----------------*/
function UpdateCart(id, qty) {

    if (parseInt(qty) > 0) {
        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/UpdateCart",
            data: "{id:'" + id + "', qty:'" + qty.toString() + "' }",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                CartDetailBind(res.d);
                CartDetailBindMobile(res.d);

            }
        });
    }
    else {
        alert("Minimum quantity should be 1");
    }

};
function RemoveCart(id) {

    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/RemoveCart",
        data: "{id:'" + id + "' }",
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            //CartDetailBindMini(res.d);
            CartDetailBind(res.d);
            CartDetailBindMobile(res.d);

        }
    });
};
function GetUserCart() {

    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/GetUserCart",
        data: "{}",
        async: true,
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            //CartDetailBindMini(res.d);
            CartDetailBind(res.d);
            CartDetailBindMobile(res.d);
        }
    });
}
function CartDetailBind(products) {

    var listings = "";
    var price = 0, actPrice = 0, act = 0, act = 0, minShip = 0, shipAmount = 0, pqtys = 0;
    for (var i = 0; i < products.length; i++) {

        //minShip = parseFloat(products[0].MinimumShipping === "" ? "0" : products[0].MinimumShipping);
        //shipAmount = parseFloat(products[0].ShippingCost === "" ? "0" : products[0].ShippingCost); 
        var CatUrl = products[i].Category;
        var url = "/" + CatUrl + "/" + products[i].ProductUrl;

        var qty = parseFloat(products[i].Qty);
        // actPrice = (parseFloat(products[i].ActualPrice) * qty);
        price += (parseFloat(products[i].DiscountPrice) * qty);

        pqtys += parseFloat(products[i].Qty);

        var act = products[i].ActualPrice === "" ? 0 : parseFloat(products[i].ActualPrice);
        var dis = products[i].DiscountPrice === "" ? 0 : parseFloat(products[i].DiscountPrice);

        shipAmount = products[0].ShippingFee === "" ? 0 : parseFloat(products[0].ShippingFee);

        listings += "<tr>";
        listings += "<td class='product-image'>";
        listings += "<a href='" + url + "'><img src='/" + products[i].ProductImage + "' alt=''></a>";
        listings += "</td>";
        listings += "<td class='product-name'>";
        listings += "<a class='name' href='" + url + "'>" + products[i].ProductName + "</a>";
        listings += "</td>";
        listings += "<td class='product-price'>";
        //listings += "<span class='unit-price'>₹" + parseFloat(dis).toFixed(2) + "</span>";
        listings += "<span class='old-price'>₹" + parseFloat(act).toFixed(2) + "</span>";
        listings += "<span class='sale-price'>₹" + parseFloat(dis).toFixed(2) + "</span>";
        listings += "</td>";
        listings += "<td class='product-quantity'>";
        listings += "<div class='product-quantity d-inline-flex'>";
        listings += "<button type='button' id='m_" + products[i].ProductId + "' class='sub cMinus'>-</button>";
        listings += "<input type='text' readonly id='cQty_" + products[i].ProductId + "' value='" + products[i].Qty + "' />";
        listings += "<button type='button' id='p_" + products[i].ProductId + "' class='add cPlus'>+</button>";
        listings += "</div>";
        listings += "</td>";
        listings += "<td class='product-price'>";
        listings += "<div class='product-price'>";
        //listings += "<span class='old-price'>₹" + parseFloat(actPrice).toFixed(2) + "</span>";
        listings += "<span class='sale-price'>₹" + parseFloat(products[i].DiscountPrice) * qty + "</span>";
        listings += "</div>";
        listings += "</td>";
        listings += "<td class='product-action'>";
        listings += "<a class='close removeCart' title='Remove this item' data-id='" + products[i].ProductId + "' href='javascript:void()'><span class='material-icons'>clear</span></a>";
        listings += "</td>";
        listings += "</tr>";
        //listings += "</div>";
        //listings += "</td>";
        //listings += "<td class='cart_total text-right'>";
        //listings += "<span class='amount'>₹" + (parseFloat(products[i].DiscountPrice) * qty).toFixed(2) + "</span>";
        //listings += "</td>";
        //listings += "</tr>";

    }

    $(".cartList").empty();

    if (products.length > 0) {

        $(".crtQty").empty();
        $(".crtQty").append(pqtys);

        $(".subTotal").empty();
        $(".shipping").empty();
        $(".finalPrice").empty();
        var sh = 0;
        $(".subTotal").append("₹" + price.toFixed(2));
        $(".shipping").append("₹" + sh.toFixed(2));
        $(".finalPrice").append("₹" + (price + sh).toFixed(2));
        $(".divCheckout").css("display", "block");
        $(".cartList").append(listings);
        $("#cart_summary").css("display", "block");
        $(".divNoItem").css("display", "none");
    }
    else {
        $(".crtQty").empty();
        $(".crtQty").append("0");
        $(".divNoItem").css("display", "block");
        $(".divCheckout").css("display", "none");
        $("#cart_summary").css("display", "none");
    }
}
function CartDetailBindMobile(products) {

    var listings = "";
    var price = 0, actPrice = 0, act = 0, act = 0, minShip = 0, shipAmount = 0, pqtys = 0;
    for (var i = 0; i < products.length; i++) {

        //minShip = parseFloat(products[0].MinimumShipping === "" ? "0" : products[0].MinimumShipping);
        //shipAmount = parseFloat(products[0].ShippingCost === "" ? "0" : products[0].ShippingCost); 

        var qty = parseFloat(products[i].Qty);
        // actPrice = (parseFloat(products[i].ActualPrice) * qty);
        var CatUrl = products[i].Category;
        var url = "/" + CatUrl + "/" + products[i].ProductUrl;
        price += (parseFloat(products[i].DiscountPrice) * qty);

        pqtys += parseFloat(products[i].Qty);

        var act = products[i].ActualPrice === "" ? 0 : parseFloat(products[i].ActualPrice);
        var dis = products[i].DiscountPrice === "" ? 0 : parseFloat(products[i].DiscountPrice);

        shipAmount = products[0].ShippingFee === "" ? 0 : parseFloat(products[0].ShippingFee);

        listings += "<div class='d-flex cart-first-sec '>";
        listings += "<div class='cartimgsec'>";
        listings += "<a href='" + url + "'><img alt='alternative text' class='img-fluid' src='/" + products[i].ProductImage + "'></a>";
        listings += "</div>";
        listings += "<div class='carttextsec'>";
        listings += "<h4><a href='" + url + "'>" + products[i].ProductName + "</a></h4>";
        listings += "<div class='product-price'>";
        listings += "<span class='old-price'>" + parseFloat(act).toFixed(2) + "</span>";
        listings += "<span class='sale-price'>₹" + parseFloat(dis).toFixed(2) + "</span>";
        listings += "</div>";
        listings += "<div class='d-flex align-items-center justify-content-between'>";
        listings += "<div class='qty-sec'>";
        listings += "<div class='product-quantity d-inline-flex'>";
        //listings += "<button type='button' class='sub'>-</button>";
        //listings += "<input type='text' value='1' />";
        //listings += "<button type='button' class='add'>+</button>";
        listings += "<button type='button' id='m_" + products[i].ProductId + "' class='sub cMinus'>-</button>";
        listings += "<input type='text' readonly id='cQty_" + products[i].ProductId + "' value='" + products[i].Qty + "' />";
        listings += "<button type='button' id='p_" + products[i].ProductId + "' class='add cPlus'>+</button>";
        listings += "</div>";
        listings += "</div>";
        listings += "<div class='remove-item'>";
        //listings += "<a class='close' href='#'><span class='material-icons'>clear</span></a>";
        listings += "<a class='close removeCart' title='Remove this item' data-id='" + products[i].ProductId + "' href='javascript:void()'><span class='material-icons'>clear</span></a>";
        listings += "</div>";
        listings += "</div>";
        listings += "</div>";
        listings += "</div>";

    }



    $(".cartListMobile").empty();

    if (products.length > 0) {

        $(".crtQty").empty();
        $(".crtQty").append(pqtys);

        $(".subTotal").empty();
        $(".shipping").empty();
        $(".finalPrice").empty();
        var sh = 0;
        $(".subTotal").append("₹" + price.toFixed(2));
        $(".shipping").append("₹" + sh.toFixed(2));
        $(".finalPrice").append("₹" + (price + sh).toFixed(2));
        $(".divCheckout").css("display", "block");
        $(".cartListMobile").append(listings);
        $("#cart_summary").css("display", "block");
        $(".divNoItem").css("display", "none");
    }
    else {
        $(".crtQty").empty();
        $(".crtQty").append("0");
        $(".divNoItem").css("display", "block");
        $(".divCheckout").css("display", "none");
        $("#cart_summary").css("display", "none");
    }
}

/*------------- To Get Url----------------*/
function GetUrlIndex1() {
    var pageURL = $(location).attr("href");
    var array_fragment = pageURL.split('/');
    var ind = array_fragment[array_fragment.length - 1];
    return ind;

}
function GetUrlIndex2() {
    var pageURL = $(location).attr("href");
    var array_fragment = pageURL.split('/');
    var ind = array_fragment[array_fragment.length - 2];
    return ind;
}   