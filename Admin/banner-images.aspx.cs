using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class banner_images : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strImages = "", strThumbImage = "", strThumbImage1 = "", strThmb = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        lblStatus.Visible = false;
        btnUpload.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnUpload, null) + ";");
        if (!IsPostBack)
        {
            GetAllBannerImages();
            if (Request.QueryString["id"] != null)
            {
                GetBanner();
            }
        }
    }
    public void GetBanner()
    {
        try
        {
            BannerImages banner = BannerImages.GetBannerImage(conGV).Where(s => s.Id == Convert.ToInt32(Request.QueryString["id"])).SingleOrDefault();
            if (banner != null)
            {
                btnUpload.Text = "Update";
                addBanner.Visible = true;
                txtTitle.Text = banner.BannerTitle;
                txtlink.Text = banner.Link;
                if (banner.DesktopImage != "")
                {
                    strThumbImage = "<img src='/" + banner.DesktopImage + "' style='max-height:60px;' />";
                    lblThumb.Text = banner.DesktopImage;
                }
                if (banner.MobileImage != "")
                {
                    strThumbImage1 = "<img src='/" + banner.MobileImage + "' style='max-height:60px;' />";
                    lblThumb1.Text = banner.MobileImage;
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBanner", ex.Message);
        }
    }
    public void GetAllBannerImages()
    {
        try
        {
            strImages = "";
            List<BannerImages> imagess = BannerImages.GetBannerImage(conGV).OrderByDescending(s => s.UpdatedOn).ToList();
            int i = 0;
            foreach (BannerImages img in imagess)
            {
                strImages += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + img.BannerTitle + @"</td>
                                                <td><img src='/" + img.DesktopImage + @"' style='max-height:50px;' /></td>
                                                <td><img src='/" + img.MobileImage + @"' style='max-height:50px;' /></td>
                                                <td><a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Updated By : " + img.UpdatedBy + @"' >" + img.UpdatedOn.ToString("dd/MMM/yyyy hh:mm tt") + @"</a></td>
                                                <td class='text-center'> 
                                                         <a href='banner-images.aspx?id=" + img.Id + @"' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                     <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + img.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>
                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllImages", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "banner-images.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                BannerImages bis = new BannerImages();
                bis.Id = Convert.ToInt32(id);
                bis.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                bis.UpdatedIp = CommonModel.IPAddress();
                bis.UpdatedOn = CommonModel.UTCTime();
                bis.Status = "Deleted";
                int exec = BannerImages.DeleteBannerImage(conGV, bis);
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
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                string resmsg = CheckImageFormat();
                if (resmsg == "Format")
                {
                    lblStatus.Text = "Invalid image format.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else if (resmsg == "Size")
                {
                    lblStatus.Text = "Desktop banner image size should be 1600*500 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }

                string resmsg1 = CheckImageFormat1();
                if (resmsg1 == "Format")
                {
                    lblStatus.Text = "Invalid image format.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else if (resmsg1 == "Size")
                {
                    lblStatus.Text = "Mobile banner image size should be 400*500 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }
                string pageName = Path.GetFileName(Request.Path);
                BannerImages banner = new BannerImages();
                banner.BannerTitle = txtTitle.Text.Trim();
                banner.Link = txtlink.Text.Trim();
                banner.DesktopImage = UploadImage();
                banner.MobileImage = UploadImage1();
                if (btnUpload.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["ca_aid"].Value))
                    {
                        banner.Id = Convert.ToInt32(Request.QueryString["id"]);
                        banner.UpdatedBy = Request.Cookies["ca_aid"].Value;

                        int result = BannerImages.UpdateBannerImage(conGV, banner);
                        if (result > 0)
                        {
                            lblStatus.Text = "Banner details updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            GetBanner();
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["ca_aid"].Value))
                    {
                        if (!FileUpload1.HasFile)
                        {
                            lblStatus.Text = "Please select a desktop image to upload!";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }
                        if (!FileUpload2.HasFile)
                        {
                            lblStatus.Text = "Please select a Mobile image to upload!";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }

                        banner.AddedBy = Request.Cookies["ca_aid"].Value;
                        int result = BannerImages.InsertBannerImage(conGV, banner);
                        if (result > 0)
                        {
                            txtTitle.Text = txtlink.Text = "";
                            banner.Id = result;
                            BannerImages.AddBannerImage(conGV, banner);
                            lblStatus.Text = "Banner details added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            txtTitle.Text = txtlink.Text = "";
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
            }
            GetAllBannerImages();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    public string CheckImageFormat()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload1.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower());

            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                if (fileExtension == ".webp")
                {
                    return thumbImage;
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload1.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    if (bmpPostedImageBig.Height != 500 && bmpPostedImageBig.Width != 1600)
                    {
                        return "Size";
                    }
                }

            }
            else
            {
                return "Format";
            }
        }
        #endregion
        return thumbImage;
    }

    public string UploadImage()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload1.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-deskBanImg".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            try
            {
                if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb.Text))))
                {
                    File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb.Text)));
                }
            }
            catch (Exception eeex)
            {
                CommonModel.CaptureException(Request.Url.PathAndQuery, "CategoryUploadImage", eeex.Message);
                return lblThumb.Text;
            }

            if (fileExtension == ".webp")
            {
                FileUpload1.SaveAs(iconPath);

            }
            else if (fileExtension == ".gif")
            {
                FileUpload1.SaveAs(iconPath);

            }
            else
            {
                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload1.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                if (fileExtension == ".png")
                {
                    CommonModel.Savepng(iconPath, objImagesmallBig, 99);
                }
                else { CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99); }
            }
            thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
        }
        else
        {
            thumbImage = lblThumb.Text;
        }
        #endregion
        return thumbImage;
    }

    public string CheckImageFormat1()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload2.HasFile)
        {       
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower());

            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                if (fileExtension == ".webp")
                {

                    return thumbImage;
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload2.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    if (bmpPostedImageBig.Height != 500 && bmpPostedImageBig.Width != 400)
                    {
                        return "Size";
                    }
                }

            }
            else
            {
                return "Format";
            }
        }
        #endregion
        return thumbImage;
    }

    public string UploadImage1()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload2.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-mobBanImg".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            try
            {
                if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb.Text))))
                {
                    File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb.Text)));
                }
            }
            catch (Exception eeex)
            {
                CommonModel.CaptureException(Request.Url.PathAndQuery, "CategoryUploadImage", eeex.Message);
                return lblThumb1.Text;
            }

            if (fileExtension == ".webp")
            {
                FileUpload2.SaveAs(iconPath);

            }
            else if (fileExtension == ".gif")
            {
                FileUpload2.SaveAs(iconPath);

            }
            else
            {
                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload2.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                if (fileExtension == ".png")
                {
                    CommonModel.Savepng(iconPath, objImagesmallBig, 99);
                }
                else { CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99); }
            }
            thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
        }
        else
        {
            thumbImage = lblThumb1.Text;
        }
        #endregion
        return thumbImage;
    }

    protected void addBanner_Click(object sender, EventArgs e)
    {
        Response.Redirect("banner-images.aspx");
    }
}