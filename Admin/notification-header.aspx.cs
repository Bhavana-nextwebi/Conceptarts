using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_notification_header : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strDetails = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            checkNotification();
        }
    }

    private void checkNotification()
    {
        try
        {
            var notify = NotificationHeader.GetNotificationHeader(conGV);
            if (notify.Count > 0)
            {
                btnSave.Text = "Update";
                txtNotification.Text = notify[0].NotificationText;
                //txtURL.Text = notify[0].BrandUrl;
                txtEmail.Text = notify[0].Email;
                txtContactNo.Text = notify[0].mobileNo;
                lblThumb.Text = Convert.ToString(notify[0].Id);

                strDetails += @"<tr>
                                                <td>" + (notify[0].Id) + @"</td>  
                                                <td>" + notify[0].NotificationText + @"</td>
                                                <td>" + notify[0].Email + @"</td>
                                                <td>" + notify[0].mobileNo + @"</td>
                                                <td>" + notify[0].AddedOn + @"</td> 
                                                <td class='text-center'>
                                                     <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + notify[0].Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBrand", ex.Message);
        }

    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;

        try
        {
            if (Page.IsValid)
            {
                string pageName = Path.GetFileName(Request.Path);
                if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["ca_aid"].Value))
                {
                    NotificationHeader notify = new NotificationHeader();

                    notify.NotificationText = txtNotification.Text.Trim();
                    notify.Email = txtEmail.Text.Trim();
                    notify.mobileNo = txtContactNo.Text.Trim();
                    notify.RedirectLink = "";
                    notify.AddedOn = TimeStamps.UTCTime();
                    notify.AddedIp = CommonModel.IPAddress();
                    notify.Status = "Active";

                    if (btnSave.Text == "Update")
                    {
                        notify.Id = Convert.ToInt32(lblThumb.Text);
                        int result = NotificationHeader.updateNotifcation(conGV, notify);
                        if (result > 0)
                        {
                            checkNotification();
                            lblStatus.Text = "Notification Updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        int result = NotificationHeader.insertNotification(conGV, notify);
                        if (result > 0)
                        {
                            checkNotification();
                            lblStatus.Text = "Notification Added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
                else
                {
                    lblStatus.Text = "Access denied. Contact to your administrator";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }

    }

    [WebMethod]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "notification-header.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                NotificationHeader cat = new NotificationHeader();
                cat.Id = Convert.ToInt32(id);
                int exec = NotificationHeader.DeleteNotification(conGV, cat);
                if (exec > 0)
                {
                    x = "Success";

                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

}