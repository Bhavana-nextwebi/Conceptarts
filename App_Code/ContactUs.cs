using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class ContactUs
{
    #region Contactus region
    public int Id { set; get; }

    public string Message { get; set; }
    public string EmailId { get; set; }
    public string city { get; set; }
    public string ContactNo { get; set; }
    public string UserName { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string Status { set; get; }
    public static List<ContactUs> GetAllContactUs(SqlConnection conGV)
    {
        List<ContactUs> Blogs = new List<ContactUs>();
        try
        {
            string query = "select*from ContactUs order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Blogs = (from DataRow dr in dt.Rows
                         select new ContactUs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             UserName = Convert.ToString(dr["UserName"]),
                             EmailId = Convert.ToString(dr["Email"]),
                             ContactNo = Convert.ToString(dr["Phone"]),
                             Message = Convert.ToString(dr["Message"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIp = Convert.ToString(dr["AddedIP"]),
                         }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContactUs", ex.Message);
        }
        return Blogs;
    }

    public static int InserContactUs(SqlConnection conGV, ContactUs Blog)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ContactUs (UserName,Email,Phone,city,Message,AddedOn,AddedIp) values(@UserName,@Email,@Phone,@city, @Message,@AddedOn,@AddedIp)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = Blog.UserName;
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = Blog.EmailId;
                cmd.Parameters.AddWithValue("@Phone", SqlDbType.NVarChar).Value = Blog.ContactNo;
                cmd.Parameters.AddWithValue("@city", SqlDbType.NVarChar).Value = Blog.city;
                cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = Blog.Message;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.DateTime).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InserContactUs", ex.Message);
        }
        return result;
    }

    #endregion
}
