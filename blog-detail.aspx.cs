using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class blog_detail : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strBlogs = "", strTop5Blogs = "", strBlogDesc = "", strBlogName = "", strBlogUrl = "", strPostedBy = "", strPostedOn = "", strBlogImage = "", strSocialShareLinks = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strBlogUrl = Convert.ToString(RouteData.Values["BName"]);
        GetAllBlogs();
        GetTop5Blogs();
    }
    public void GetAllBlogs()
    {
        try
        {
            List<Blogs> blog = Blogs.GetBlogByName(conGV, strBlogUrl);
            if (blog.Count > 0)
            {
                strBlogDesc = blog[0].FullDesc;
                strBlogName = blog[0].Title;
                strBlogUrl = blog[0].Url;
                strPostedBy = blog[0].PostedBy;
                strPostedOn = Convert.ToDateTime(blog[0].PostedOn).ToString("dd MMM, yyyy");
                strBlogImage = "/" + blog[0].DetailImage;

                Page.Title = blog[0].PageTitle;
                Page.MetaDescription = blog[0].MetaDesc;
                Page.MetaKeywords = blog[0].MetaKey;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogs", ex.Message);
        }
    }
    public void GetTop5Blogs()
    {
        try
        {
            strTop5Blogs = "";
            List<Blogs> blog = Blogs.GetTop5LatestBlog(conGV).Take(5).OrderBy(s => s.Id).ToList();
            int i = 0;
            foreach (Blogs pro in blog)
            {
                string url = "/blog/" + CommonModel.seourl(pro.Url.ToLower());

                strTop5Blogs += @"<div class='col-lg-4 col-md-6'>
                            <div class='single-blog'>
                                <div class='blog-image'>
                                    <a href='" + url + @"'>
                                        <img src='/" + pro.ImageUrl + @"' alt='Blog'>
                                    </a>
                                </div>
                                <div class='blog-content'>
                                    <div class='blog-meta'>
                                        <a href='javascript:void(0)'>" + pro.PostedBy + @"</a>
                                        <span>" + Convert.ToDateTime(pro.PostedOn).ToString("dd MMM, yyyy") + @"</span>
                                    </div>
                                    <h4 class='title'><a href='" + url + @"'>" + pro.Title + @".</a></h4>
                                </div>
                            </div>
                        </div>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop5Blogs", ex.Message);
        }
    }

}