using InstamojoAPI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web;

using System.Web.Query.Dynamic;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pay_now : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategories, strUserName = "";
    public string strScrollText = "", strMobLogin = "", strDeskLogin = "", strMobLogText = "", strDeskText = "", strOrders = "", strDeskNavCategory = "", strMobNavCategories = "", strDelivery = "", strBilling = "", strSubTotal = "", strShipping = "", strDiscount = "", strCoupnDiscount = "", strTax = "", strTotal = "", buyerAmount = "", orderIdd = "", buyerName = "", BuyerMobile = "", buyerEmail = "", paybleAmount = "", strRazorId = "", strRazorSecret = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        //GetPaymentKeys();
        //CreateOrder();
        bindValues();

        if (!IsPostBack)
        {
            bindCategories();

        }
        //if (Request.Cookies["ca_i"] == null)
        //{
        //    CreateVisitedUser();
        //    strDeskLogin = "/login";

        //    //strDeskLogin = "/login";

        //    //liAccount.Visible = liLogName.Visible = false;
        //    //liRegister.Visible = liLogin.Visible = true;
        //}
        //else
        //{
        //    strDeskLogin = "/account";

        //    //liAccount.Visible = liLogName.Visible = true;
        //    //liRegister.Visible = liLogin.Visible = false;
        //    GetUserDestails();
        //}
    }

    private void bindValues()
    {
        if (Request.QueryString["order"] == null)
        {
            Response.Redirect("/");
        }
        try
        {
            double cost = 0;
            string orderid = Convert.ToString(Request.QueryString["order"]);
            Session["orderid"] = orderid;
            string cart = string.Empty;
            var ord = Reports.GetSingleOrderDetails(con, Request.QueryString["order"]).FirstOrDefault();
            if (ord != null)
            {
                strBilling = ord.BillingAddress;
                strDelivery = ord.DeliveryAddress;
                cost = Convert.ToDouble(ord.TotalPrice);
                strSubTotal = ord.SubTotal == "0" || ord.SubTotal == "" || ord.SubTotal == null ? "0" : Convert.ToDecimal(ord.SubTotal).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                strShipping = ord.ShippingPrice == "0" || ord.ShippingPrice == "" || ord.ShippingPrice == null ? "0" : Convert.ToDecimal(ord.ShippingPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                strDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                strCoupnDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                //strTax = Convert.ToDecimal(ord.Tax).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                strTotal = Convert.ToDecimal(ord.TotalPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));

                //divDiscount.Visible = false;
                //buyerEmail = ord.EmailId;
                //buyerName = ord.UserName;
                //BuyerMobile = ord.Contact;

                //paybleAmount = cost.ToString();
                //buyerAmount = cost.ToString();
                ////buyerAmount = (cost * 100).ToString();

                //Session["payble"] = buyerAmount;

                //Dictionary<string, object> input = new Dictionary<string, object>();
                //input.Add("amount", buyerAmount); // this amount should be same as transaction amount
                //input.Add("currency", "INR");
                //input.Add("receipt", orderid);
                //input.Add("payment_capture", 1);
                //RazorpayClient client = new RazorpayClient(strRazorId, strRazorSecret);
                //ServicePointManager.Expect100Continue = true;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //Razorpay.Api.Order order = client.Order.Create(input);
                //orderIdd = order["id"].ToString();
                // PayNow(Convert.ToString(orderid), buyerAmount, buyerName, buyerEmail, BuyerMobile);
            }
        }
        catch (Exception ex)
        {

        }
    }

    //public void GetPaymentKeys()
    //{
    //    try
    //    {
    //        strRazorId = ConfigurationManager.AppSettings["razorid"];
    //        strRazorSecret = ConfigurationManager.AppSettings["razorsecret"];
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(Request.Url.PathAndQuery, "GetPaymentKeys", ex.Message);
    //    }
    //}
    //protected void CreateOrder()
    //{
    //    if (Request.QueryString["order"] == null)
    //    {
    //        Response.Redirect("/");
    //    }
    //    try
    //    {
    //        double cost = 0;
    //        string orderid = Convert.ToString(Request.QueryString["order"]);
    //        Session["orderid"] = orderid;
    //        string cart = string.Empty;
    //        var ord = Reports.GetSingleOrderDetails(con, Request.QueryString["order"]).FirstOrDefault();
    //        if (ord != null)
    //        {
    //            strBilling = ord.BillingAddress;
    //            strDelivery = ord.DeliveryAddress;
    //            cost = Convert.ToDouble(ord.TotalPrice);
    //            strSubTotal = ord.SubTotal == "0" || ord.SubTotal == "" || ord.SubTotal == null ? "0" : Convert.ToDecimal(ord.SubTotal).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
    //            strShipping = ord.ShippingPrice == "0" || ord.ShippingPrice == "" || ord.ShippingPrice == null ? "0" : Convert.ToDecimal(ord.ShippingPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
    //            strDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
    //            strCoupnDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
    //            //strTax = Convert.ToDecimal(ord.Tax).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
    //            strTotal = Convert.ToDecimal(ord.TotalPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));



    //            //divDiscount.Visible = false;
    //            buyerEmail = ord.EmailId;
    //            buyerName = ord.UserName;
    //            BuyerMobile = ord.Contact;

    //            paybleAmount = cost.ToString();
    //            buyerAmount = cost.ToString();
    //            //buyerAmount = (cost * 100).ToString();

    //            Session["payble"] = buyerAmount;

    //            //Dictionary<string, object> input = new Dictionary<string, object>();
    //            //input.Add("amount", buyerAmount); // this amount should be same as transaction amount
    //            //input.Add("currency", "INR");
    //            //input.Add("receipt", orderid);
    //            //input.Add("payment_capture", 1);
    //            //RazorpayClient client = new RazorpayClient(strRazorId, strRazorSecret);
    //            //ServicePointManager.Expect100Continue = true;
    //            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
    //            //Razorpay.Api.Order order = client.Order.Create(input);
    //            //orderIdd = order["id"].ToString();
    //            PayNow(Convert.ToString(orderid), buyerAmount, buyerName, buyerEmail, BuyerMobile);

    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }

    //}

    private void bindCategories()
    {
        try
        {
            var cat = Category.GetAllCategory(con);
            for (int i = 0; i < cat.Count; i++)
            {
                string url = "/Shop/" + CommonModel.seourl(cat[i].CategoryUrl.ToLower());
                strCategories += "<li><a href='" + url + "'>" + cat[i].CategoryName + "</a></li>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindCategories", ex.Message);

        }

    }
    public void GetUserDestails()
    {
        try
        {
            List<UserDetails> ud = UserDetails.GetLoggedUser(con, Request.Cookies["ca_i"].Value);
            if (ud.Count > 0)
            {
                strUserName = ud[0].FirstName;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDestails", ex.Message);
        }
    }
    public void CreateVisitedUser()
    {
        if (HttpContext.Current.Request.Cookies["ca_v"] == null)
        {
            HttpCookie cookie = new HttpCookie("ca_v");
            cookie.Value = Guid.NewGuid().ToString();
            cookie.Expires = CommonModel.UTCTime().AddDays(30);
            Response.Cookies.Add(cookie);
        }
    }
    protected void btn_pay_now_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["order"] == null)
        {
            Response.Redirect("/");
        }
        try
        {
            double cost = 0;
            string orderid = Convert.ToString(Request.QueryString["order"]);
            Session["orderid"] = orderid;
            string cart = string.Empty;
            var ord = Reports.GetSingleOrderDetails(con, Request.QueryString["order"]).FirstOrDefault();
            if (ord != null)
            {
                //strBilling = ord.BillingAddress;
                //strDelivery = ord.DeliveryAddress;
                //strSubTotal = ord.SubTotal == "0" || ord.SubTotal == "" || ord.SubTotal == null ? "0" : Convert.ToDecimal(ord.SubTotal).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                //strShipping = ord.ShippingPrice == "0" || ord.ShippingPrice == "" || ord.ShippingPrice == null ? "0" : Convert.ToDecimal(ord.ShippingPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                //strDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                //strCoupnDiscount = ord.Discount == "0" || ord.Discount == "" || ord.Discount == null ? "0" : Convert.ToDecimal(ord.Discount).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                ////strTax = Convert.ToDecimal(ord.Tax).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));
                //strTotal = Convert.ToDecimal(ord.TotalPrice).ToString("C", CultureInfo.CreateSpecificCulture("en-IN"));



                //divDiscount.Visible = false;
                cost = Convert.ToDouble(ord.TotalPrice);

                buyerEmail = ord.EmailId;
                buyerName = ord.UserName;
                BuyerMobile = ord.Contact;

                paybleAmount = cost.ToString();
                buyerAmount = cost.ToString();
                //buyerAmount = (cost * 100).ToString();

                Session["payble"] = buyerAmount;

                //Dictionary<string, object> input = new Dictionary<string, object>();
                //input.Add("amount", buyerAmount); // this amount should be same as transaction amount
                //input.Add("currency", "INR");
                //input.Add("receipt", orderid);
                //input.Add("payment_capture", 1);
                //RazorpayClient client = new RazorpayClient(strRazorId, strRazorSecret);
                //ServicePointManager.Expect100Continue = true;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //Razorpay.Api.Order order = client.Order.Create(input);
                //orderIdd = order["id"].ToString();
                PayNow(Convert.ToString(orderid), buyerAmount, buyerName, buyerEmail, BuyerMobile);

            }
        }
        catch (Exception ex)
        {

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