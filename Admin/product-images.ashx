<%@ WebHandler Language="C#" Class="product_images" %>

using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public class product_images : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        if (context.Request.Files.Count > 0)
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());

            string strPid = context.Request["pid"];
            string strType = context.Request["tp"];
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Add", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                HttpFileCollection files = context.Request.Files;
                int x = 0;
                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFile file = files[i];
                    string fileExtension = Path.GetExtension(file.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString();
                    string iconPath = context.Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "_gallery" + fileExtension;
                    if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".webp" || fileExtension == ".gif"))
                    {
                        if (fileExtension == ".webp")
                        {
                            file.SaveAs(iconPath);
                        }
                        else
                        {
                            System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(file.InputStream);
                            System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                            if (bmpPostedImageBig.Height == 560 && bmpPostedImageBig.Width == 560)
                            {
                                if (fileExtension == ".png")
                                {
                                    CommonModel.Savepng(iconPath, objImagesmallBig, 80);

                                }
                                else if (fileExtension == ".gif")
                                {
                                    file.SaveAs(iconPath);
                                }

                                else
                                {
                                    CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);

                                }
                            }
                            else
                            {
                                continue;
                            }

                        }

                        string bImage = "UploadImages/" + ImageGuid1 + "_gallery" + fileExtension;
                        ProductGallery pi = new ProductGallery();
                        pi.AddedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                        pi.ProductId = Convert.ToString(strPid);
                        pi.GType = strType;
                        pi.GalleryOrder = "1000";
                        pi.Images = bImage;
                        pi.Status = "Active";
                        x += ProductGallery.InsertProductGallery(conGV, pi);


                    }
                }
                if (x > 0)
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Success|" + x);
                }
                else
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Error|");
                }
            }
            else
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("Permission|");
            }
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}