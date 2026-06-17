using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class Enquiry
{
    #region Enquiry region
    public int Id { set; get; }

    public string Message { get; set; }
    public string EmailId { get; set; }
    public string ContactNo { get; set; }
    public string UserName { get; set; }
    public string Products { get; set; }
    public int TotalPrice { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string Status { set; get; }
    public static List<Enquiry> GetAllEnquiry(SqlConnection conGV)
    {
        List<Enquiry> Blogs = new List<Enquiry>();
        try
        {
            string query = "select*from Enquiry order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Blogs = (from DataRow dr in dt.Rows
                         select new Enquiry()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             TotalPrice = Convert.ToInt32(Convert.ToString(dr["TotalPrice"])),
                             UserName = Convert.ToString(dr["UserName"]),
                             EmailId = Convert.ToString(dr["Email"]),
                             ContactNo = Convert.ToString(dr["Phone"]),
                             Message = Convert.ToString(dr["Message"]),
                             Products = Convert.ToString(dr["Products"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIp = Convert.ToString(dr["AddedIP"]),
                         }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllEnquiry", ex.Message);
        }
        return Blogs;
    }

    public static int InserEnquiry(SqlConnection conGV, Enquiry Blog)
    {
        int result = 0;
        try
        {
            string query = "Insert Into Enquiry (TotalPrice,Products,UserName,Email,Phone,Message,AddedOn,AddedIp) values(@TotalPrice,@Products,@UserName,@Email,@Phone,@Message,@AddedOn,@AddedIp)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = Blog.UserName;
                cmd.Parameters.AddWithValue("@Products", SqlDbType.NVarChar).Value = Blog.Products;
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = Blog.EmailId;
                cmd.Parameters.AddWithValue("@Phone", SqlDbType.NVarChar).Value = Blog.ContactNo;
                cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = Blog.Message;
                cmd.Parameters.AddWithValue("@TotalPrice", SqlDbType.Int).Value = Blog.TotalPrice;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.DateTime).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InserEnquiry", ex.Message);
        }
        return result;
    }

    #endregion
}
