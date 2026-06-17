using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;

public partial class Admin_view_Blogs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strBlogs = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllBlogs();
    }

    public void GetAllBlogs()
    {
        try
        {
            strBlogs = "";
            List<Blogs> blog = Blogs.GetAllBlogs(conGV).OrderByDescending(s => s.UpdatedOn).ToList();
            int i = 0;
            foreach (Blogs pro in blog)
            {
                string pdby = pro.PostedBy == "" ? pro.AddedBy : pro.PostedBy;
                strBlogs += @"<tr>
                                <td>" + (i + 1) + @"</td>                                           
                                <td><a target='_blank' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Preview Journal' href='/blog/" + pro.Url + @"'>" + pro.Title + @"</a></td>
                                <td>" + pdby + @"</td> 
                                <td>" + pro.PostedOn.ToString("dd/MM/yyyy hh:mm tt") + @"</td> 
                                <td><a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Updated By : " + pro.UpdatedBy + @"' >" + pro.UpdatedOn.ToString("dd/MMM/yyyy hh:mm tt") + @"</a></td>
                                <td class='text-center'> 
                                                    <a href='write-blog.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>
                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogs", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-blogs.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                Blogs pro = new Blogs();
                pro.Id = Convert.ToInt32(id);
                pro.Status ="Deleted";
                pro.UpdatedOn = CommonModel.UTCTime();
                pro.UpdatedIp = CommonModel.IPAddress();
                pro.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                int exec = Blogs.DeleteBlog(conGV, pro);
                if (exec > 0)
                {
                    x = "Success";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

}