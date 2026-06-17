using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class receipt : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    public string productDetails = "", strTo = "", strDelAddress = "", subTotal = "", strDiscount = "", delCharge = "", FinalPrice = "", payMode = "", orderDate = "", ShipMethod = "", strTax = "", strDeliveryDate = "", strTimeSlot = "", strDeliveryNote = "";
    public string finalDiscount = "", strTransactional = "", strReceiptNo = "", strOrderId = "", strCODCharge = "", subTotalWithoutTax = "", strPaymentStaus = "", strTaxableAmount = "", strTaxPercentage = "", strAddDiscount = "", strDeliveryType = "", strssts = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["ca_i"] != null || Request.Cookies["ca_aid"] != null)
        {
            if (Request.QueryString["o"] != null)
            {
                ProductDetails();
                GetCustDetails();
            }
        }
        else
        {
            Response.Redirect(ConfigurationManager.AppSettings["domain"]);
        }
    }

    public void ProductDetails()
    {
        try
        {
            List<Orders> report = Reports.GetSingleOrderDetails(con, Request.QueryString["o"]).ToList();
            if (report.Count > 0)
            {
                decimal taxAmount = 0;
                strOrderId = Convert.ToString(report[0].OrderId);
                payMode = Convert.ToString(report[0].PaymentMode);
                orderDate = Convert.ToDateTime(report[0].OrderOn).ToString("dd-MMM-yyyy hh:mm:ss tt");
                strReceiptNo = Convert.ToString(report[0].ReceiptNo);
                //strDeliveryDate = report[0].DeliveryDate.ToString("dd-MMM-yyyy");
                //strTimeSlot = report[0].TimeSlot;
                strssts = report[0].OrderStatus;
                strPaymentStaus = report[0].PaymentStatus.ToLower() == "initiated" ? "Not Paid" : report[0].PaymentStatus;
                strDeliveryType = report[0].ShippingType;
                //strDeliveryNote = report[0].GiftPack == "" || report[0].GiftPack == null ? "" : " <table style='width: 100%'><tr style='border: none'><td colspan='5'><p style='color: red; font-weight: bold;'>Gift : <sup>*</sup> " + report[0].GiftPack + "</p></tr></table>";

                decimal tax = 0;
                if (report[0].Tax != "")
                {
                    tax = Convert.ToDecimal(report[0].Tax) / Convert.ToDecimal(2);
                }
                if (report[0].SubTotal == "0" || report[0].SubTotal == "" || report[0].SubTotal == null)
                {
                    trsub.Visible = false;
                }
                else
                {
                    trsub.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].SubTotal, out sub);
                    subTotal = sub.ToString(".00");
                }

                if (report[0].SubTotalWithoutTax == "0" || report[0].SubTotalWithoutTax == "" || report[0].SubTotalWithoutTax == null)
                {
                    trwithoutTax.Visible = false;
                }
                else
                {
                    trwithoutTax.Visible = false;
                    decimal sub = 0;
                    decimal.TryParse(report[0].SubTotalWithoutTax, out sub);
                    subTotalWithoutTax = sub.ToString(".00");
                }
                if (report[0].ShippingPrice == "0" || report[0].ShippingPrice == "" || report[0].ShippingPrice == null)
                {
                    trship.Visible = false;
                }
                else
                {
                    trship.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].ShippingPrice, out sub);
                    delCharge = sub.ToString(".00");

                }
                if (report[0].Discount == "0" || report[0].Discount == "" || report[0].Discount == null)
                {
                    trdis.Visible = false;
                }
                else
                {
                    trdis.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].Discount, out sub);
                    strDiscount = sub.ToString(".00");
                }
                if (report[0].AddDiscount == "0" || report[0].AddDiscount == "" || report[0].AddDiscount == null)
                {
                    trcpdis.Visible = false;
                }
                else
                {
                    trcpdis.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].AddDiscount, out sub);
                    strAddDiscount = sub.ToString(".00");
                }
                if (report[0].CODAmount == "0" || report[0].CODAmount == "" || report[0].CODAmount == null)
                {
                    trcod.Visible = false;
                }
                else
                {
                    trcod.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].CODAmount, out sub);
                    strCODCharge = sub.ToString(".00");

                }
                if (tax == 0)
                {
                    trcgst.Visible = false;
                    trsgst.Visible = false;
                }
                else
                {
                    trcgst.Visible = true; trsgst.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].CODAmount, out sub);
                    strTax = tax.ToString(".00");

                }
                if (report[0].TotalPrice == "0" || report[0].TotalPrice == "" || report[0].TotalPrice == null)
                {
                    trtotal.Visible = false;
                }
                else
                {
                    trtotal.Visible = true;
                    decimal sub = 0;
                    decimal.TryParse(report[0].TotalPrice, out sub);
                    FinalPrice = sub.ToString(".00");

                }
                List<OrderItems> items = Reports.GetOrderItems(con, Request.QueryString["o"]);
                if (items.Count > 0)
                {
                    decimal fPrice = 0;
                    for (int i = 0; i < items.Count; i++)
                    {
                        decimal tax_ = 0, fTax = 0;

                        decimal price = 0, qty = 0;
                        decimal.TryParse(items[i].Quantity, out qty);


                        decimal.TryParse(items[i].Price, out price);
                        fPrice += (qty * price);

                        decimal.TryParse(items[i].TaxPercent, out tax_);


                        //fTax = ((Convert.ToDecimal(0) + tax_) / Convert.ToDecimal(0));
                        fTax = 0; ;
                        //taxAmount += ((Convert.ToDecimal(price) * qty) - ((Convert.ToDecimal(price) * qty) / fTax));
                        taxAmount += 0;





                        productDetails += @"<tr>
                                              <td>" + (i + 1) + @"</td>
                                              <td><b>" + items[i].ProductName + @"</b><br></td>
  <td align='right'>₹ " + (price - ((Convert.ToDecimal(price)) - ((Convert.ToDecimal(price))))).ToString(".##") + @"</td>                                              
<td align='right'>" + ((Convert.ToDecimal(price)) - ((Convert.ToDecimal(price)))).ToString(".##") + " (" + items[i].TaxPercent + @"%)</td>
                                              <td align='right'>" + items[i].Quantity + @"</td> 
                                              <td align='right' colspan='2'>₹ " + ((price) * qty) + @"</td>
                                            </tr>";
                    }
                }
                else
                {
                    Response.Redirect("/orders");
                }

                if (report[0].OState.ToLower() == "karnataka")
                {
                    strTax = (taxAmount / Convert.ToDecimal(0)).ToString(".00");
                    trsgst.Visible = trcgst.Visible = true;
                    trigst.Visible = false;
                }
                else
                {
                    trsgst.Visible = trcgst.Visible = false;
                    trigst.Visible = true;
                    strTax = taxAmount.ToString(".00");
                }
                trdis.Visible = false;
            }
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
        }
    }
    public void GetCustDetails()
    {
        try
        {
            List<UserBillingAddress> billing = DashBoard.GetBillingAddress(con, Request.QueryString["o"]);
            List<UserDeliveryAddress> delivery = DashBoard.GetDeliveryAddress(con, Request.QueryString["o"]);

            if (billing.Count > 0)
            {
                string gstNo = billing[0].CustomerGSTN != "" ? "<b>GST No. : </b>" + billing[0].CustomerGSTN : "";

                string lnd = billing[0].Landmark != "" ? "<br>" + billing[0].Landmark : "";
                strTo = "<b>Name: </b> " + billing[0].FirstName + " " + billing[0].LastName + "<br><b>Email: </b> " + billing[0].EmailId + "<br><b>Contact No: </b> " + billing[0].Mobile + "<br/>" + gstNo + "<br> <b>Address : </b>" + billing[0].Address1 + "<br>" + billing[0].Address2 + lnd + "<br>" + billing[0].City + "-" + billing[0].Zip + ", " + billing[0].State + ", " + billing[0].Country;
            }
            if (delivery.Count > 0)
            {
                string lnd = billing[0].Landmark != "" ? "<br>" + billing[0].Landmark : "";
                strDelAddress = "<b>Name: </b> " + delivery[0].FirstName + " " + delivery[0].LastName + "<br><b>Email: </b>" + delivery[0].Email + "<br/><b>Contact No: </b>" + delivery[0].Mobile + "<br/><b>Address : </b>" + delivery[0].Address1 + "<br>" + delivery[0].Address2 + lnd + "<br>" + delivery[0].City + "-" + delivery[0].Zip + ", " + delivery[0].State + ", " + billing[0].Country;
            }
        }
        catch (Exception ex)
        {

        }
    }
}