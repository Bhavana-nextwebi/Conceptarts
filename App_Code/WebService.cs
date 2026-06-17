using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class WebService : System.Web.Services.WebService
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    #region Cart
    [WebMethod]
    public string GetCartQuantity(string apiKey)
    {
        string ret = "";
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                ret = CartDetails.GetCartQunatity(con);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCartQuantity", ex.Message);
        }
        return ret;
    }

    //[WebMethod]
    //public string AddToCart(string apiKey, string pdid, string prid, string pncd, string qty)
    //{
    //    string res = "";
    //    try
    //    {
    //        string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
    //        if (apiKey == key)
    //        {
    //            if (qty == "undefined")
    //            {
    //                qty = "1";
    //            }
    //            string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
    //            if (uid != "")
    //            {
    //                CartDetails cds = CartDetails.GetCartDetails(con, pdid, prid).SingleOrDefault();
    //                int x;
    //                CartInputs ci = new CartInputs();
    //                ci.pdid = pdid;
    //                ci.prid = prid;
    //                ci.pncd = pncd == "" ? cds != null ? cds.Pincode : "" : pncd;
    //                ci.uguid = uid;
    //                if (cds != null)
    //                {
    //                    ci.qty = Convert.ToInt32(qty) + cds.Qty;
    //                    if (ci.qty > 20)
    //                    {
    //                        ci.qty = 20;
    //                    }

    //                    x = CartDetails.UpdateCart(con, ci);
    //                }
    //                else
    //                {
    //                    ci.qty = Convert.ToInt32(qty);
    //                    if (ci.qty > 20)
    //                    {
    //                        ci.qty = 20;
    //                    }
    //                    ci.isUser = HttpContext.Current.Request.Cookies["d2c_i"] == null ? false : true;
    //                    x = CartDetails.SaveCart(con, ci);
    //                }
    //                if (x > 0)
    //                {
    //                    res = "Success";
    //                }
    //                else if (x == 0)
    //                {
    //                    res = "Not found";
    //                }
    //                else
    //                {
    //                    res = "Error";
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
    //        return "Error";
    //    }
    //    return res;
    //}

    [WebMethod]
    public string NotifyMe(string apiKey, string pdid, string prid, string name, string phone, string email, string message)
    {
        string res = "";
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
                if (uid != "")
                {
                    ProductNotifyMe pm = new ProductNotifyMe();
                    pm.NUserName = name;
                    pm.NEmail = email;
                    pm.NPhone = phone;
                    pm.NMessage = message;
                    pm.UserGuid = uid;
                    pm.ProductId = pdid;
                    pm.PriceId = prid;
                    pm.Status = "Active";
                    int i = ProductNotifyMe.InsertProductNotifyMe(con, pm);
                    if (i > 0)
                    {
                        res = "Success";
                    }
                }

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "NotifyMe", ex.Message);
            return "Error";
        }
        return res;
    }

    [WebMethod]
    public List<CartDetails> GetUserCart(string apiKey)
    {
        List<CartDetails> lcds = new List<CartDetails>();
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
                lcds = CartDetails.GetAllCartDetails(conGV);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserCart", ex.Message);
        }
        return lcds;
    }

    //[WebMethod]
    //public List<CartDetails> UpdateCart(string apiKey, string pdid, string prid, string qty)
    //{
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
    //        if (apiKey == key)
    //        {
    //            string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
    //            if (uid != "")
    //            {
    //                CartDetails cds = CartDetails.GetCartDetails(con, pdid, prid).SingleOrDefault();
    //                CartInputs ci = new CartInputs();
    //                ci.pdid = pdid;
    //                ci.prid = prid;
    //                ci.uguid = uid;
    //                ci.qty = Convert.ToInt32(qty);
    //                if (ci.qty > 20)
    //                {
    //                    ci.qty = 20;
    //                }
    //                CartDetails.UpdateCart(con, ci);
    //            }
    //            newCart = CartDetails.GetAllCartDetails(con);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
    //    }
    //    return newCart;
    //}

    [WebMethod]
    //public List<CartDetails> RemoveCart(string apiKey, string pid, string prid)
    //{
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
    //        if (apiKey == key)
    //        {
    //            CartDetails.DeleteCart(con, pid, prid);
    //            newCart = CartDetails.GetAllCartDetails(con);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveCart", ex.Message);
    //    }
    //    return newCart;
    //}

    #endregion


    #region Wishlist Details
    //   [WebMethod]
    public string GetWishlist(string apiKey)
    {
        string ret = "";
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                ret = Wishlist.GetWishlistQunatity(con);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetWishlist", ex.Message);
        }
        return ret;
    }

    [WebMethod]
    public List<Wishlist> GetUserWishlistDetails(string apiKey, int pno)
    {
        List<Wishlist> lcds = null;
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
                if (uid != "")
                {
                    lcds = Wishlist.GetUserWishlistByUid(con, uid, pno);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserWishlistDetails", ex.Message);
        }
        return lcds;
    }

    [WebMethod]
    public string RemoveWishlist(string apiKey, string pid)
    {
        string x = "";
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
                if (uid != "")
                {
                    int i = Wishlist.DeleteWishlist(con, uid, pid);
                    if (i > 0)
                    {
                        x = "R";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveWishlist", ex.Message);
        }
        return x;
    }

    [WebMethod]
    public string AddWishlist(string apiKey, string pid)
    {
        string x = "";
        Wishlist reswl = null;
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
                if (uid != "")
                {
                    reswl = Wishlist.GetUserWishlistByUidPid(con, uid, pid);
                    Wishlist wl = new Wishlist();
                    wl.UserGuid = uid;
                    wl.ProductId = pid;
                    if (reswl == null)
                    {
                        int i = Wishlist.InsertWishlist(con, wl);
                        if (i > 0)
                        {
                            x = "I";
                        }
                    }
                    else if (reswl != null)
                    {
                        int i = Wishlist.DeleteWishlist(con, uid, pid);
                        if (i > 0)
                        {
                            x = "D";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddWishlist", ex.Message);
        }
        return x;
    }
    #endregion

    #region Pincode Validation
    [WebMethod]
    public string ValidatePincode(string apiKey, string val)
    {
        string x = "";
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                PinCode pd = PinCode.GetAllPincodeByCode(con, val.Trim()).SingleOrDefault();
                if (pd != null)
                {
                    x = "Available";
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ValidatePincode", ex.Message);
        }
        return x;
    }

    [WebMethod]
    public ProductDetails GetProductDetails(string apiKey, int id, string val)
    {
        ProductDetails pds = null;
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                ProductDetails lpds = ProductDetails.GetProductById(con, id.ToString());
                if (lpds != null)
                {
                    pds = new ProductDetails();
                    pds.Category = lpds.Category;
                    pds.InStock = lpds.InStock;
                    pds.productprs = lpds.productprs.OrderBy(s => Convert.ToDouble(s.DiscountPrice)).ToList();
                    pds.productgly = lpds.productgly.OrderBy(s => Convert.ToDouble(s.GalleryOrder)).ToList();
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductDetails", ex.Message);
        }
        return pds;
    }
    #endregion

    #region Auto Complete
    [WebMethod(EnableSession = true)]
    public List<AutoCompleteSearch> AutoComplete(string apiKey, string type, string para)
    {
        List<AutoCompleteSearch> slp = AutoCompleteSearch.GetSearchedProduct(con, para);
        return slp;
    }
    #endregion
    #region Productlistings
    [WebMethod]
    public List<ProductListing> BindProducts(string apiKey, string tp, string cat, string sc, string sort, string pno)
    {
        List<ProductListing> listings = new List<ProductListing>();
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                ProductListingFilter filter = new ProductListingFilter();
                filter.Type = tp;
                filter.CategoryUrl = cat;
                filter.SubCats = sc;
                filter.SortBy = sort;
                filter.PageNo = pno;
                listings = ProductListing.GetAllProductListed(con, filter);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProducts", ex.Message);
        }
        return listings;
    }

    [WebMethod]
    public ProductPrices Prices(string apiKey, string sz, string clr, string pds)
    {
        ProductPrices prices = new ProductPrices();
        try
        {
            string key = ConfigurationManager.AppSettings["siteApiKey"] + CommonModel.IPAddress();
            if (apiKey == key)
            {
                var pricesProduct = ProductPrices.GetProductPriceByPId(con, pds);
                if (clr != "" && sz != "")
                {
                    prices = pricesProduct.Where(x => x.ProductSize == sz).FirstOrDefault();
                }
                else if (clr != "" && sz == "")
                {
                    prices = pricesProduct.FirstOrDefault();
                }
                else if (clr == "" && sz != "")
                {
                    prices = pricesProduct.Where(x => x.ProductSize == sz).FirstOrDefault();
                }
                else
                {
                    prices = null;

                }
            }
            else
            {
                prices = null;
            }
        }
        catch (Exception ex)
        {
            prices = null;
        }
        return prices;
    }

    #endregion

    #region Coupon Code
    [WebMethod(EnableSession = true)]
    public List<CouponCode> GetCouponcode()
    {
        List<CouponCode> newCop = new List<CouponCode>();
        try
        {
            newCop = CouponCode.GetAllCoupon(con).Where(s => s.ExpiryDate.Date >= CommonModel.UTCTime()).ToList();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCouponcode", ex.Message);
        }
        return newCop;
    }
    [WebMethod(EnableSession = true)]
    public List<CouponCode> GetCouponById(string code)
    {
        List<CouponCode> newCop = new List<CouponCode>();
        try
        {
            newCop = CouponCode.GetAllCoupon(con).Where(s => s.ExpiryDate.Date >= CommonModel.UTCTime() && s.CCode.Trim() == code).ToList();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCouponcode", ex.Message);
        }
        return newCop;
    }
    #endregion

    #region Create User Order   

    [WebMethod(EnableSession = true)]
    public string AddUserOrder(string payType, string Coupcode, string name, string contact, string email, string address, string pincode, string city, string state, string CustomerGSTN, string CompanyName)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

        string res = "";
        try
        {
            decimal discprice = 0, actprice = 0, price = 0;
            List<CartDetails> cart = CartDetails.GetAllCartDetails(conGV);

            discprice = cart.Sum(x => (Convert.ToDecimal(x.DiscountPrice) * Convert.ToDecimal(x.Qty)));
            actprice = cart.Sum(x => (Convert.ToDecimal(x.ActualPrice) * Convert.ToDecimal(x.Qty)));
            if (cart.Count > 0)
            {
                string oid = UserCheckout.GetOMax(conGV);
                string rMax = UserCheckout.GetRMax(conGV);
                string oGuid = Guid.NewGuid().ToString();
                string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
                string bType = HttpContext.Current.Request.Cookies["d2c_i"] != null ? "Customer" : "Guest";

                string ipAddress = CommonModel.IPAddress();
                DateTime orderedOn = CommonModel.UTCTime();
                double taxAmount = 0;
                #region Coupon Code
                decimal dis = 0;
                CouponCode coupon = null;
                if (Coupcode != "")
                {
                    coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == Coupcode).FirstOrDefault();
                    if (coupon != null)
                    {
                        if (coupon.ExpiryDate.Date >= CommonModel.UTCTime().Date)
                        {
                            if (coupon.CType == "Value")
                            {
                                decimal.TryParse(coupon.CValue, out dis);
                            }
                            else
                            {
                                decimal perV = 0;
                                decimal.TryParse(coupon.CValue, out perV);
                                dis = (discprice / (decimal)100) * perV;
                                dis = Math.Round(dis);
                            }
                        }
                    }
                }
                #endregion


                price = (discprice - dis);
                if (price > 0)
                {
                    #region Order Items Table
                    foreach (CartDetails cd in cart)
                    {
                        double tax_ = 0, prc = 0, fTax = 0;
                        double.TryParse(cd.TaxGroup, out tax_);

                        double.TryParse(cd.DiscountPrice, out prc);
                        fTax = ((Convert.ToDouble(100) + tax_) / Convert.ToDouble(100));

                        taxAmount += ((Convert.ToDouble(prc) * cd.Qty) - ((Convert.ToDouble(prc) * cd.Qty) / fTax));

                        CheckoutItems items = new CheckoutItems();
                        items.OrderGuid = oGuid;
                        items.ProductId = cd.ProductId.ToString();
                        items.ProductName = cd.ProductName;
                        items.TaxGroup = cd.TaxGroup == "" ? "18" : cd.TaxGroup;
                        items.PriceId = cd.PriceId.ToString();
                        items.Qty = Convert.ToString(cd.Qty);
                        items.Price = cd.DiscountPrice;
                        items.ActualPrice = cd.ActualPrice;
                        items.Size = cd.ProductSize;
                        items.AddedOn = orderedOn;
                        items.ProductUrl = cd.ProductUrl;
                        items.ProductImage = cd.ProductImage;
                        items.ProductGuid = cd.ProductGuid;
                        UserCheckout.InsertCheckOutItem(conGV, items);
                    }
                    #endregion

                    #region User Billing Address
                    UserBillingAddress bill = new UserBillingAddress();
                    bill.FirstName = name;
                    bill.EmailId = email;
                    bill.Address1 = address;
                    bill.Zip = pincode;
                    bill.City = city;
                    bill.State = state;
                    bill.AddedDateTime = orderedOn;
                    bill.Block = "";
                    bill.Country = "India";
                    bill.Mobile = contact;
                    bill.OrderGuid = oGuid;
                    bill.UserGuid = uid;
                    bill.AddedIp = ipAddress;
                    bill.CustomerGSTN = CustomerGSTN;
                    bill.CompanyName = CompanyName;
                    bill.Salutation = "";
                    bill.LastName = "";
                    bill.Address2 = "";
                    bill.Landmark = "";
                    UserCheckout.InsertBillingAddress(conGV, bill);
                    #endregion
                    #region User Delivery Address
                    UserDeliveryAddress delA = new UserDeliveryAddress();
                    delA.AddedDateTime = orderedOn;
                    delA.Apartment = "";
                    delA.Block = "";
                    delA.Landmark = "";
                    delA.Salutation = "";
                    delA.Address1 = address;
                    delA.Address2 = "";
                    delA.City = city;
                    delA.Country = "India";
                    delA.State = state;
                    delA.FirstName = name;
                    delA.LastName = "";
                    delA.Email = email;
                    delA.Mobile = contact;
                    delA.OrderGuid = oGuid;
                    delA.UserGuid = uid;
                    delA.AddedIp = ipAddress;
                    delA.Zip = pincode;

                    UserCheckout.InsertDeliveryAddress(conGV, delA);
                    #endregion
                    decimal actdis = 0;
                    actdis = Convert.ToDecimal(actprice) - Convert.ToDecimal(discprice);
                    #region Shipping price
                    decimal shipAmount = 0;
                    shipAmount = discprice > 1000 ? 0 : Convert.ToDecimal(1);
                    #endregion
                    decimal finalPrice = 0;
                    finalPrice = Convert.ToDecimal(price) + Convert.ToDecimal(shipAmount);
                    decimal adv = 0, blnc = 0;
                    if (payType.ToLower() == "cod20")
                    {
                        adv = Math.Round((finalPrice / (decimal)100) * 20);
                        blnc = Math.Round(finalPrice - adv);
                    }
                    else
                    {
                        adv = finalPrice;
                        blnc = 0;
                        //Response.Write(adv);
                    }
                    #region Order Table
                    string orid = UserCheckout.GetOMax(conGV);
                    Orders od = new Orders();
                    od.LastUpdatedOn = orderedOn;
                    od.LastUpdatedIp = ipAddress;
                    od.OrderedIp = ipAddress;
                    od.OrderGuid = oGuid;
                    //od.OrderId = "MGB" + oid;
                    od.OrderId = "D2CORD" + orid;// + oid;
                    od.UserName = name;
                    od.EmailId = email;
                    od.Contact = contact;
                    od.OrderMax = oid;
                    od.OrderOn = orderedOn;
                    od.OrderStatus = "Initiated";
                    od.PaymentId = "";
                    od.PaymentMode = payType;
                    od.PaymentStatus = "Initiated";
                    od.ReceiptNo = "";
                    od.RMax = "";
                    od.PromoCode = coupon != null ? Coupcode : "";
                    od.PromoType = coupon != null ? coupon.CType : "";
                    od.PromoValue = coupon != null ? coupon.CValue : "";
                    od.AddDiscount = dis.ToString(".##");
                    od.CODAmount = "0";
                    od.AdvAmount = Convert.ToString(adv);
                    od.BalAmount = Convert.ToString(blnc);
                    od.Discount = actdis.ToString(".##");
                    od.ShippingPrice = shipAmount.ToString(".##");
                    od.SubTotal = discprice.ToString(".##");
                    od.SubTotalWithoutTax = (Convert.ToDecimal(discprice) - Convert.ToDecimal(taxAmount)).ToString(".##");
                    od.Tax = taxAmount.ToString(".##");
                    od.TotalPrice = (finalPrice).ToString(".##");
                    od.UserGuid = uid;
                    od.UserType = bType;

                    int ord = UserCheckout.CreateUserOrder(conGV, od);
                    if (ord > 0)
                    {
                        //CartDetails.RemoveAllItemsFromCart(conGV, uid);


                        res = "Sucess|" + oGuid;

                    }
                    else
                    {
                        res = "Fail";
                    }

                    #endregion

                }
            }
        }
        catch (Exception ex)
        {
            res = "Fail";
        }
        return res;
    }


    #endregion

}