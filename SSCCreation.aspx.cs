using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web.Services;


public partial class SSCCreation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        int drawdownId = Convert.ToInt32(547);
        //int sscNumber = GetNextSscNumber(); // your auto-generation logic

        byte[] pdfBytes = SscPdfGenerator.Generate_Centralized_Uncon_SscPdf(drawdownId);

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=SSC_" + drawdownId + ".pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();

    }
    protected void btnDownloadCond_Click(object sender, EventArgs e)
    {
        int drawdownId = Convert.ToInt32(547);
        //int sscNumber = GetNextSscNumber(); // your auto-generation logic

        byte[] pdfBytes = SscPdfGenerator.Generate_Centralized_Cond_SSCPdf(drawdownId);

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=SSC_" + drawdownId + ".pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();

    }

    protected void btnDownloadUnConDeCenSSC_Click(object sender, EventArgs e)
    {
        int drawdownId = Convert.ToInt32(547);
        //int sscNumber = GetNextSscNumber(); // your auto-generation logic

        byte[] pdfBytes = SscPdfGenerator.Generate_Decentralized_Uncon_SscPdf(drawdownId);

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=SSC_" + drawdownId + ".pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();

    }
    protected void btnDownloadConDeCenSSC_Click(object sender, EventArgs e)
    {
        int drawdownId = Convert.ToInt32(547);
        //int sscNumber = GetNextSscNumber(); // your auto-generation logic

        byte[] pdfBytes = SscPdfGenerator.Generate_Decentralized_Cond_SSCPdf(drawdownId);

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=SSC_" + drawdownId + ".pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        int drawdownId = 476;

        byte[] pdfBytes = SscPdfGenerator.Generate_Centralized_Uncon_SscPdf(drawdownId);

        // PDF storage location
        string folderPath = @"E:\eDoc_SSC";

        // Create folder if not exists
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // File name
        string fileName = "SSC_" + drawdownId + ".pdf";

        // Complete file path
        string filePath = Path.Combine(folderPath, fileName);

        // Write PDF file
        File.WriteAllBytes(filePath, pdfBytes);

        // Optional confirmation
        lblMessage.Text = "PDF saved successfully: " + filePath;
    }





    [WebMethod]
    public static string GenerateSSC_OLD(int drawdownId)
    {
        try
        {
            // Generate PDF
            byte[] pdfBytes =
                SscPdfGenerator.Generate_Centralized_Uncon_SscPdf(drawdownId);

            // Storage location
            string folderPath = @"E:\eDoc_SSC";

            // Create folder if not exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // File name
            string fileName = "SSC_" + drawdownId + ".pdf";

            // Complete file path
            string filePath = Path.Combine(folderPath, fileName);

            // Save PDF
            File.WriteAllBytes(filePath, pdfBytes);

            return "PDF generated successfully: " + fileName;
        }
        catch (Exception ex)
        {
            // Log exception in production
            return "ERROR: " + ex.Message;
        }
    }



    [WebMethod(EnableSession = true)]
    public static String GenerateSSC(int drawdownId)
    {



        try
        {
            byte[] pdfBytes = SscPdfGenerator.Generate_Centralized_Uncon_SscPdf(drawdownId);

            string folderPath = @"E:\eDoc_SSC";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            String fileName = "SSC_" + drawdownId + ".pdf";
            String filePath = Path.Combine(folderPath, fileName);

            // Save PDF on server
            File.WriteAllBytes(filePath, pdfBytes);

            // Insert file information into database here
            // InsertSSCFile(drawdownId, fileName, "Centralized",
            //               "PDF", HttpContext.Current.User.Identity.Name);


            int i = InsertSSCFile(drawdownId, fileName, "Centralized", "Conditional", "Test");


            // Return browser-accessible URL
            String pdfUrl = VirtualPathUtility.ToAbsolute("~/ViewSSC.ashx?id=" + drawdownId);

            return pdfUrl;


        }
        catch (Exception ex)
        {
            // Log exception
            throw new Exception("PDF generation failed." + ex.Message);
        }
    }






    [WebMethod(EnableSession = true)]
    public static String GenerateSSC_V2(int drawdownId)
    {
        try
        {
            String conditional = "";
            String mode = "";

            // 1. Get SSC type and mode from stored procedure
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("getSSC", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value = drawdownId;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            conditional = dr["typ"].ToString();
                            mode = dr["mode"].ToString();
                        }
                        else
                        {
                            throw new Exception("SSC information not found.");
                        }
                    }
                }
            }




            // 2. Call appropriate PDF generator
            byte[] pdfBytes;

            if (mode.Equals("Centralized", StringComparison.OrdinalIgnoreCase))
            {
                if (conditional.Equals("Conditional", StringComparison.OrdinalIgnoreCase))
                {
                    pdfBytes = SscPdfGenerator.Generate_Centralized_Cond_SSCPdf(drawdownId);
                }
                else
                {
                    pdfBytes = SscPdfGenerator.Generate_Centralized_Uncon_SscPdf(drawdownId);
                }
            }
            else if (mode.Equals("Decentralized", StringComparison.OrdinalIgnoreCase))
            {
                if (conditional.Equals("Conditional", StringComparison.OrdinalIgnoreCase))
                {
                    pdfBytes = SscPdfGenerator.Generate_Decentralized_Cond_SSCPdf(drawdownId);
                }
                else
                {
                    pdfBytes = SscPdfGenerator.Generate_Decentralized_Uncon_SscPdf(drawdownId);
                }

            }
            else
            {
                throw new Exception("Invalid SSC operation mode: " + mode);
            }



            // 3. Save PDF
            String folderPath = @"E:\eDoc_SSC";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            String fileName = "SSC_" + drawdownId + ".pdf";
            String filePath = Path.Combine(folderPath, fileName);

            File.WriteAllBytes(filePath, pdfBytes);

            // 4. Insert file information
            String userName = HttpContext.Current.User.Identity.Name;

            Int32 i = InsertSSCFile(
                   drawdownId,
                   fileName,
                   mode,
                   conditional,
                   userName
               );

            // 5. Return browser-accessible URL
            String pdfUrl = VirtualPathUtility.ToAbsolute("~/ViewSSC.ashx?id=" + drawdownId);

            return pdfUrl;

        }


        catch (Exception ex)
        {
            throw new Exception("PDF generation failed: " + ex.Message);
        }
    }



    private static void UpdateSSCFile(
    int drawdownId,
    string fileName,
    string mode,
    string type,
    string createBy)
    {
        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("SP_Update_SSC_File", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownId;
                cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 255).Value = fileName;
                cmd.Parameters.Add("@Mode", SqlDbType.VarChar, 50).Value = mode;
                cmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = type;
                cmd.Parameters.Add("@CreateBy", SqlDbType.VarChar, 100).Value = createBy;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }


    public static Int32 InsertSSCFile(
    Int32 drawdownId,
    String fileName,
    String sscMode,
    String type,
    String createBy)
    {
        String cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("usp_Insert_SSC_Files", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value = drawdownId;

                cmd.Parameters.Add("@file_name", SqlDbType.VarChar, 500).Value = fileName;

                cmd.Parameters.Add("@ssc_mode", SqlDbType.VarChar, 50).Value = sscMode;

                cmd.Parameters.Add("@type", SqlDbType.VarChar, 50).Value = type;

                cmd.Parameters.Add("@create_by", SqlDbType.VarChar, 500).Value = createBy;

                cmd.Parameters.Add("@create_date", SqlDbType.DateTime).Value = DateTime.Now;

                con.Open();

                object result = cmd.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }
}
