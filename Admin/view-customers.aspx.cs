using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_customers : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUsers = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            BindCustomers();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Page_Load", ex.Message);
        }
    }

    public void BindCustomers()
    {
        try
        {
            strUsers = "";

            var query = @"select * from Customers where Status!= 'Deleted' Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                int i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    var sts = Convert.ToString(dr["Status"]);
                    string cls = "<span class='badge badge-success'>" + sts + "</span>";
                    if (sts == "Unverified")
                    {
                        cls = "<span class='badge badge-danger'>" + sts + "</span>";
                    }
                    var lgon = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(dr["LastLoggedIn"]).ToString("MMM dd, yyyy hh:mm tt") : "";
                    strUsers += @"<tr>
                                     <td>" + (i + 1) + @"</td>
                                     <td>" + Convert.ToString(dr["FirstName"]) + @" " + Convert.ToString(dr["LastName"]) + @"</td>
                                     <td>" + Convert.ToString(dr["ContactNo"]) + @"</td> 
                                     <td>" + Convert.ToString(dr["EmailId"]) + @"</td>
                                     <td>" + cls + @"</td>
                                     <td>" + Convert.ToDateTime(dr["AddedOn"]).ToString("MMM dd, yyyy hh:mm tt") + @"</td> 
                                     <td>" + Convert.ToString(dr["AddedIp"]) + @"</td>
                                     <td>" + lgon + @"</td>
                                     <td>" + Convert.ToString(dr["LastLoggedIp"]) + @"</td>  
                                   </tr>";
                    i++;

                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCustomers", ex.Message);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

    }
}