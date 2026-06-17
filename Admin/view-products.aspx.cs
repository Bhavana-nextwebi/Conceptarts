using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;

public partial class view_products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductsList = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllProducts();
    }

    public void GetAllProducts()
    {
        try
        {
            strProductsList = "";
            List<ProductDetails> productDetails = ProductDetails.GetAllProducts(conGV).OrderByDescending(s => s.UpdatedOn).ToList();
            int i = 0;
            foreach (ProductDetails pro in productDetails)
            {
                string ft1 = pro.Status == "Active" ? "checked" : "";
                string sts = pro.Status == "Active" ? "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-success shadow'>Published</span>" : "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-warning shadow'>Draft</span>";
                string chk = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
                               <input type='checkbox' data-id='" + pro.Id + @"' class='publishProduct' id='chk_" + pro.Id + @"' " + ft1 + @">
                               <span class='slider round'></span>
                              </label>";
                strProductsList += @"<tr>
                                        <td>" + (i + 1) + @"</td>
                                        <td><a target='_blank' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Preview Product' href='/product/" + pro.ProductUrl + @"'>" + pro.ProductName + @"</a></td>
                                        <td>" + pro.Category + @"</td>
                                          <td>" + sts + @"</td>
                                        <td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Updated By : " + pro.UpdatedBy + @"' >" + pro.UpdatedOn.ToString("dd/MMM/yyyy") + @"</td>
                                        <td>" + chk + @"</td>
                                        <td class='text-center'> 
                                                    <a href='add-products.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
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
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductDetails pro = new ProductDetails();
                pro.Id = Convert.ToInt32(id);
                pro.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                pro.Status = "Deleted";
                int exec = ProductDetails.DeleteProductDetails(conGV, pro);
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


    [WebMethod(EnableSession = true)]
    public static string PublishProduct(string id, string ftr)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Edit", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductDetails cat = new ProductDetails();
                cat.Id = Convert.ToInt32(id);
                cat.Status = ftr == "Yes" ? "Active" : "Draft";
                cat.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                int exec = ProductDetails.DeleteProductDetails(conGV, cat);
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
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "PublishProduct", ex.Message);
        }
        return x;
    }
}