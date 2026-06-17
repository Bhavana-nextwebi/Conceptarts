using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class Admin_ReviewD : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserDetails = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllReviews();
    }
    public void GetAllReviews()
    {
        try
        {
            strUserDetails = "";
            List<ProductReviews> cas = ProductReviews.GetAllProductReviews(conGV).OrderByDescending(s => s.AddedOn).ToList();
            int i = 0;
            foreach (ProductReviews ca in cas)
            {
                var gallery = "";
                if (ca.ReviewUrl != "")
                {
                    int a = 1;
                    foreach (string url in ca.ReviewUrl.Split('|'))
                    {
                        var txt = "Image" + a;
                        if (url.Split('.')[1].ToLower() == "mp4")
                        {
                            txt = "Video" + a;
                        }
                        gallery += @"<a target='_blank' href='/" + url + @"'>" + txt + @"</a><br/>";
                        a++;
                    }
                }
                else
                {
                    gallery = "No Gallery";
                }
                var ft1 = ca.ReviewFeatured == "Yes" ? "checked" : "";
                string chk = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
                               <input type='checkbox' data-id='" + ca.Id + @"' class='ReviewFeatured' id='chkRev_" + ca.Id + @"' " + ft1 + @">
                               <span class='slider round'></span>
                              </label>";
                var sts = ca.Status == "Approved" ? "<span id='sts_" + ca.Id + @"' class=' badge outline-badge-success shadow'>Approved</span>" : ca.Status == "Active" ? "<span id='sts_" + ca.Id + @"' class=' badge outline-badge-primary shadow'>Active</span>" : "<span id='sts_" + ca.Id + @"' class=' badge outline-badge-danger shadow'>Rejected</span>";
                var CategoryUrl = ca.CategoryName.ToLower().Replace(".", "-").Replace("/", "-").Replace("*", "-").Replace("?", "-").Replace("~", "-").Replace(" ", "-");
                strUserDetails += @"<tr>
                                       <td>" + (i + 1) + @"</td>  
                                       <td><a href='/" + CategoryUrl + "/" + ca.ProductUrl + @"' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='View Product' target='_blank'>" + ca.ProductName + @"</a></td>
                                           <td> " + ca.UserName + @" </td>
                                            <td> " + ca.Rating + @" </td>
                                            <td> " + ca.Message + @" </td>
                                            <td> " + gallery + @" </td>
                                            <td> " + sts + @" </td>
                                            <td>" + chk + @"</td> 
                                            <td> " + ca.AddedOn.ToString("dd MMM yyyy hh:mm tt") + @" </td>
                                               <td class='text-center nowrap'>
                                         <a href = 'javascript:void(0);' class='btn-approve bs-tooltip text-success' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Approve Review'><svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round"" class=""feather feather-check-circle""><path d=""M22 11.08V12a10 10 0 1 1-5.93-9.14""/><polyline points=""22 4 12 14.01 9 11.01""/></svg></a>
                                            <a href = 'javascript:void(0);' class='btn-reject bs-tooltip text-danger' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Reject Review'><svg xmlns = 'http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-x-circle'><circle cx = '12' cy='12' r='10'></circle><line x1 = '15' y1='9' x2='9' y2='15'></line><line x1 = '9' y1='9' x2='15' y2='15'></line></svg></a>
                                                    <a href = 'javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round"" class=""feather feather-trash-2""><polyline points=""3 6 5 6 21 6""/><path d=""M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2""/><line x1=""10"" y1=""11"" x2=""10"" y2=""17""/><line x1=""14"" y1=""11"" x2=""14"" y2=""17""/></svg></a>
                                                </td>
                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllUsers", ex.Message);
        }
    }
    [WebMethod(EnableSession = true)]
    public static string ReviewFeatured(string id, string ftr)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "Review-Details.aspx", "Edit", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductReviews cat = new ProductReviews();
                cat.Id = Convert.ToInt32(id);
                cat.ReviewFeatured = ftr == "Yes" ? "Yes" : "No";
                cat.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                int exec = ProductReviews.ChangeReviewFeatured(conGV, cat);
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
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ReviewFeatured", ex.Message);
        }
        return x;
    }
    [WebMethod(EnableSession = true)]
    public static string UpdateReview(string id, string sts)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "Review-Details.aspx", "Edit", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                var status = "";
                switch (sts)
                {
                    case "Reject": status = "Rejected"; break;
                    case "Approve": status = "Approved"; break;
                    case "Delete": status = "Deleted"; break;
                }
                ProductReviews pro = new ProductReviews();
                pro.Id = Convert.ToInt32(id);
                pro.Status = status;
                int exec = ProductReviews.UpdateProductReviews(conGV, pro);
                if (exec > 0)
                {
                    x = "S";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "P";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateReview", ex.Message);
        }
        return x;
    }
}