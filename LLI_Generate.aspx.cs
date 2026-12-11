using iTextSharp.text.pdf.parser;
using Newtonsoft.Json;
using NReco.PdfGenerator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LLI_Generate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    public class LLIRequest
    {

        public Int32 drawdown_id { get; set; }
        public MasterInfo master { get; set; }

        public FacilityInfo[] facilities { get; set; }

        public RemarksInfo[] remarks { get; set; }




        public String masterHTML { get; set; }

        public String facilitiesHTML { get; set; }

        public String remarksHTML { get; set; }
    }

    public class MasterInfo
    {
        public string id { get; set; }
        public string edoc_id { get; set; }
        public string edoc_refno { get; set; }
        public string booking_branch { get; set; }
        public string sanction_reference { get; set; }
        public string sanction_date { get; set; }
    }

    public class FacilityInfo
    {
        public string loan_nature { get; set; }
        public string amount { get; set; }
        public string validity { get; set; }
        public string customer_name { get; set; }
        public string drawdown_asked_for { get; set; }
        public string limit_reference { get; set; }
        public string child_code { get; set; }
        public string parent_code { get; set; }
    }

    public class RemarksInfo
    {
        public string SL { get; set; }
        public string Remarks { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object SaveLLIComplete(LLIRequest request)
    {
        try
        {
            if (request == null || request.master == null)
            {
                return new
                {
                    Success = false,
                    Message = "Invalid request data."
                };
            }

            // Convert complete request into JSON
            string jsonData = JsonConvert.SerializeObject(request);

            string connectionString =
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                INSERT INTO LLI_Submissions
                (
                    PayloadJson,
                    CreatedAt
                )
                VALUES
                (
                    @PayloadJson,
                    GETDATE()
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@PayloadJson", SqlDbType.NVarChar, -1)
                        .Value = jsonData;

                    int savedId = Convert.ToInt32(cmd.ExecuteScalar());

                    return new
                    {
                        Success = true,
                        Message = "Data saved successfully.",
                        Id = savedId
                    };
                }
            }
        }
        catch (Exception ex)
        {
            return new
            {
                Success = false,
                Message = ex.Message
            };
        }
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object SaveLLIComplete_V2(LLIRequest request)
    {


        String Inputter = HttpContext.Current.Session["DomainID"].ToString();


        try
        {
            if (request == null || request.master == null)
            {
                return new
                {
                    Success = false,
                    Message = "Invalid request data."
                };
            }

            // Convert each object separately into JSON

            Int32 drawdown_id = Convert.ToInt32(request.drawdown_id);

            String masterJson = JsonConvert.SerializeObject(request.master);

            String facilitiesJson = JsonConvert.SerializeObject(request.facilities);

            String remarksJson = JsonConvert.SerializeObject(request.remarks);

            String masterHTML = request.masterHTML;

            String facilitiesHTML = request.facilitiesHTML;

            String remarksHTML = request.remarksHTML;


            String connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                String query = @"

declare
     @dm_role int
    ,@unit_head_role int


select @dm_role=dm_role,@unit_head_role=unit_head_role from   t_Drawdown_V2 where drawdown_id=@DrawdownId


                delete t_LLI_Submissions where DrawdownId=@DrawdownId

                INSERT INTO t_LLI_Submissions
                (
                    DrawdownId,    
                    MasterJson,
                    FacilitiesJson,
                    RemarksJson,
                    MasterHTML,
                    FacilitiesHTML,
                    RemarksHTML,
                    CreatedAt,
                    CreatedBy,
                    Status,
                    RM_Role,
                    Unit_Head_Role
                )

                VALUES
                (
                    @DrawdownId,
                    @MasterJson,
                    @FacilitiesJson,
                    @RemarksJson,
                    @MasterHTML,
                    @FacilitiesHTML,
                    @RemarksHTML,
                    GETDATE(),
                    @CreatedBy,
                    1,
                    @dm_role,
                    @unit_head_role
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);

                update t_Drawdown_V2  set status=42 where drawdown_id=" + drawdown_id + @"



";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int, -1).Value = drawdown_id;
                    cmd.Parameters.Add("@MasterJson", SqlDbType.NVarChar, -1).Value = masterJson;
                    cmd.Parameters.Add("@FacilitiesJson", SqlDbType.NVarChar, -1).Value = facilitiesJson;
                    cmd.Parameters.Add("@RemarksJson", SqlDbType.NVarChar, -1).Value = remarksJson;

                    cmd.Parameters.Add("@MasterHTML", SqlDbType.NVarChar, -1).Value = masterHTML;
                    cmd.Parameters.Add("@FacilitiesHTML", SqlDbType.NVarChar, -1).Value = facilitiesHTML;
                    cmd.Parameters.Add("@RemarksHTML", SqlDbType.NVarChar, -1).Value = remarksHTML;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, -1).Value = Inputter;

                    int savedId = Convert.ToInt32(cmd.ExecuteScalar());

                    return new
                    {
                        Success = true,
                        Message = "LLI generated successfully.",
                        Id = savedId
                    };


                }
            }
        }
        catch (Exception ex)
        {
            // Log exception on server
            return new
            {
                Success = false,
                Message = "Unable to generate LLI:" + ex.Message
            };
        }
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GetLLIData(int drawdownid)
    {
        try
        {
            String connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                String query = @"

                SELECT 
                    DrawdownId,
                    MasterJson,
                    FacilitiesJson,
                    RemarksJson,
                    MasterHtml,
                    FacilitiesHtml,
                    RemarksHtml
                FROM 
                    t_LLI_Submissions
                WHERE 
                    DrawdownId = @DrawdownId
            ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownid;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new
                            {
                                Success = true,
                                DrawdownId = dr["DrawdownId"].ToString(),
                                MasterJson = dr["MasterJson"].ToString(),
                                FacilitiesJson = dr["FacilitiesJson"].ToString(),
                                RemarksJson = dr["RemarksJson"].ToString(),

                                MasterHtml = dr["MasterHtml"].ToString(),
                                FacilitiesHtml = dr["FacilitiesHtml"].ToString(),
                                RemarksHtml = dr["RemarksHtml"].ToString()


                            };
                        }
                    }
                }
            }

            return new
            {
                Success = false,
                Message = "No record found."
            };
        }
        catch (Exception ex)
        {
            // Log ex on server
            return new
            {
                Success = false,
                Message = "Unable to retrieve data."
            };
        }
    }




    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GenerateLLIPdf(int drawdownid)
    {
        try
        {
            String masterHtml = "";
            String facilitiesHtml = "";
            String remarksHtml = "";

            String cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            // 1. Get saved HTML from database
            using (SqlConnection con = new SqlConnection(cs))
            {
                String sql = @"
                SELECT MasterHtml, FacilitiesHtml, RemarksHtml
                FROM t_LLI_Submissions
                WHERE DrawdownId = @DrawdownId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownid;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            return new
                            {
                                Success = false,
                                Message = "Record not found."
                            };
                        }

                        masterHtml = dr["MasterHtml"] == DBNull.Value ? "" : dr["MasterHtml"].ToString();

                        facilitiesHtml = dr["FacilitiesHtml"] == DBNull.Value ? "" : dr["FacilitiesHtml"].ToString();

                        remarksHtml = dr["RemarksHtml"] == DBNull.Value ? "" : dr["RemarksHtml"].ToString();


                    }
                }
            }



            String sigFolder = @"E:\eDoc_Signature";

            String sigDocumentManager = System.IO.Path.Combine(sigFolder, "11.png");

            String sigDocumentationHead = System.IO.Path.Combine(sigFolder, "12.png");

            String sigLimitManager = System.IO.Path.Combine(sigFolder, "13.png");

            String sigLimitHead = System.IO.Path.Combine(sigFolder, "14.png");


            String docManagerUrl = new Uri(sigDocumentManager).AbsoluteUri;
            String docHeadUrl = new Uri(sigDocumentationHead).AbsoluteUri;
            String limitManagerUrl = new Uri(sigLimitManager).AbsoluteUri;
            String limitHeadUrl = new Uri(sigLimitHead).AbsoluteUri;



            // 2. Build complete HTML document
        


            StringBuilder html = new StringBuilder();

            html.Append(@"




<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8' />

<style>

    body {
        font-family: Arial, sans-serif;
        font-size: 10px;
        color: #222;
    }

    .annexure {
        font-weight: bold;
        font-size: 11px;
        margin-bottom: 20px;
    }

    .header {
        text-align: center;
        margin-bottom: 20px;
    }

    .bank {
        font-size: 18px;
        font-weight: bold;
    }

    .division {
        font-size: 12px;
        font-weight: bold;
    }

    .title {
        font-size: 13px;
        font-weight: bold;
        margin-top: 12px;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 10px;
        margin-bottom: 15px;
    }

    th, td {
        border: 1px solid #555;
        padding: 5px 7px;
        font-size: 9px;
    }

    th {
        background: #e5e5e5;
        font-weight: bold;
        text-align: left;
    }

    .label {
        font-weight: bold;
        width: 22%;
    }

    .value {
        width: 28%;
    }

    .section-title {
        background: #c8c8c8;
        font-weight: bold;
        padding: 5px;
        margin-top: 15px;
    }

    .declaration {
        font-size: 10px;
        font-weight: bold;
        margin: 12px 0;
        text-align: justify;
    }

    .request {
        border: 1px solid #555;
        padding: 8px;
        margin-top: 10px;
    }

    .signature-table {
        margin-top: 55px;
        page-break-inside: avoid;
    }

    .signature-table td {
        height: 85px;
        width: 50%;
        border: none;
        vertical-align: bottom;
        padding: 10px;
    }

    .signature-line {
        border-top: 1px solid #222;
        width: 190px;
        padding-top: 5px;
        font-weight: bold;
    }

    .signature-note {
        font-weight: normal;
        font-size: 9px;
    }

    tr {
        page-break-inside: avoid;
    }

    thead {
        display: table-header-group;
    }



body {
    font-family: Arial, sans-serif;
    font-size: 12px;
    color: #222;
    line-height: 1.5;
}

.annexure {
    font-size: 13px;
    font-weight: bold;
}

.bank {
    font-size: 22px;
    font-weight: bold;
}

.division {
    font-size: 15px;
    font-weight: bold;
}

.title {
    font-size: 16px;
    font-weight: bold;
}

th, td {
    font-size: 12px;
    padding: 7px 9px;
}

.section-title {
    font-size: 13px;
    font-weight: bold;
    padding: 7px;
}

.declaration {
    font-size: 12px;
    line-height: 1.6;
}

.request {
    font-size: 12px;
    padding: 10px;
}

.signature-line {
    font-size: 12px;
}

.signature-note {
    font-size: 11px;
}




.signature-table {
    width: 100%;
    border-collapse: collapse;
    margin-top: 35px;
    page-break-inside: avoid;
}

.signature-table td {
    width: 50%;
    height: 125px;
    border: none;
    padding: 10px 15px;
    vertical-align: bottom;
}

.signature-image {
    height: 65px;
    margin-bottom: 5px;
}

.signature-image img {
    width: 150px;
    height: 60px;
    object-fit: contain;
}

.signature-line {
    border-top: 1px solid #333;
    width: 210px;
    padding-top: 6px;
    font-size: 13px;
    font-weight: bold;
}

.signature-note {
    font-size: 12px;
    font-weight: normal;
}

</style>
</head>

<body>

<div class='annexure'>
  
</div>

<div class='header'>

    <div class='bank'>Mercantile Bank PLC</div>

    <div class='division'>
        Credit Administration Division
    </div>

    <div class='title'>
        Limit Loading Instruction Reference
    </div>

</div>

");

            // Master Information
            html.Append(masterHtml);

            // Customer Information
            html.Append(@"
<div class='section-title'>Customer / Group Information</div>
");

            // Existing customer/group HTML
            // Append your customer information HTML here

            // Declaration
            html.Append(@"
<div class='declaration'>

We declare that all security documentations have
been completed and physically checked by Branch,
virtually confirmed by CAD.

</div>
<!--
<div class='section-title'>Request for</div>

<div class='request'>

&#9633; New
&nbsp;&nbsp;&nbsp;
&#9633; Renewal/Reduction/Enhancement
&nbsp;&nbsp;&nbsp;
&#9633; Limit Reverse
&nbsp;&nbsp;&nbsp;
&#9633; Limit Rearrange

<br/><br/>

&#9633; Others Please Specify

</div>-->
");

            // Facilities
            html.Append(@"
<div class='section-title'>
    Facility Information
</div>
");

            html.Append(facilitiesHtml);

            // Remarks
            html.Append(@"
<div class='section-title'>
    Remarks
</div>
");

            html.Append(remarksHtml);

            // Signatures

            html.Append(@"

<table class='signature-table'>

<tr>

<td>

    <div class='signature-image'>
        <img src='" + docManagerUrl + @"' />
    </div>

    <div class='signature-line'>
 Document Manager
</br>&nbsp;
        
    </div>

</td>

<td>

    <div class='signature-image'>
        <img src='" + docHeadUrl + @"' />
    </div>

    <div class='signature-line'>
        Unit Head
        <br/>
        <span class='signature-note'>
            Documentation Unit
        </span>
    </div>

</td>

</tr>

<tr>

<td>

    <div class='signature-image'>
        <img src='" + limitManagerUrl + @"' />
    </div>

    <div class='signature-line'>Limit Manager
</br>
   &nbsp;
    </div>

</td>

<td>

    <div class='signature-image'>
        <img src='" + limitHeadUrl + @"' />
    </div>

    <div class='signature-line'>
        Unit Head
        <br/>
        <span class='signature-note'>
            Limit Maintenance Unit
        </span>
    </div>

</td>

</tr>

</table>

");



            // 3. Generate PDF



            HtmlToPdfConverter pdf = new HtmlToPdfConverter();

            pdf.Size = PageSize.A4;
            pdf.Orientation = PageOrientation.Portrait;

            pdf.Margins = new PageMargins
            {
                Top = 12,
                Bottom = 18,
                Left = 12,
                Right = 12
            };

            pdf.CustomWkHtmlArgs = "--enable-local-file-access";

            pdf.PageFooterHtml = @"
<div style='font-family:Arial;
            font-size:10px;
            text-align:center;
            width:100%;'>
    Page <span class='page'></span>
    of <span class='topage'></span>
</div>";



            byte[] pdfBytes = pdf.GeneratePdf(html.ToString());

            // 4. Generate PDF bytes
            //byte[] pdfBytes = pdfConverter.GeneratePdf(html.ToString());

            // 5. Return Base64 PDF
            /*
            return new
            {
                Success = true,
                FileName = "Drawdown_" + DrawdownId + ".pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            };
            */



            var htmlToPdf = new HtmlToPdfConverter
            {
                Size = PageSize.Legal,
                Orientation = PageOrientation.Portrait,
                Margins = new PageMargins { Top = 12, Bottom = 15, Left = 10, Right = 10 }
            };

             


            htmlToPdf.CustomWkHtmlArgs = "--enable-local-file-access";


            //var html = String.Format("<body>Hello world: {0}</body>", DateTime.Now);


            //byte[] pdfBytes = htmlToPdf.GeneratePdf(sb.ToString());

            /*
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Checklist.pdf");
            Response.BinaryWrite(pdfBytes);
            Response.End();
            */


            String folderPath = @"E:\eDoc_LLI";
            String filePath = System.IO.Path.Combine(folderPath, drawdownid + "_LLI.pdf");

            // Create folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Delete existing file
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Save PDF
            File.WriteAllBytes(filePath, pdfBytes);


            //return sb.ToString();



            //Show PDF in browser

            /*
        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "inline; filename=" + drawdown_id + "_Checklist.pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();
            */



           return new
           {
               Success = true,
               FileName = drawdownid + "_LLI.pdf",
               PdfBase64 = Convert.ToBase64String(pdfBytes)
           };



        }

        catch (Exception ex)
        {
            // Log ex.ToString() on the server
            return new
            {
                Success = false,
                Message = "PDF generation failed:" + ex.Message
            };
        }
    }


     


    private static string BuildLimitLoadingHtml(DataSet ds)
    {
        string path = HttpContext.Current.Server.MapPath("~/Templates/LimitLoadingInstruction.html");

        string html = HtmlTemplateHelper.LoadTemplate(path);

        DataRow m = ds.Tables[0].Rows[0];

        // Master information
        html = HtmlTemplateHelper.Replace(
            html, "InstructionDate", m["InstructionDate"]);

        html = HtmlTemplateHelper.Replace(
            html, "BranchName", m["BranchName"]);

        html = HtmlTemplateHelper.Replace(
            html, "ApprovalAuthority", m["ApprovalAuthority"]);

        html = HtmlTemplateHelper.Replace(
            html, "SanctionReference", m["SanctionReference"]);

        html = HtmlTemplateHelper.Replace(
            html, "SanctionDate", m["SanctionDate"]);

        html = HtmlTemplateHelper.Replace(
            html, "ProposalDate", m["ProposalDate"]);

        html = HtmlTemplateHelper.Replace(
            html, "DrawdownReference", m["DrawdownReference"]);

        html = HtmlTemplateHelper.Replace(
            html, "GroupName", m["GroupName"]);

        html = HtmlTemplateHelper.Replace(
            html, "GroupID", m["GroupID"]);

        // Customer information
        html = HtmlTemplateHelper.ReplaceHtml(
            html, "CustomerRows",
            LimitLoadingHtmlBuilder.CustomerRows(ds.Tables[1]));

        // Request type
        html = HtmlTemplateHelper.ReplaceHtml(
            html, "NewChecked",
            Check(m["IsNew"]));

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "RenewalChecked",
            Check(m["IsRenewal"]));

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "ReverseChecked",
            Check(m["IsLimitReverse"]));

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "RearrangeChecked",
            Check(m["IsLimitRearrange"]));

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "OthersChecked",
            Check(m["IsOthers"]));

        html = HtmlTemplateHelper.Replace(
            html, "OtherSpecification", m["OtherSpecification"]);

        // Facility information
        html = HtmlTemplateHelper.Replace(
            html, "FacilityCustomerName", m["CustomerName"]);

        html = HtmlTemplateHelper.Replace(
            html, "FacilityCustomerID", m["CustomerID"]);

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "FacilityHeaders",
            LimitLoadingHtmlBuilder.FacilityHeaders());

        html = HtmlTemplateHelper.ReplaceHtml(
            html, "FacilityRows",
            LimitLoadingHtmlBuilder.FacilityRows(ds.Tables[2]));

        // Remarks
        html = HtmlTemplateHelper.ReplaceHtml(
            html, "RemarksRows",
            LimitLoadingHtmlBuilder.RemarksRows(ds.Tables[3]));

        html = HtmlTemplateHelper.Replace(
            html, "PageNumber", 32);

        html = HtmlTemplateHelper.Replace(
            html, "TotalPages", 32);

        return html;
    }

    private static string Check(object value)
    {
        if (value == null || value == DBNull.Value)
            return "";

        string v = Convert.ToString(value);

        bool selected = v == "1" ||
            v.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("true", StringComparison.OrdinalIgnoreCase);

        return selected ? "&#10003;" : "";
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GenerateLLIPdf_V2(int drawdownid)
    {
        try
        {
            String masterHtml = "";
            String facilitiesHtml = "";
            String remarksHtml = "";

            String cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            // 1. Get saved HTML from database
            using (SqlConnection con = new SqlConnection(cs))
            {
                String sql = @"
                SELECT MasterHtml, FacilitiesHtml, RemarksHtml
                FROM t_LLI_Submissions
                WHERE DrawdownId = @DrawdownId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownid;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            return new
                            {
                                Success = false,
                                Message = "Record not found."
                            };
                        }

                        masterHtml = dr["MasterHtml"] == DBNull.Value ? "" : dr["MasterHtml"].ToString();

                        facilitiesHtml = dr["FacilitiesHtml"] == DBNull.Value ? "" : dr["FacilitiesHtml"].ToString();

                        remarksHtml = dr["RemarksHtml"] == DBNull.Value ? "" : dr["RemarksHtml"].ToString();


                    }
                }
            }




            string templatePath = @"E:\eDoc_Template\lli.html";

            if (!File.Exists(templatePath))
                throw new Exception("HTML template not found.");

            string html = File.ReadAllText(templatePath);







            html = HtmlTemplateHelper.ReplaceHtml(html, "MasterHtml", masterHtml);

            html = HtmlTemplateHelper.ReplaceHtml(html, "FacilitiesHtml", facilitiesHtml);

            html = HtmlTemplateHelper.ReplaceHtml(html, "RemarksHtml", remarksHtml);
 

            // 3. Generate PDF
            HtmlToPdfConverter pdfConverter = new HtmlToPdfConverter();

            pdfConverter.Size = PageSize.A4;
            pdfConverter.Orientation = PageOrientation.Portrait;

            pdfConverter.Margins = new PageMargins
            {
                Top = 12,
                Bottom = 12,
                Left = 10,
                Right = 10
            };

            pdfConverter.PageFooterHtml = @"

            <div style='font-family:Arial;font-size:9px; text-align:center;width:100%;'>Page <span class='page'></span>of <span class='topage'></span></div>";


            // 4. Generate PDF bytes
            byte[] pdfBytes = pdfConverter.GeneratePdf(html.ToString());

            // 5. Return Base64 PDF
            /*
            return new
            {
                Success = true,
                FileName = "Drawdown_" + DrawdownId + ".pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            };
            */



            //var htmlToPdf = new HtmlToPdfConverter
            //{
            //    Size = PageSize.Legal,
            //    Orientation = PageOrientation.Portrait,
            //    Margins = new PageMargins { Top = 20, Bottom = 20, Left = 15, Right = 15 }
            //};



            pdfConverter.CustomWkHtmlArgs = "--enable-local-file-access";


            //var html = String.Format("<body>Hello world: {0}</body>", DateTime.Now);


            //byte[] pdfBytes = htmlToPdf.GeneratePdf(sb.ToString());

            /*
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Checklist.pdf");
            Response.BinaryWrite(pdfBytes);
            Response.End();
            */


            String folderPath = @"E:\eDoc_LLI";
            String filePath = System.IO.Path.Combine(folderPath, drawdownid + "_LLI.pdf");

            // Create folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Delete existing file
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Save PDF
            File.WriteAllBytes(filePath, pdfBytes);


            //return sb.ToString();



            //Show PDF in browser

            /*
        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "inline; filename=" + drawdown_id + "_Checklist.pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();
            */



            return new
            {
                Success = true,
                FileName = drawdownid + "_LLI.pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            };



        }

        catch (Exception ex)
        {
            // Log ex.ToString() on the server
            return new
            {
                Success = false,
                Message = "PDF generation failed:" + ex.Message
            };
        }
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GenerateLLIPdf_V3(int drawdownid)
    {
        try
        {
            String masterHtml = "";
            String facilitiesHtml = "";
            String remarksHtml = "";

            String cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            // 1. Get saved HTML from database
            using (SqlConnection con = new SqlConnection(cs))
            {
                String sql = @"
                SELECT MasterHtml, FacilitiesHtml, RemarksHtml
                FROM t_LLI_Submissions
                WHERE DrawdownId = @DrawdownId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownid;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            return new
                            {
                                Success = false,
                                Message = "Record not found."
                            };
                        }

                        masterHtml = dr["MasterHtml"] == DBNull.Value ? "" : dr["MasterHtml"].ToString();

                        facilitiesHtml = dr["FacilitiesHtml"] == DBNull.Value ? "" : dr["FacilitiesHtml"].ToString();

                        remarksHtml = dr["RemarksHtml"] == DBNull.Value ? "" : dr["RemarksHtml"].ToString();


                    }
                }
            }




            string templatePath = @"E:\eDoc_Template\lli.html";

            if (!File.Exists(templatePath))
                throw new Exception("HTML template not found.");

            string html = File.ReadAllText(templatePath);







            html = HtmlTemplateHelper.ReplaceHtml(html, "MasterHtml", masterHtml);

            html = HtmlTemplateHelper.ReplaceHtml(html, "FacilitiesHtml", facilitiesHtml);

            html = HtmlTemplateHelper.ReplaceHtml(html, "RemarksHtml", remarksHtml);


            // 3. Generate PDF
            HtmlToPdfConverter pdfConverter = new HtmlToPdfConverter();

            pdfConverter.Size = PageSize.A4;
            pdfConverter.Orientation = PageOrientation.Portrait;

            pdfConverter.Margins = new PageMargins
            {
                Top = 12,
                Bottom = 12,
                Left = 10,
                Right = 10
            };

            pdfConverter.PageFooterHtml = @"

            <div style='font-family:Arial;font-size:9px; text-align:center;width:100%;'>Page <span class='page'></span>of <span class='topage'></span></div>";


            // 4. Generate PDF bytes
            byte[] pdfBytes = pdfConverter.GeneratePdf(html.ToString());

            // 5. Return Base64 PDF
            /*
            return new
            {
                Success = true,
                FileName = "Drawdown_" + DrawdownId + ".pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            };
            */



            //var htmlToPdf = new HtmlToPdfConverter
            //{
            //    Size = PageSize.Legal,
            //    Orientation = PageOrientation.Portrait,
            //    Margins = new PageMargins { Top = 20, Bottom = 20, Left = 15, Right = 15 }
            //};



            pdfConverter.CustomWkHtmlArgs = "--enable-local-file-access";


            //var html = String.Format("<body>Hello world: {0}</body>", DateTime.Now);


            //byte[] pdfBytes = htmlToPdf.GeneratePdf(sb.ToString());

            /*
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Checklist.pdf");
            Response.BinaryWrite(pdfBytes);
            Response.End();
            */


            String folderPath = @"E:\eDoc_LLI";
            String filePath = System.IO.Path.Combine(folderPath, drawdownid + "_LLI.pdf");

            // Create folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Delete existing file
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Save PDF
            File.WriteAllBytes(filePath, pdfBytes);


            //return sb.ToString();



            //Show PDF in browser

            /*
        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "inline; filename=" + drawdown_id + "_Checklist.pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();
            */



            return new
            {
                Success = true,
                FileName = drawdownid + "_LLI.pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            };



        }

        catch (Exception ex)
        {
            // Log ex.ToString() on the server
            return new
            {
                Success = false,
                Message = "PDF generation failed:" + ex.Message
            };
        }
    }







    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static Object GetFacilities(Int32 drawdown_id)
    {
        List<Dictionary<String, Object>> result = new List<Dictionary<String, Object>>();

        String conStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            String sql = @"
        DECLARE @cols NVARCHAR(MAX);
        DECLARE @sql NVARCHAR(MAX);

        SELECT @cols = STUFF((
            SELECT ',' + QUOTENAME(
                'Facility' + CAST(FacilityNo AS VARCHAR(10))
            )
            FROM
            (
                SELECT ROW_NUMBER() OVER (ORDER BY id) AS FacilityNo
                FROM dbo.t_Sanction_Master_Details where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")
            ) A
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 1, '');

        SET @sql = '
        SELECT *
        FROM
        (
            SELECT
                ''loan_nature'' AS FieldName,
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)) AS FacilityNo,
                CAST(loan_nature AS NVARCHAR(MAX)) AS Value
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''amount'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(amount AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''validity'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(validity AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''customer_name'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(customer_name AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")
        ) AS SourceData

        PIVOT
        (
            MAX(Value)
            FOR FacilityNo IN (' + @cols + ')
        ) AS PivotTable';

        EXEC sp_executesql @sql;
        ";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Dictionary<string, object> row = new Dictionary<string, object>();

                        for (int i = 0; i < dr.FieldCount; i++)
                        {
                            row[dr.GetName(i)] = dr.IsDBNull(i) ? null : dr.GetValue(i);
                        }

                        result.Add(row);
                    }
                }
            }
        }

        return result;
    }

    [WebMethod]
    public static Object GetFacilities_V2(Int32 drawdown_id)
    {
        Dictionary<String, Object> result = new Dictionary<String, Object>();

        String conStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {


            con.Open();

            // TABLE 1: Dynamic PIVOT Query
            String sql1 = @"



        DECLARE @cols NVARCHAR(MAX);

        DECLARE @sql NVARCHAR(MAX);

        SELECT @cols = STUFF((
            SELECT ',' + QUOTENAME(
                'Facility' + CAST(FacilityNo AS VARCHAR(10))
            )
            FROM
            (
                SELECT ROW_NUMBER() OVER (ORDER BY id) AS FacilityNo
                FROM dbo.t_Sanction_Master_Details  where id in (select row_id from t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")
            ) A
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 1, '');

        SET @sql = '
        SELECT *
        FROM
        (
            SELECT
                ''loan_nature'' AS Particulars,
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY d.id) AS VARCHAR(10)) AS FacilityNo,
               CAST(l.loan_nature AS NVARCHAR(MAX)) AS Value
             FROM dbo.t_Sanction_Master_Details   d join t_LoanNature_V2 l on d.loan_nature=l.id where d.id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''amount'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(amount AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''validity'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                --CAST(validity AS NVARCHAR(MAX))
                Convert(varchar(10),validity,23)
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")


            UNION ALL

            SELECT
                ''customer_code'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(customer_id AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")


            UNION ALL

            SELECT
                ''customer_name'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(customer_name AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

          


            UNION ALL

            SELECT
                ''drawdown_asked_for'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
               ''''
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''parent_code'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY d.id) AS VARCHAR(10)),
           CAST(parent_code AS NVARCHAR(MAX))
             FROM dbo.t_Sanction_Master_Details d join t_LoanNature_V2 l on d.loan_nature=l.id where d.id  in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")


            UNION ALL

            SELECT
                ''child_code'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY d.id) AS VARCHAR(10)),
               CAST(child_code AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details d join t_LoanNature_V2 l on d.loan_nature=l.id  where d.id in (select row_id from   t_Drawdown_RowIDs  where drawdown_id=" + drawdown_id + @")

            UNION ALL

            SELECT
                ''limit_reference'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY d.id) AS VARCHAR(10)),
                CAST(customer_id AS NVARCHAR(MAX))+''.000''+CAST(parent_code AS NVARCHAR(MAX))+''.01''
           FROM dbo.t_Sanction_Master_Details d join t_LoanNature_V2 l on d.loan_nature=l.id where d.id  in (select row_id from   t_Drawdown_RowIDs   where drawdown_id=" + drawdown_id + @")

           UNION ALL

            SELECT
                ''proposal_type'',
                ''Facility'' + CAST(ROW_NUMBER() OVER (ORDER BY id) AS VARCHAR(10)),
                CAST(proposal_type AS NVARCHAR(MAX))
            FROM dbo.t_Sanction_Master_Details  where id in (select row_id from   t_Drawdown_RowIDs   where drawdown_id=" + drawdown_id + @")

          

        ) AS SourceData

        PIVOT
        (
            MAX(Value)
            FOR FacilityNo IN (' + @cols + ')
        ) AS PivotTable  ORDER BY
    CASE Particulars
        WHEN ''loan_nature'' THEN 4
        WHEN ''amount'' THEN 2
        WHEN ''validity'' THEN 3
        WHEN ''customer_code'' THEN 1
        WHEN ''customer_name'' THEN 2
        WHEN ''child_code'' THEN 6
        WHEN ''parent_code'' THEN 7

        ELSE 8
    END;';

        EXEC sp_executesql @sql;


        ";

            result.Add("Facilities", GetTableData(con, sql1));


            // TABLE 2: Normal query
            String sql2 = @"

            SELECT convert(varchar(10),getdate(),23) ""Date"",edoc_id,	edoc_refno,	branch_name ""Booking Branch"",	sanction_reference,convert(varchar(100),	sanction_date,23) sanction_date,sanction_approval_authority,
			'' proposal_date,'' drawdown_ref_date
            FROM dbo.t_Sanction_Master m
			join
				[dbo].[t_BranchInfo] b

				on
					m.booking_branch=b.[branch_code]
            WHERE edoc_id in (select sanction_id from  t_Drawdown_SanctionIDs  where drawdown_id =" + drawdown_id + @")";

            result.Add("Master", GetTableData(con, sql2));


            // TABLE 3: Normal query
            String sql3 = @"
            --SELECT top 10 *
            --FROM dbo.t_Group where mother_com_cus_code!=''


            select  [drawdown_id] checklist_id, cus_ids, cus_names from [dbo].[v_drawdown_cus_details] where drawdown_id=" + drawdown_id + @"


        ";

            result.Add("Group", GetTableData(con, sql3));
        }

        return result;


    }




    private static List<Dictionary<string, object>> GetTableData(SqlConnection con, string sql)
    {
        List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Dictionary<string, object> row =
                        new Dictionary<string, object>();

                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        row[dr.GetName(i)] =
                            dr.IsDBNull(i) ? null : dr.GetValue(i);
                    }

                    result.Add(row);
                }
            }
        }

        return result;
    }

    [WebMethod]
    public static Object GetFacilities_V3(Int32 drawdown_id)
    {
        Dictionary<String, Object> result =
            new Dictionary<String, Object>();

        String conStr = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            using (SqlCommand cmd = new SqlCommand(
                "SP_GetFacilities_For_LLI_V2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value =
                    drawdown_id;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    // TABLE 1: Facilities
                    result.Add("Facilities", GetTableData(dr));

                    // TABLE 2: Master
                    if (dr.NextResult())
                        result.Add("Master", GetTableData(dr));
                    else
                        result.Add("Master",
                            new List<Dictionary<string, object>>());

                    // TABLE 3: Group
                    if (dr.NextResult())
                        result.Add("Group", GetTableData(dr));
                    else
                        result.Add("Group",
                            new List<Dictionary<string, object>>());
                }
            }
        }

        return result;
    }


    private static List<Dictionary<string, object>> GetTableData(
    SqlDataReader dr)
    {
        List<Dictionary<string, object>> result =
            new List<Dictionary<string, object>>();

        while (dr.Read())
        {
            Dictionary<string, object> row =
                new Dictionary<string, object>();

            for (int i = 0; i < dr.FieldCount; i++)
            {
                row[dr.GetName(i)] =
                    dr.IsDBNull(i) ? null : dr.GetValue(i);
            }

            result.Add(row);
        }

        return result;
    }

}