using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategories, strUserName, strNotificationText, strfooterCategories, strDeskLogin = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetNotificationText();
        if (!IsPostBack)
        {
            bindCategories();
            bindFooterCategories();

        }
        if (Request.Cookies["ca_i"] == null)
        {
            CreateVisitedUser();
            strDeskLogin = "/login";

            //strDeskLogin = "/login";

            //liAccount.Visible = liLogName.Visible = false;
            //liRegister.Visible = liLogin.Visible = true;
        }
        else
        {
            strDeskLogin = "/account";

            //liAccount.Visible = liLogName.Visible = true;
            //liRegister.Visible = liLogin.Visible = false;
            GetUserDestails();
        }
    }
    private void bindCategories()
    {
        try
        {
            strCategories = "";
            var cat = Category.GetAllCategory(con);
            for (int i = 0; i < cat.Count; i++)
            {
                string url = "/Shop/" + CommonModel.seourl(cat[i].CategoryUrl.ToLower());
                strCategories += "<li><a href='" + url + "'>" + cat[i].CategoryName + "</a></li>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindCategories", ex.Message);

        }

    }
    private void bindFooterCategories()
    {
        try
        {
            strfooterCategories = "";
            var cat = Category.GetAllCategory(con).Take(5).ToList();
            for (int i = 0; i < cat.Count; i++)
            {
                string url = "/Shop/" + CommonModel.seourl(cat[i].CategoryUrl.ToLower());
                strfooterCategories += "<li><a href='" + url + @"'><i class='fa fa-angle-double-right'></i>" + cat[i].CategoryName + @"</a></li>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindCategories", ex.Message);

        }

    }
    public void GetUserDestails()
    {
        try
        {
            List<UserDetails> ud = UserDetails.GetLoggedUser(con, Request.Cookies["ca_i"].Value);
            if (ud.Count > 0)
            {
                strUserName = ud[0].FirstName;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDestails", ex.Message);
        }
    }
    public void GetNotificationText()
    {
        try
        {
            NotificationHeader scl = NotificationHeader.GetNotificationHeader(con).SingleOrDefault();
            if (scl != null)
            {
                if (scl.NotificationText != "")
                {
                    strNotificationText = @"<div class='row justify-content-between'>
                                                    <div class='col'>
                                                    <div class='header-top-info'>
                                                      <p class='mb-0'><i class='icofont-envelope'></i><a href='mailto:" + scl.Email + @"'>" + scl.Email + @"</a></p>
                                                      <p class='mb-0'><i class='icofont-phone'></i><a href='tel:+91 " + scl.mobileNo + @"'>+91 " + scl.mobileNo + @"</a></p>

                                                    </div>
                                                  </div>
                                                  <div class='col-6'>
                                                    <a href='/shop/all' style='color: #0b0b0b; '><p class='mb-0'>" + scl.NotificationText + @"<strong style='text-decoration: underline;'>Shop Now</strong></p></a>
                                                  </div>
                                                </div>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(Request.Url.PathAndQuery, "GetScrollText", ex.Message);
        }
    }
    public void CreateVisitedUser()
    {
        if (HttpContext.Current.Request.Cookies["ca_v"] == null)
        {
            HttpCookie cookie = new HttpCookie("ca_v");
            cookie.Value = Guid.NewGuid().ToString();
            cookie.Expires = CommonModel.UTCTime().AddDays(30);
            Response.Cookies.Add(cookie);
        }
    }
}
