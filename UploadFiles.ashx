
<%@ WebHandler Language="C#" Class="UploadFiles" %>

using System;
using System.IO;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Net;


public class UploadFiles : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";



        String ErrorMSG = "";
        
        
        try
        {
            Int32 drawdown_id = Convert.ToInt32(context.Request.Form["drawdown_id"]);

            String cus_id = context.Request.Form["cus_id"];

            Int32 doc_id = Convert.ToInt32(context.Request.Form["doc_id"]);

            String required = context.Request.Form["required"];
            String expiry = context.Request.Form["expiry"];
            String remarks = context.Request.Form["remarks"];
            

            HttpPostedFile postedFile = context.Request.Files["file"];
            

            if (postedFile == null || postedFile.ContentLength == 0)
                throw new Exception("No file received.");

            // Convert expiry date
            if (!string.IsNullOrEmpty(expiry))
            {
                DateTime expiryDate;

                if (!DateTime.TryParseExact(
                    expiry,
                    "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out expiryDate))
                {
                    throw new Exception("Invalid expiry date.");
                }

                expiry = expiryDate.ToString("yyyy-MM-dd");
            }

            String fileName = cus_id + "_" + doc_id + "_" +
                              Path.GetFileName(postedFile.FileName);

            String path = @"E:\CAD_Doc\";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            postedFile.SaveAs(Path.Combine(path, fileName));

          


            String cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

            //using (SqlConnection connection = new SqlConnection(@"Data Source=HO-IT-101;Initial Catalog=db_CAD;User ID=sa;Password=Mbl@1234;Integrated Security=False;MultipleActiveResultSets=True;"))
            using (SqlConnection connection = new SqlConnection(cs))
            {
                using (SqlCommand command = new SqlCommand("usp_SaveDocumentUpload_Drawdown_With_FileUpload", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@drawdown_id", drawdown_id);
                    command.Parameters.AddWithValue("@cus_id", cus_id);
                    command.Parameters.AddWithValue("@doc_id", doc_id);
                    command.Parameters.AddWithValue("@required", required);
                    command.Parameters.AddWithValue("@status", "Obtained");
                    //command.Parameters.AddWithValue("@reason", fileName);
                    //command.Parameters.AddWithValue("@date", DateTime.Now);

                    if (expiry != "")
                    {
                        command.Parameters.AddWithValue("@expiry", expiry);
                    }

                    command.Parameters.AddWithValue("@remarks", remarks);
                    command.Parameters.AddWithValue("@file_name", fileName);
                    command.Parameters.AddWithValue("@upload_date_time", DateTime.Now);
                    command.Parameters.AddWithValue("@upload_by", "test");
                    command.Parameters.AddWithValue("@upload_ip", "127.0.0.1");


                    /*
                
                    command.Parameters.Add("@cus_id", SqlDbType.VarChar, 50).Value = cus_id;
                    command.Parameters.Add("@doc_id", SqlDbType.Int).Value = doc_id;
                    command.Parameters.Add("@required", SqlDbType.VarChar, 10).Value = required;
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Obtained";
                    command.Parameters.Add("@reason", SqlDbType.VarChar, 500).Value = fileName;
                    command.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Now;
                    command.Parameters.Add("@expiry", SqlDbType.VarChar, 50).Value = "Test";
                    command.Parameters.Add("@remarks", SqlDbType.VarChar, 500).Value = remarks;
                    command.Parameters.Add("@file_name", SqlDbType.VarChar, 500).Value = fileName;
                    command.Parameters.Add("@upload_date_time", SqlDbType.DateTime).Value = DateTime.Now;
                    command.Parameters.Add("@upload_by", SqlDbType.VarChar, 100).Value = upload_by;
                    command.Parameters.Add("@upload_ip", SqlDbType.VarChar, 50).Value = upload_ip; 
                 
                    */

                    try
                    {
                        connection.Open();

                        int i = command.ExecuteNonQuery();

                        if (i > 0)
                        {
                            ErrorMSG = "OK";


                        }
                        else
                        {
                            ErrorMSG = "Error";
                        }

                        /*
                                            HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.OK;
                                            HttpContext.Current.Response.Write(fileName);
                                            HttpContext.Current.Response.Flush();
                        */

                    }
                    catch (Exception ex)
                    {
                        /*
                                            ErrorMSG = ex.Message;
                                            HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                                            HttpContext.Current.Response.Write(ex.Message);
                                            HttpContext.Current.Response.Flush();
                        */

                    }

                }
            }






            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            context.Response.Write("{\"success\":true,\"fileName\":\"" + HttpUtility.JavaScriptStringEncode(fileName) + "\"}");


        }

        catch (Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            context.Response.Write("{\"success\":false,\"message\":\"" + HttpUtility.JavaScriptStringEncode(ErrorMSG + "~" + ex.Message) + "\"}");

        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
