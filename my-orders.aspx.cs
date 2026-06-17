using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_orders : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserOrders = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        BindUserOrder();
    }
    public void BindUserOrder()
    {
        try
        {
            List<Orders> report = Reports.GetaAllOrders(conGV).Where(s => s.UserGuid == Request.Cookies["ca_i"].Value && s.OrderStatus != "Initiated").ToList();
            if (report.Count > 0)
            {
                for (int i = 0; i < report.Count; i++)
                {
                    var sts = report[i].OrderStatus;
                    var lblCancel = "";
                    var lblReturn = "";
                    if (report[i].OrderStatus != "Cancelled" && report[i].OrderStatus != "Delivered" && report[i].OrderStatus != "Initiated")
                    {
                        lblCancel = @"<a class='shadow-none badge badge-danger order_cancel' href='javascript:void(0);' data-oid='" + report[i].OrderGuid + @"'>Cancel</a>";
                    }
                    else if (report[i].OrderStatus == "Delivered" && (report[i].LastUpdatedOn.AddDays(7).Date > TimeStamps.UTCTime().Date))
                    {
                        lblReturn = @"<a class='shadow-none badge badge-danger order_return' href='javascript:void(0);' data-oid='" + report[i].OrderGuid + @"'>Return</a>";
                    }
                    else if (report[i].OrderStatus == "Cancelled")
                    {
                        lblReturn = @"<a class='shadow-none badge badge-danger ' href='javascript:void(0);'  >Cancelled</a>";
                    }
                    else if (report[i].OrderStatus == "Returned")
                    {
                        lblReturn = @"<a class='shadow-none badge badge-danger ' href='javascript:void(0);'  >Returned</a>";
                    }
                    strUserOrders += @"<tr>
                                            <td><a target='_blank' href='/orderdetails?o=" + report[i].OrderGuid + @"' class='shadow-none badge outline-badge-secondary'>" + report[i].OrderId + @"</a></td>
                                            <td>" + report[i].OrderOn.ToString("dd-MMM-yyyy") + @"</td>
                                            <td>" + report[i].OrderStatus + @"</td>
                                            <td>₹" + report[i].TotalPrice + @"</td>
                                         <td class='text-center'><a target='_blank' class='shadow-none badge outline-badge-primary' href='/receipt.aspx?o=" + report[i].OrderGuid + @"'><svg viewBox='0 0 24 24' width='20' height='24' stroke='currentColor' stroke-width='2' fill='none' stroke-linecap='round' stroke-linejoin='round' class='css-i6dzq1'><path d='M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4'></path><polyline points='7 10 12 15 17 10'></polyline><line x1='12' y1='15' x2='12' y2='3'></line></svg></a></td>
                                        </tr>";
                    //strUserOrders += @"<tr>
                    //                     <td><a target='_blank' href='/orderdetails?o=" + report[i].OrderGuid + @"' class='shadow-none badge outline-badge-secondary'>" + report[i].OrderId + @"</a></td>
                    //                     <td>" + report[i].OrderOn.ToString("dd-MMM-yyyy") + @"</td>
                    //                     <td>" + report[i].OrderStatus + @"</td>
                    //                     <td>₹" + report[i].TotalPrice + @"</td>
                    //                     <td><a target='_blank' class='shadow-none badge outline-badge-primary' href='/receipt.aspx?o=" + report[i].OrderGuid + @"'><svg viewBox='0 0 24 24' width='20' height='24' stroke='currentColor' stroke-width='2' fill='none' stroke-linecap='round' stroke-linejoin='round' class='css-i6dzq1'><path d='M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4'></path><polyline points='7 10 12 15 17 10'></polyline><line x1='12' y1='15' x2='12' y2='3'></line></svg></a></td>
                    //                     <td>" + lblCancel + @"" + lblReturn + @"</td>
                    //                    </tr>";
                }
            }
            else
            {
                strUserOrders += @"<tr style='border: 2px solid #d8d2d2;'><td style='text-align:Center;'>No Order history found</td> </tr>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindUserOrder", ex.Message);
        }
    }
}