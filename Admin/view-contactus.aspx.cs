using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

public partial class Admin_view_contactus : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strRequests = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllContactRequests();
    }
    public void GetAllContactRequests()
    {
        try
        {
            List<ContactUs> lcs = ContactUs.GetAllContactUs(con);
            int i = 0;
            foreach (ContactUs pro in lcs)
            {
                strRequests += @"<tr>
                                <td>" + (i + 1) + @"</td>                                           
                                <td>" + pro.UserName + @"</td>
                                <td>" + pro.EmailId + @"</td> 
                                <td>" + pro.ContactNo + @"</td> 
                                <td>" + pro.Message + @"</td> 
                                <td>" + pro.AddedOn.ToString("dd/MM/yyyy hh:mm tt") + @"</td> 
                                </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(Request.Url.PathAndQuery, "GetAllContactRequests", ex.Message);
        }
    }
}