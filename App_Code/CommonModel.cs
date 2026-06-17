using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Configuration;

/// <summary>
/// Summary description for CommonModel
/// </summary>
public class CommonModel
{
    public CommonModel()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #region Implemented Methods
    public static string IPAddress()
    {
        string ipadd = "";
        try
        {
            String ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                string ipStr = ip.Replace("::ffff:", "");
                ip = ipStr;
            }
            ipadd = ip;
        }
        catch (Exception ex)
        {
            CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "IPAddress", ex.Message);
        }
        return ipadd;
    }
    public static string urlval(string url)
    {
        string[] strArr = url.Split('-');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + " " + strArr[i];
            }
        }
        return resulturl;
    }

    public static string seourl(string url)
    {
        string[] strArr = url.Split(' ');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + "-" + strArr[i];
            }
        }
        return resulturl;
    }


    public static void SaveJpeg(string path, System.Drawing.Image img, int quality)
    {
        if (quality < 0 || quality > 100)
            throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");

        // Encoder parameter for image quality 
        EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
        // JPEG image codec 
        ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");
        EncoderParameters encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = qualityParam;

        //img.Width = 800;
        img.Save(path, jpegCodec, encoderParams);
    }
    public static void Savepng(string path, System.Drawing.Image img, int quality)
    {
        if (quality < 0 || quality > 100)
            throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");

        // Encoder parameter for image quality 
        EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
        // JPEG image codec 
        ImageCodecInfo jpegCodec = GetEncoderInfo("image/png");
        EncoderParameters encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = qualityParam;

        //img.Width = 800;
        img.Save(path, jpegCodec, encoderParams);
    }

    public static System.Drawing.Image ScaleImageBig(System.Drawing.Image image, int height, int width)
    {
        var newImage = new Bitmap(width, height);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, width, height);
        }
        return newImage;
    }
    public static ImageCodecInfo GetEncoderInfo(string mimeType)
    {
        // Get image codecs for all image formats 
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

        // Find the correct image codec 
        for (int i = 0; i < codecs.Length; i++)
            if (codecs[i].MimeType == mimeType)
                return codecs[i];

        return null;
    }
    public static string Encrypt(string clearText)
    {
        string EncryptionKey = "GV1001234567890$%^&*MYQ";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }
    public static string Decrypt(string cipherText)
    {
        string EncryptionKey = "GV1001234567890$%^&*MYQ";
        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return cipherText;
    }
    public static DateTime UTCTime()
    {
        DateTime localTime;
        DateTime utcTime = DateTime.UtcNow;

        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi); // convert from utc to local
        return localTime;

        //DateTime utcTime = DateTime.UtcNow;
        //return utcTime;
    }
    public static void CaptureException(string pg, string block, string excep)
    {
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            SqlCommand cmd = new SqlCommand("insert into CaptureException (Ex_Page, Ex_Block, Excep, Added_On, Added_IP) values(@Ex_Page, @Ex_Block, @Excep, @Added_On, @Added_IP)", conGV);
            cmd.Parameters.AddWithValue("@Ex_Page", SqlDbType.NVarChar).Value = pg;
            cmd.Parameters.AddWithValue("@Ex_Block", SqlDbType.NVarChar).Value = block;
            cmd.Parameters.AddWithValue("@Excep", SqlDbType.NVarChar).Value = excep;
            cmd.Parameters.AddWithValue("@Added_On", SqlDbType.DateTime).Value = UTCTime();
            cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.NVarChar).Value = IPAddress();
            conGV.Open();
            int res = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {

        }
    }
    public static string GetTimeFormat(DateTime dt)
    {
        string calctime = "";
        try
        {
            dt = TimeZoneInfo.ConvertTimeToUtc(dt);
            const int SECOND = 1;
            const int MINUTE = 60 * SECOND;
            const int HOUR = 60 * MINUTE;
            const int DAY = 24 * HOUR;
            const int MONTH = 30 * DAY;

            TimeSpan ts = (TimeZoneInfo.ConvertTimeToUtc(UTCTime()) - dt);
            double delta = Math.Abs(ts.TotalSeconds);

            if (ts.TotalSeconds < 60)
                //return Math.Round(ts.TotalSeconds) + " seconds ago";
                return "Few seconds ago";

            if (ts.TotalSeconds < 120)
                return calctime = "a minute ago";

            if (ts.TotalMinutes < 60)
                //return calctime = Math.Round(ts.TotalMinutes) + " minutes ago";
                return calctime = "Few mins ago";

            if (ts.TotalMinutes < 120)
                return calctime = "an hour ago";

            if (ts.TotalHours < 24)
                //return calctime = Math.Round(ts.TotalHours) + " hours ago";
                return calctime = "Few hours ago";

            if (ts.TotalHours < 48)
                return calctime = "yesterday";

            if (ts.TotalDays < 30)
                return calctime = Math.Round(ts.TotalDays) + " days ago";

            if (ts.TotalDays < 60)
            {
                int months = Convert.ToInt32(Math.Floor((double)ts.Days / 30));
                return months <= 1 ? calctime = months + " month ago" : calctime = months + " months ago";
            }
            else
            {
                int years = Convert.ToInt32(Math.Floor((double)ts.Days / 365));
                return years <= 1 ? calctime = years + " year ago" : calctime = years + " years ago";
            }
            #region Old Code
            //TimeSpan ts = DateTime.Now - dt;
            //int a = 0;
            //int b = 0;
            //int c = 0;
            //a = ts.Days;
            //b = ts.Hours;
            //c = ts.Minutes;
            //Double min = 0;
            //Double dy = 0;
            //Double hr = 0;
            //if (ts.TotalHours % 24 > 0)
            //{
            //    min = (ts.TotalHours % 24) / 60;
            //}
            //else if (ts.TotalDays % 1 > 0)
            //{
            //    hr = (ts.TotalHours / 24);
            //}
            //else if (ts.TotalDays % 1 > 0)
            //{
            //    dy = (ts.TotalDays / 1);
            //}
            //var dyit = a <= 0 ? "" : a == 1 ? a + " day " : a + " days ";
            //var hrit = b <= 0 ? "" : b == 1 ? b + " hour " : b + " hours ";
            //var mmit = c <= 0 || c >= 60 ? "" : c == 1 ? c + " min " : c + " mins ";
            //ttl = dyit == "" && hrit == "" && mmit == "" ? "Few seconds ago" : dyit + @" " + hrit + @" " + mmit + @" ago";
            #endregion
        }
        catch (Exception ex)
        { CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTimeFormat", ex.Message); }
        return calctime;
    }
    #endregion
}