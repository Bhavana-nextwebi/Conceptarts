using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class blogs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strBlog = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        bindBlog();
    }

    private void bindBlog()
    {
        try
        {
            strBlog = "";
            var blog = Blogs.GetAllBlogs(conGV);

            for (int i = 0; i <= blog.Count; i++)
            {
                string url = "/blog/" + CommonModel.seourl(blog[i].Url.ToLower());

                strBlog += " <div class='col-lg-4 col-md-6'>" +
                    "                      <div class='single-blog'>" +
                    "                        <div class='blog-image'>" +
                    "                            <a href='" + url + @"'>" +
                    "                                <img src='" + blog[i].ImageUrl + @"' alt='Blog'>" +
                    "                            </a>" +
                    "                        </div>" +
                    "                        <div class='blog-content'>" +
                    "                            <div class='blog-meta'>" +
                    "                                <a href='javascript:void(0)'>" + blog[i].PostedBy + @"</a>" +
                    "                                <span>" + Convert.ToDateTime(blog[i].PostedOn).ToString("dd MMM, yyyy") + @"</span>" +
                    "                            </div>" +
                    "                            <h4 class='title'><a href='" + url + @"'>" + blog[i].Title + @".</a></h4>" +
                    "                        </div>" +
                    "                    </div>" +
                    "                    </div>";
            }
        }
        catch (Exception ex)
        {

        }
    }
}