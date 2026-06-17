using InstamojoAPI;
using Newtonsoft.Json;
using Razorpay.Api;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class checkout : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strSubTotal = "", strTotal = "", strShipping = "", strCarts = "", strDiscount = "", strTax = "", strDeskLogin = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
        BindCart();
        if (!IsPostBack)
        {
            if (Request.Cookies["ca_i"] != null)
            {
                GetUserDetails();
            }
            else
            {
                strDeskLogin = "/Login";
            }
        }
    }
    public void GetUserDetails()
    {
        try
        {
            List<UserDetails> details = UserDetails.GetLoggedUser(conGV, Request.Cookies["ca_i"].Value);
            if (details.Count > 0)
            {
                txtEmail.Text = details[0].EmailId;
                List<UserAddress> addresses = details[0].Address;
                if (addresses.Count > 0)
                {
                    txtAdd1.Text = addresses[0].AddressLine1;
                    txtAdd2.Text = addresses[0].AddressLine2;
                    txtCity1.Text = addresses[0].City;
                    //txtCompany1.Text = txtCompany2.Text = addresses[0].Company;
                    txtFName1.Text = addresses[0].FirstName;
                    txtLName1.Text = addresses[0].LastName;
                    txtsMob.Text = addresses[0].Phone;
                    //txtSup1.Text = addresses[0].AddlInfo;
                    txtPostCode.Text = addresses[0].Zip;
                    //ddlCountry1.SelectedIndex = ddlCountry2.SelectedIndex = addresses[0].Country == "" ? 0 : ddlCountry1.Items.IndexOf(ddlCountry1.Items.FindByText(addresses[0].Country));
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
    }
    public void BindCart()
    {
        try
        {
            List<CartDetails> carts = CartDetails.GetAllCartDetails(conGV);
            if (carts.Count > 0)
            {
                string listings = "";
                decimal price = 0, minShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;

                for (var i = 0; i < carts.Count; i++)
                {
                    //decimal.TryParse(carts[0].ShippingFee, out shipAmount);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);

                    string cutPrice = "";
                    if (carts[i].ActualPrice != "")
                    {
                        cutPrice = "<span class='old-price'>₹" + carts[i].ActualPrice + @"</span>";
                    }
                    var CategoryUrl = carts[i].Category.ToLower();/*.Replace(".", "-").Replace("/", "-").Replace("*", "-").Replace("?", "-").Replace("~", "-").Replace(" ", "-")*/

                    listings += @"<div class='plist-sec d-flex'>
                                        <div class='plist-img'>
                                            <a href='/" + CategoryUrl + "/" + carts[i].ProductUrl + @"'>
                                                <img src='/" + carts[i].ProductImage + @"' alt='Alternate Text' class='img-fluid'></a>
                                        </div>
                                        <div class='plist-detail'>
                                            <h3><a href='/" + CategoryUrl + "/" + carts[i].ProductUrl + @"'>" + carts[i].ProductName + @"</a></h3>
                                            <div class='plist-price d-flex justify-content-between'>
                                                <div class='product-price'>
                                                    " + cutPrice + @" <span class='sale-price'>₹" + carts[i].DiscountPrice + @"</span>
                                                </div>
                                                <div class='pquy'>
                                                    <h6>QTY:" + qty + @"</h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>";

                }
                strCarts = listings;
                lblCoupon.Text = "";
                decimal dis = 0;
                if (txtCoupon.Text.Trim() != "")
                {
                    var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == txtCoupon.Text.Trim()).FirstOrDefault();
                    if (coupon != null)
                    {
                        if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                        {
                            if (coupon.CType == "Value")
                            {
                                decimal.TryParse(coupon.CValue, out dis);
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                                btnApply.Visible = false;
                                btnRemove.Visible = true;
                            }
                            else
                            {
                                decimal perV = 0;
                                decimal.TryParse(coupon.CValue, out perV);
                                dis = (price / (decimal)100) * perV;
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                                btnApply.Visible = false;
                                btnRemove.Visible = true;
                            }
                        }
                        else
                        {
                            lblCoupon.Text = "Invalid coupon code.";
                            lblCoupon.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblCoupon.Text = "Invalid coupon code.";
                        lblCoupon.ForeColor = System.Drawing.Color.Red;
                    }

                }

                decimal tax = 0;
                decimal sh = price > 10000 ? 0 : shipAmount;
                strSubTotal = "₹" + Math.Round(price);
                strTax = "₹" + (Math.Round(price) * (Convert.ToDecimal(0) / Convert.ToDecimal(100)));
                strShipping = "₹" + sh;
                strDiscount = "₹" + Math.Round(dis);
                strTotal = "₹" + Math.Round((price + sh) - dis + (price * (Convert.ToDecimal(0) / Convert.ToDecimal(100))));
            }
            else
            {
                Response.Redirect("/category/All");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCart", ex.Message);
        }
    }
    protected void btnApply_Click(object sender, EventArgs e)
    {
        try
        {
            List<CartDetails> carts = CartDetails.GetAllCartDetails(conGV);
            if (carts.Count > 0)
            {
                string listings = "";
                decimal price = 0, minShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;

                for (var i = 0; i < carts.Count; i++)
                {
                    //decimal.TryParse(carts[0].ShippingFee, out shipAmount);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);

                    string cutPrice = "";
                    if (carts[i].ActualPrice != "")
                    {
                        cutPrice = "<span class='old-price'>₹" + carts[i].ActualPrice + @"</span>";
                    }

                    listings += @"<div class='plist-sec d-flex'>
                                        <div class='plist-img'>
                                            <a href='product-detail.aspx'>
                                                <img src='/" + carts[i].ProductImage + @"' alt='Alternate Text' class='img-fluid'></a>
                                        </div>
                                        <div class='plist-detail'>
                                            <h3><a href='product-detail.aspx'>" + carts[i].ProductName + @"</a></h3>
                                            <div class='plist-price d-flex justify-content-between'>
                                                <div class='product-price'>
                                                    " + cutPrice + @" <span class='sale-price'>₹" + carts[i].DiscountPrice + @"</span>
                                                </div>
                                                <div class='pquy'>
                                                    <h6>QTY:" + qty + @"</h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>";
                }

                strCarts = listings;
                lblCoupon.Text = "";
                decimal dis = 0;

                if (txtCoupon.Text.Trim() != "")
                {
                    var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == txtCoupon.Text.Trim()).FirstOrDefault();
                    if (coupon != null)
                    {
                        if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                        {
                            if (coupon.CType == "Value")
                            {
                                decimal.TryParse(coupon.CValue, out dis);
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                                btnApply.Visible = false;
                                btnRemove.Visible = true;
                            }
                            else
                            {
                                decimal perV = 0;
                                decimal.TryParse(coupon.CValue, out perV);
                                dis = (price / (decimal)100) * perV;
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                                btnApply.Visible = false;
                                btnRemove.Visible = true;
                            }
                        }
                        else
                        {
                            lblCoupon.Text = "Invalid coupon code.";
                            lblCoupon.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblCoupon.Text = "Invalid coupon code.";
                        lblCoupon.ForeColor = System.Drawing.Color.Red;
                    }

                }

                decimal tax = 0;

                decimal sh = price > 10000 ? 0 : shipAmount;
                strSubTotal = "₹" + Math.Round(price);
                strTax = "₹" + (Math.Round(price) * (Convert.ToDecimal(0) / Convert.ToDecimal(100)));
                strShipping = "₹" + sh;
                strDiscount = "₹" + Math.Round(dis);
                strTotal = "₹" + Math.Round((price + sh) - dis + (price * (Convert.ToDecimal(0) / Convert.ToDecimal(100))));
            }
            else
            {
                Response.Redirect("/category/All");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCart", ex.Message);
        }
    }
    protected void btnRemove_Click(object sender, EventArgs e)
    {
        try
        {
            List<CartDetails> carts = CartDetails.GetAllCartDetails(conGV);
            if (carts.Count > 0)
            {
                string listings = "";
                decimal price = 0, minShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;




                for (var i = 0; i < carts.Count; i++)
                {
                    //decimal.TryParse(carts[0].ShippingFee, out shipAmount);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);

                    string cutPrice = "";
                    if (carts[i].ActualPrice != "")
                    {
                        cutPrice = "<span class='old-price'>₹" + carts[i].ActualPrice + @"</span>";
                    }

                    listings += @"<div class='plist-sec d-flex'>
                                        <div class='plist-img'>
                                            <a href='product-detail.aspx'>
                                                <img src='/" + carts[i].ProductImage + @"' alt='Alternate Text' class='img-fluid'></a>
                                        </div>
                                        <div class='plist-detail'>
                                            <h3><a href='product-detail.aspx'>" + carts[i].ProductName + @"</a></h3>
                                            <div class='plist-price d-flex justify-content-between'>
                                                <div class='product-price'>
                                                    " + cutPrice + @" <span class='sale-price'>₹" + carts[i].DiscountPrice + @"</span>
                                                </div>
                                                <div class='pquy'>
                                                    <h6>QTY:" + qty + @"</h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>";

                }
                strCarts = listings;
                lblCoupon.Text = "";
                decimal dis = 0;
                lblCoupon.Text = "";
                if (txtCoupon.Text.Trim() != "")
                {
                    txtCoupon.Focus();
                    txtCoupon.Text = "";
                    btnRemove.Visible = false;
                    btnApply.Visible = true;
                    // rblTitle.SelectedIndex = 0;
                }

                decimal tax = 0;


                decimal sh = price > 10000 ? 0 : shipAmount;
                strSubTotal = "₹" + Math.Round(price);
                strTax = "₹" + (Math.Round(price) * (Convert.ToDecimal(0) / Convert.ToDecimal(100)));
                strShipping = "₹" + sh;
                strDiscount = "₹" + Math.Round(dis);
                strTotal = "₹" + Math.Round((price + sh) - dis + (price * (Convert.ToDecimal(0) / Convert.ToDecimal(100))));

            }
            else
            {
                Response.Redirect("/category/All");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCart", ex.Message);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            lblStatus.Visible = true;

            if (Page.IsValid)
            {

                decimal discprice = 0, actprice = 0, price = 0;
                List<CartDetails> cart = CartDetails.GetAllCartDetails(conGV);
                discprice = cart.Sum(x => (Convert.ToDecimal(x.DiscountPrice) * Convert.ToDecimal(x.Qty)));
                actprice = cart.Sum(x => (Convert.ToDecimal(x.ActualPrice) * Convert.ToDecimal(x.Qty)));
                if (cart.Count > 0)
                {
                    decimal shipAmount = 0;

                    string oid = UserCheckout.GetOMax(conGV);
                    string rMax = UserCheckout.GetRMax(conGV);
                    string oGuid = Guid.NewGuid().ToString();
                    string uid = HttpContext.Current.Request.Cookies["ca_i"] != null ? HttpContext.Current.Request.Cookies["ca_i"].Value : HttpContext.Current.Request.Cookies["ca_v"].Value;
                    string bType = HttpContext.Current.Request.Cookies["ca_i"] != null ? "Customer" : "Guest";
                    //string payType = rblTitle.SelectedItem.Value == "" || rblTitle.SelectedItem.Value != "COD" || rblTitle.SelectedItem.Value == null ? "Payment Gateway" : rblTitle.SelectedItem.Value; 
                    string payType = rblTitle.SelectedValue;
                    string ipAddress = CommonModel.IPAddress();
                    DateTime orderedOn = TimeStamps.UTCTime();

                    double taxAmount = 0;
                    #region Coupon Code
                    decimal dis = 0;
                    CouponCode coupon = null;
                    if (txtCoupon.Text.Trim() != "")
                    {
                        coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == txtCoupon.Text.Trim()).FirstOrDefault();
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
                            items.TaxGroup = cd.TaxGroup == "" ? "0" : "0";
                            items.PriceId = cd.PriceId.ToString();
                            items.Qty = Convert.ToString(cd.Qty);
                            items.Price = cd.DiscountPrice;
                            items.Size = cd.ProductSize;
                            //items.Color = cd.Color;
                            items.ActualPrice = cd.ActualPrice;
                            items.AddedOn = orderedOn;
                            items.ItemNumber = "";
                            items.ProductUrl = cd.ProductUrl;
                            items.ProductImage = cd.ProductImage;
                            items.ProductGuid = cd.ProductGuid;
                            UserCheckout.InsertCheckOutItem(conGV, items);
                        }
                        #endregion

                        #region User Billing Address
                        UserBillingAddress bill = new UserBillingAddress();
                        bill.AddedDateTime = orderedOn;
                        bill.Landmark = txtslAND.Text.Trim();
                        bill.CustomerGSTN = "";
                        bill.Salutation = "";
                        bill.CompanyName = "";
                        bill.Address1 = txtAdd1.Text.Trim();
                        bill.Address2 = txtAdd2.Text.Trim();
                        bill.Block = "";
                        bill.City = txtCity1.Text.Trim();
                        bill.State = txtState1.Text.Trim();
                        //bill.City = ddlCitiesb.Text.Trim();
                        //bill.State = ddlStateb.SelectedValue.Trim();
                        bill.Country = "India";
                        bill.FirstName = txtFName1.Text.Trim();
                        bill.LastName = txtLName1.Text.Trim();
                        // bill.Mobile = txtCCodeMob2.Value + "-" + txtsMob.Text.Trim();
                        bill.Mobile = txtsMob.Text.Trim();
                        bill.OrderGuid = oGuid;
                        bill.UserGuid = uid;
                        bill.Zip = txtPostCode.Text.Trim();
                        bill.EmailId = txtEmail.Text.Trim();
                        bill.AddedIp = ipAddress;
                        UserCheckout.InsertBillingAddress(conGV, bill);
                        #endregion

                        #region User Delivery Address
                        UserDeliveryAddress delA = new UserDeliveryAddress();
                        delA.AddedDateTime = orderedOn;
                        delA.Apartment = "";
                        delA.Block = "";
                        delA.Landmark = txtslAND.Text.Trim() != "" ? txtslAND.Text.Trim() : "";
                        delA.Salutation = "";
                        delA.Address1 = txtAdd1.Text.Trim();
                        delA.Address2 = txtAdd2.Text.Trim();
                        delA.Country = "India";
                        //delA.City = txtCity1.Text.Trim();
                        //delA.State = txtState1.Text.Trim();  
                        delA.City = txtCity1.Text.Trim();
                        delA.State = txtState1.Text.Trim();
                        delA.FirstName = txtFName1.Text.Trim();
                        delA.LastName = txtLName1.Text.Trim();
                        delA.Email = txtEmail.Text.Trim();
                        delA.Mobile = txtsMob.Text.Trim();
                        delA.OrderGuid = oGuid;
                        delA.UserGuid = uid;
                        delA.AddedIp = ipAddress;
                        delA.Zip = txtPostCode.Text.Trim();
                        UserCheckout.InsertDeliveryAddress(conGV, delA);
                        #endregion

                        decimal actdis = 0;
                        actdis = Convert.ToDecimal(actprice) - Convert.ToDecimal(discprice);

                        decimal finalPrice = 0;
                        finalPrice = Convert.ToDecimal(price) + Convert.ToDecimal(shipAmount);

                        #region Order Table
                        Orders od = new Orders();
                        od.LastUpdatedOn = orderedOn;
                        od.LastUpdatedIp = ipAddress;
                        od.OrderedIp = ipAddress;
                        od.OrderGuid = oGuid;
                        od.OrderId = "CAORD" + oid;
                        od.OrderMax = oid;
                        od.OrderOn = orderedOn;
                        od.OrderStatus = "Initiated";
                        //od.GiftPack = cart[0].GiftPack;
                        od.PaymentId = "";
                        od.PaymentMode = payType;
                        od.PaymentStatus = "Initiated";
                        od.ReceiptNo = "";
                        od.RMax = "";
                        od.PromoCode = coupon != null ? txtCoupon.Text.Trim() : "";
                        od.PromoType = coupon != null ? coupon.CType : "";
                        od.PromoValue = coupon != null ? coupon.CValue : "";
                        //od.AddDiscount = dis.ToString(".##") != "" ? dis.ToString(".##") : "0";
                        // od.AddDiscount = dis.ToString(".##");
                        od.CODAmount = (rblTitle.SelectedIndex == 1 ? 0 : 0).ToString();
                        od.Discount = dis.ToString(".##");
                        od.ShippingPrice = shipAmount.ToString(".##");
                        od.SubTotal = discprice.ToString(".##");
                        od.SubTotalWithoutTax = (Convert.ToDecimal(discprice) - Convert.ToDecimal(taxAmount)).ToString(".##");
                        od.Tax = taxAmount.ToString(".##");
                        od.TotalPrice = (finalPrice).ToString(".##");
                        // od.TotalPrice = "1";
                        od.UserGuid = uid;
                        od.UserType = bType;
                        int ord = UserCheckout.CreateUserOrder(conGV, od);
                        if (ord > 0)
                        {
                            Orders orders = new Orders();
                            string rId = UserCheckout.GetRMax(conGV);
                            orders.OrderGuid = oGuid;
                            orders.PaymentStatus = "Not Paid";
                            orders.OrderStatus = "In-Process";
                            orders.PaymentId = "";
                            orders.hostedCheckoutId = "";
                            orders.RMax = rId;
                            orders.ReceiptNo = "WSIR" + rId;
                            int x = UserCheckout.UpdateUserOrder(conGV, orders);
                            if (x > 0)
                            {
                                //CartDetails.RemoveAllItemsFromCart(conGV, uid);
                                //SMSServices.SendOrderSuccess(conGV, txtsMob.Text.Trim(), "WSI" + oid);
                                //UserCheckout.SendToUser(conGV, oGuid);
                                //Response.Redirect("pay-success.aspx?o=" + od.OrderId);
                                if (payType == "COD")
                                {
                                    Response.Redirect("cod-payment-status.aspx?order=" + oGuid);
                                }
                                else
                                {
                                    //Response.Redirect("pay-now.aspx?order=" + oGuid);
                                    double cost = 0;

                                    string orderid = orders.OrderGuid;
                                    string buyerName = txtFName1.Text + txtLName1.Text;
                                    string buyerEmail = txtEmail.Text;
                                    string BuyerMobile = txtsMob.Text;

                                    PayNow(Convert.ToString(orderid), Convert.ToString(finalPrice), buyerName, buyerEmail, BuyerMobile);
                                }
                            }
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after sometime.";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                        #endregion
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
    public void PayNow(string orderid, string amount, string name, string email, string mob)
    {
        if (amount == "")
        {
            amount = "0";
        }
        string Insta_client_id = ConfigurationManager.AppSettings["InstaClient"],
                     Insta_client_secret = ConfigurationManager.AppSettings["InstaSecret"],
                     Insta_Endpoint = InstamojoConstants.INSTAMOJO_API_ENDPOINT,
                     Insta_Auth_Endpoint = InstamojoConstants.INSTAMOJO_AUTH_ENDPOINT;
        Instamojo objClass = InstamojoImplementation.getApi(Insta_client_id, Insta_client_secret, ConfigurationManager.AppSettings["InstaEndPoint"], ConfigurationManager.AppSettings["InstaAuthEndPoint"]);

        PaymentOrder objPaymentRequest = new PaymentOrder();
        //Required POST parameters
        objPaymentRequest.name = name;
        objPaymentRequest.email = email;
        objPaymentRequest.phone = mob;
        objPaymentRequest.amount = Convert.ToDouble(amount);
        objPaymentRequest.transaction_id = orderid; // Unique Id to be provided
        //objPaymentRequest.redirect_url = "https://www.insidepower.in/payment_status.aspx";
        objPaymentRequest.redirect_url = ConfigurationManager.AppSettings["domain"] + "/payment_status.aspx";
        //webhook is optional.
        //objPaymentRequest.webhook_url = "https://www.insidepower.in/webhook";
        if (objPaymentRequest.validate())
        {
            if (objPaymentRequest.emailInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Email is not valid');", true);
            }
            if (objPaymentRequest.nameInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Name is not valid');", true);
            }
            if (objPaymentRequest.phoneInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Phone is not valid');", true);
            }
            if (objPaymentRequest.amountInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Amount is not valid');", true);
            }
            if (objPaymentRequest.currencyInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Currency is not valid');", true);
            }
            if (objPaymentRequest.transactionIdInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id is not valid');", true);
            }
            if (objPaymentRequest.redirectUrlInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Redirect Url Id is not valid');", true);
            }
            if (objPaymentRequest.webhookUrlInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Webhook URL is not valid');", true);
            }
        }
        else
        {
            try
            {
                CreatePaymentOrderResponse objPaymentResponse = objClass.createNewPaymentRequest(objPaymentRequest);
                Response.Redirect(objPaymentResponse.payment_options.payment_url);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Payment URL = '+'" + objPaymentResponse.payment_options.payment_url + "');", true);
                //MessageBox.Show("" + objPaymentResponse.payment_options.payment_url);
            }
            catch (ArgumentNullException ex)
            {
                Response.Write(ex.Message);
            }
            catch (WebException ex)
            {
                Response.Write(ex.Message);
            }
            catch (IOException ex)
            {
                Response.Write(ex.Message);
            }
            catch (InvalidPaymentOrderException ex)
            {
                if (!ex.IsWebhookValid())
                {
                    Response.Write("Webhook is invalid");
                }

                if (!ex.IsCurrencyValid())
                {
                    Response.Write("Currency is Invalid");
                }

                if (!ex.IsTransactionIDValid())
                {
                    Response.Write("Transaction ID is Inavlid");
                }
            }
            catch (ConnectionException ex)
            {
                Response.Write(ex.Message);
            }
            catch (BaseException ex)
            {
                Response.Write(ex.Message);
            }
            catch (Exception ex)
            {
                Response.Write("Error:" + ex.Message);
            }
        }
    }
}