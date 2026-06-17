using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using InstamojoAPI;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class payment_status : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string payStatus = "", token = "", orderGuid = "", CODOrderGuid = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        #region   4. Get details of this payment order Using TransactionId
        ////  Get details of this payment order Using TransactionId
        try
        {

            //string key = "rzp_test_obKqWxOCW5u38m";
            //string secret = "6qXT5QoiiA6LhSg5d55SA42z";

            //string OrderId = Request.Form["OrderIdd"] == null ? "" : Convert.ToString(Request.Form["OrderIdd"]);
            //string buyerAmount = Request.Form["buyerAmount"] == null ? "" : Convert.ToString(Request.Form["buyerAmount"]);
            //string paymentId = Request.Form["razorpay_payment_id"];
            //Dictionary<string, object> input = new Dictionary<string, object>();
            //input.Add("amount", Convert.ToInt32(Request.Form["buyerAmount"])); // this amount should be same as transaction amount 

            //RazorpayClient client = new RazorpayClient(key, secret);
            //Dictionary<string, string> attributes = new Dictionary<string, string>();
            //attributes.Add("razorpay_payment_id", paymentId);
            //attributes.Add("razorpay_order_id", Request.Form["razorpay_order_id"]);
            //attributes.Add("razorpay_signature", Request.Form["razorpay_signature"]);
            //Utils.verifyPaymentSignature(attributes);
            //Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
            //var sts = payment.Attributes;
            string Insta_client_id = ConfigurationManager.AppSettings["InstaClient"],
                      Insta_client_secret = ConfigurationManager.AppSettings["InstaSecret"],
                      Insta_Endpoint = InstamojoConstants.INSTAMOJO_API_ENDPOINT,
                      Insta_Auth_Endpoint = InstamojoConstants.INSTAMOJO_AUTH_ENDPOINT;
            Instamojo objClass = InstamojoImplementation.getApi(Insta_client_id, Insta_client_secret, ConfigurationManager.AppSettings["InstaEndPoint"], ConfigurationManager.AppSettings["InstaAuthEndPoint"]);

            PaymentOrderDetailsResponse objPaymentRequestDetailsResponse = objClass.getPaymentOrderDetailsByTransactionId(Request.QueryString["transaction_id"]);
            string orderid = Request.QueryString["transaction_id"];
            string paymentId = Request.QueryString["payment_id"];
            string sts = objPaymentRequestDetailsResponse.status;
            //Response.Write(sts);
            Orders orders = new Orders();

            if (sts == "completed")
            {
                string Oid = UserCheckout.GetOrderId(con, orderid);
                string rId = UserCheckout.GetRMax(con);
                orders.OrderGuid = orderid;
                orders.PaymentStatus = "Paid";
                orders.OrderStatus = "In-Process";
                orders.PaymentId = paymentId;
                orders.hostedCheckoutId = "";
                orders.RMax = rId;
                orders.ReceiptNo = "CAORDPR" + rId;
                int x = UserCheckout.UpdateUserOrder(con, orders);
                if (x > 0)
                {
                    CartDetails.RemoveAllItemsFromCart(con, orderid);
                    UserCheckout.SendToUser(con, orderid);
                    Response.Redirect("pay-success.aspx?o=" + Oid);
                }
            }
            else
            {
                string Oid = UserCheckout.GetOrderId(con, orderid);
                string rId = UserCheckout.GetRMax(con);
                orders.OrderGuid = Request.QueryString["oGuid"];
                orders.PaymentStatus = "Failed";
                orders.OrderStatus = "Failed";
                orders.PaymentId = "";
                orders.hostedCheckoutId = "";
                orders.RMax = "";
                orders.ReceiptNo = "";
                int x = UserCheckout.UpdateUserOrder(con, orders);
                //Response.Redirect("pay-error.aspx");
            }

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id = '+'" + objPaymentRequestDetailsResponse.status + "');", true);
            // MessageBox.Show("Transaction Id = " + objPaymentRequestDetailsResponse.transaction_id);
        }
        catch (ArgumentNullException ex)
        {

            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (WebException ex)
        {
            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (Exception ex)
        {
            Response.Write("Error:" + ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        #endregion
    }
}