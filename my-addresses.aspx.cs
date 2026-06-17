using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_addresses : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strAddress = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetUserAddress();
    }
    public void GetUserAddress()
    {
        try
        {
            strAddress = "";
            List<UserAddress> address = UserDetails.GetLoggedUserAddress(conGV, Request.Cookies["ca_i"].Value);
            if (address.Count > 0)
            {
                if (address[0].AddressLine1 != "")
                {
                    strAddress = @"<td>" + address[0].ShortName + @": " + address[0].AddressLine1 + @"
                                            <br />
                                            " + address[0].AddressLine2 + @"," + address[0].Landmark + @"
                                            <br />
                                            " + address[0].City + @"," + address[0].State + @"," + address[0].Country + @" - " + address[0].Zip + @"</td>
                                        <td class='text-center'>
                                            <a href='/editaddress' class='bs-tooltip' data-id='2' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'>
                                                    <path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                        </td>";
                }
                else
                {
                    strAddress = "<td class='text-center'> Update Address</td>" +
                                 "<td class='text-center'>" +
                                 "<a href='/editaddress' class='bs-tooltip' data-id='2' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>" +
                                 "                                                <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'>" +
                                 "                                                    <path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a> </td>";
                }

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserAddress", ex.Message);
        }
    }

    protected void logout_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Cookies["ca_i"].Expires = TimeStamps.UTCTime().AddDays(-5);
            Session.Abandon();
            Session.Clear();
            Response.Redirect("/login");
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "lnkLogout_Click", ex.Message);
        }

    }
}