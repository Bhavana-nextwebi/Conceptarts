using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_User : System.Web.UI.MasterPage
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());

    public string strUserName = "", strUserName2 = "", strMenuLink ="", strDashLink="";
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckPassKeyChanged();
        //check if admin login is valid
        if (Request.Cookies["ca_aid"] == null)
        {
            //check if admin activated locking
            if (Request.Cookies["ca_lid"] != null)
            {
                Response.Redirect("lock-screen.aspx");
            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }
        else
        {
            BindMenuLink();
            strUserName = CreateUser.GetLoggedUserName(conGV, Request.Cookies["ca_aid"].Value).ToUpper();

        }
    }

    public void CheckPassKeyChanged()
    {
        try
        {
            if (Request.Cookies["ca_pkv"] != null)
            {
                string stored_pass_key = Request.Cookies["ca_pkv"].Value;
                string current_pass_key = CreateUser.CheckPassKey(conGV, Request.Cookies["ca_aid"].Value);
                if (current_pass_key != stored_pass_key)
                {
                    Session.Abandon();
                    Session.Clear();
                    if (Request.Cookies["ca_aid"] != null)
                    {
                        Response.Cookies["ca_aid"].Expires = CommonModel.UTCTime().AddDays(-10);
                    }
                    if (Request.Cookies["ca_lid"] != null)
                    {
                        Response.Cookies["ca_lid"].Expires = CommonModel.UTCTime().AddDays(-10);
                    }
                    if (Request.Cookies["ca_pkv"] != null)
                    {
                        Response.Cookies["ca_pkv"].Expires = CommonModel.UTCTime().AddDays(-10);
                    }
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                Session.Abandon();
                Session.Clear();
                if (Request.Cookies["ca_aid"] != null)
                {
                    Response.Cookies["ca_aid"].Expires = CommonModel.UTCTime().AddDays(-10);
                }
                if (Request.Cookies["ca_lid"] != null)
                {
                    Response.Cookies["ca_lid"].Expires = CommonModel.UTCTime().AddDays(-10);
                }
                if (Request.Cookies["ca_pkv"] != null)
                {
                    Response.Cookies["ca_pkv"].Expires = CommonModel.UTCTime().AddDays(-10);
                }
                Response.Redirect("Default.aspx");
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void btnLogout_Click(object sender, EventArgs e)
    {
        try
        {
            Session.Abandon();
            Session.Clear();
            if (Request.Cookies["ca_aid"] != null)
            {
                Response.Cookies["ca_aid"].Expires = CommonModel.UTCTime().AddDays(-10);
            }
            if (Request.Cookies["ca_lid"] != null)
            {
                Response.Cookies["ca_lid"].Expires = CommonModel.UTCTime().AddDays(-10);
            }
            if (Request.Cookies["ca_pkv"] != null)
            {
                Response.Cookies["ca_pkv"].Expires = CommonModel.UTCTime().AddDays(-10);
            }
            Response.Redirect("Default.aspx");
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }

    protected void btnLock_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Cookies["ca_aid"] != null)
            {
                string uid = Request.Cookies["ca_aid"].Value;
                Response.Cookies["ca_aid"].Expires = CommonModel.UTCTime().AddDays(-10);
                HttpCookie cookie = new HttpCookie("ca_lid");
                cookie.Value = uid;
                cookie.Expires = CommonModel.UTCTime().AddDays(15);
                Response.Cookies.Add(cookie);
                Response.Redirect("lock-screen.aspx");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }

    public void BindMenuLink()
    {
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            if (CreateUser.CheckIfAdmin(conGV, Request.Cookies["ca_aid"].Value) == true)
            {
                strDashLink = "dashboard.aspx";
                List<UserAccess> ua = CreateUser.LinkIfAdmin(conGV).OrderBy(x => x.GroupOrder).ToList();
                foreach (var access in ua.Select(x => x.PageGroupId).Distinct())
                {
                    var group = ua.Where(x => x.PageGroupId == access).ToList();
                    if (group.Count == 1 && group[0].ShowInMenu == "1")
                    {
                        string act = pageName == group[0].PageLink ? "active" : "";
                        string expand = pageName == group[0].PageLink ? "true" : "false";
                        strMenuLink += @"<li class='menu " + act + @"'>
                                <a href='" + group[0].PageLink + @"' aria-expanded='" + expand + @"' class='dropdown-toggle'>
                                    <div class=''>" + group[0].GroupIcon + @"<span>" + group[0].GroupName + @"</span></div>
                                </a>
                            </li>";
                    }
                    else if (group.Count > 1)
                    {
                        string subMenu = "";
                        int active = 0;

                        foreach (var ug in group)
                        {
                            string act = pageName == ug.PageLink ? "class='active'" : "";
                            if (pageName == ug.PageLink)
                            {
                                active++;
                            }
                            if (ug.ShowInMenu == "1")
                                subMenu += @"<li " + act + "><a href='" + ug.PageLink + @"'>" + ug.PageName + @" </a></li>";
                        }
                        string actClass = "", expand = "false";
                        if (active > 0)
                        {
                            actClass = "active";
                            expand = "true";
                        }
                        strMenuLink += @"<li class='menu " + actClass + @" '>
                                <a href='#group" + access + @"' data-toggle='collapse' aria-expanded='" + expand + @"' class='dropdown-toggle'>
                                    <div class=''>" + group[0].GroupIcon + @"
                                        <span>" + group[0].GroupName + @"</span>
                                    </div>
                                    <div>
                                        <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-chevron-right'>
                                            <polyline points='9 18 15 12 9 6'></polyline></svg>
                                    </div>
                                </a>
                                <ul class='collapse submenu list-unstyled' id='group" + access + @"' data-parent='#accordionExample'>" + subMenu + "</ul></li>";
                    }
                }
            }
            else
            {
                List<UserAccess> ua = CreateUser.GetAllUserAccess(conGV, Request.Cookies["ca_aid"].Value).OrderBy(x => x.GroupOrder).ToList();
                var ud = ua.Where(x => x.PageName.ToLower() == "dashboard" && x.ViewAccess == "1").FirstOrDefault();
                if (ud != null)
                {
                    strDashLink = ud.PageLink;
                }
                else
                {
                    strDashLink = "#";
                }

                foreach (var access in ua.Select(x => x.PageGroupId).Distinct())
                {
                    var group = ua.Where(x => x.PageGroupId == access && x.ViewAccess == "1").ToList();
                    if (group.Count > 0 && group.Count < 2 && group[0].ShowInMenu == "1" && group[0].ViewAccess == "1")
                    {
                        string act = pageName == group[0].PageLink ? "active" : "";
                        string expand = pageName == group[0].PageLink ? "true" : "false";
                        strMenuLink += @"<li class='menu " + act + @"'>
                                <a href='" + group[0].PageLink + @"' aria-expanded='" + expand + @"' class='dropdown-toggle'>
                                    <div class=''>" + group[0].GroupIcon + @"<span>" + group[0].GroupName + @"</span></div>
                                </a>
                            </li>";
                    }
                    else if (group.Count > 1)
                    {
                        int active = 0;
                        string subMenu = "";
                        int menuShow = 0;
                        foreach (var ug in group)
                        {
                            string act = pageName == ug.PageLink ? "class='active'" : "";
                            if (pageName == ug.PageLink)
                            {
                                active++;
                            }
                            if (ug.ShowInMenu == "1" && ug.ViewAccess == "1")
                            {
                                subMenu += @"<li " + act + "><a href='" + ug.PageLink + @"'>" + ug.PageName + @" </a></li>";
                                menuShow = 1;
                            }
                        }
                        if (menuShow == 1)
                        {
                            string actClass = "", expand = "false";
                            if (active > 0)
                            {
                                actClass = "active";
                                expand = "true";
                            }

                            strMenuLink += @"<li class='menu " + actClass + @"'>
                                <a href='#group" + access + @"' data-toggle='collapse' aria-expanded='" + expand + @"' class='dropdown-toggle'>
                                    <div class=''>" + group[0].GroupIcon + @"
                                        <span>" + group[0].GroupName + @"</span>
                                    </div>
                                    <div>
                                        <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-chevron-right'>
                                            <polyline points='9 18 15 12 9 6'></polyline></svg>
                                    </div>
                                </a>
                                <ul class='collapse submenu list-unstyled' id='group" + access + @"' data-parent='#accordionExample'>" + subMenu + "</ul></li>";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindMenuLink", ex.Message);
        }
    }

}
