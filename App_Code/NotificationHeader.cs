using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Notificationheader
/// </summary>
public class NotificationHeader
{
    public int Id { set; get; }
    public string NotificationText { set; get; }
    public string Email { set; get; }
    public string mobileNo { set; get; }
    public string RedirectLink { set; get; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public string Status { set; get; }
    public NotificationHeader()
    {
    }

    public static List<NotificationHeader> GetNotificationHeader(SqlConnection conGV)
    {
        List<NotificationHeader> notification = new List<NotificationHeader>();
        try
        {
            string query = "Select * from NotificationHeader Where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                //cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = ids;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    NotificationHeader notify = new NotificationHeader();

                    /* tableName: Id NotificationText _Email MobileNo _rlink AddedOn AddedIP Status */

                    notify.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    notify.NotificationText = Convert.ToString(dt.Rows[0]["NotificationText"]);
                    notify.Email = Convert.ToString(dt.Rows[0]["_Email"]);
                    notify.mobileNo = Convert.ToString(dt.Rows[0]["MobileNo"]);
                    notify.RedirectLink = Convert.ToString(dt.Rows[0]["_rlink"]);
                    notify.AddedIp = Convert.ToString(dt.Rows[0]["AddedIP"]);
                    notify.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    notify.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    notification.Add(notify);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetNotificationHeader", ex.Message);
        }
        return notification;
    }

    public static int insertNotification(SqlConnection conGV, NotificationHeader notification)
    {
        int result = 0;

        try
        {
            /* tableName: Id NotificationText _Email MobileNo _rlink AddedOn AddedIP Status */

            string query = "insert into NotificationHeader(NotificationText, _Email, MobileNo, _rlink, AddedOn, AddedIP, Status) values (@notificationheader, @email, @mobileno, @rlink ,@addedon, @addedip, @status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@notificationheader", SqlDbType.NVarChar).Value = notification.NotificationText;
                cmd.Parameters.AddWithValue("@email", SqlDbType.NVarChar).Value = notification.Email;
                cmd.Parameters.AddWithValue("@mobileno", SqlDbType.NVarChar).Value = notification.mobileNo;
                cmd.Parameters.AddWithValue("@rlink", SqlDbType.NVarChar).Value = notification.RedirectLink;
                cmd.Parameters.AddWithValue("@addedon", SqlDbType.NVarChar).Value = notification.AddedOn;
                cmd.Parameters.AddWithValue("@addedip", SqlDbType.NVarChar).Value = notification.AddedIp;
                cmd.Parameters.AddWithValue("@status", SqlDbType.NVarChar).Value = notification.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "insertNotification", ex.Message);
        }
        return result;
    }

    public static int updateNotifcation(SqlConnection conGV, NotificationHeader notification)
    {
        int result = 0;
        try
        {
            /* tableName: Id NotificationText _Email MobileNo _rlink AddedOn AddedIP Status */

            string quer1y = "update NotificationHeader set NotificationText=@notification, _Email=@email, MobileNo=@mobile, _rlink=@rlink, AddedOn=@addedon, AddedIP=@addedip, Status=@status where Id=@id";
            using (SqlCommand cmd = new SqlCommand(quer1y, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = notification.Id;
                cmd.Parameters.AddWithValue("@notification", SqlDbType.NVarChar).Value = notification.NotificationText;
                cmd.Parameters.AddWithValue("@email", SqlDbType.NVarChar).Value = notification.Email;
                cmd.Parameters.AddWithValue("@mobile", SqlDbType.NVarChar).Value = notification.mobileNo;
                cmd.Parameters.AddWithValue("@rlink", SqlDbType.NVarChar).Value = notification.RedirectLink;
                cmd.Parameters.AddWithValue("@addedon", SqlDbType.NVarChar).Value = notification.AddedOn;
                cmd.Parameters.AddWithValue("@addedip", SqlDbType.NVarChar).Value = notification.AddedIp;
                cmd.Parameters.AddWithValue("@status", SqlDbType.NVarChar).Value = notification.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "updateNotifcation", ex.Message);
        }
        return result;
    }

    public static int DeleteNotification(SqlConnection conGV, NotificationHeader notify)
    {
        int result = 0;
        try
        {
            string query = "DELETE FROM NotificationHeader WHERE id=@id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = notify.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Deletenotify", ex.Message);
        }
        return result;
    }

}