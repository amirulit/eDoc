using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

using NReco.PdfGenerator;
using System.Text;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ChecklistGeneration
/// </summary>
public class ChecklistGeneration
{


    public String drawdown_id { get; set; }
    public DataTable TableData { get; set; }

    //public DataTable TableData_Basic;
    //public DataTable TableData_Charge;
    //public DataTable TableData_Liability;
    //public DataTable TableData_Loan;
    //public DataTable TableData_Mortgage;
    //public DataTable TableData_Other;
    //public DataTable TableData_Syndication;
    //public DataTable TableData_Undertaking;

    public DataTable TableData_GENERAL { get; set; }
    public DataTable TableData_MORTGAGE { get; set; }
    public DataTable TableData_LIABILITY { get; set; }
    public DataTable TableData_HYPOTHECATION { get; set; }
    public DataTable TableData_PLEDGE { get; set; }
    public DataTable TableData_ASSIGNMENT { get; set; }
    public DataTable TableData_LIEN { get; set; }
    public DataTable TableData_SET { get; set; }
    public DataTable TableData_CHARGE { get; set; }
    public DataTable TableData_SYNDICATION { get; set; }
    public DataTable TableData_INSURANCE { get; set; }
    public DataTable TableData_UNDERTAKING { get; set; }
    public DataTable TableData_LETTER { get; set; }
    public DataTable TableData_IDBP { get; set; }
    public DataTable TableData_OTHER { get; set; }

    public DataTable TableData_Exception { get; set; }

    public DataTable TableData_AnyOtherDocument { get; set; }

    public DataTable TableData_Confirmation { get; set; }


    public DataTable TableData_SanctionAdvices { get; set; }
    public DataTable TableData_Customers { get; set; }
    public DataTable TableData_Facilities { get; set; }
    public DataTable TableData_Securities { get; set; }

    public DataTable TableData_Drawdown_Info { get; set; }
    public DataTable TableData_Sanction_Master { get; set; }
    public DataTable TableData_Sanction_Detail { get; set; }


    public DataTable TableData_Details { get; set; }


    public String Checklist_File_Type { get; set; }

    public Int32 Status { get; set; }

    public String EdocRefNo { get; set; }

    protected string DocumentTableHtml { get; set; }

    public String[] TabsName { get; set; }
    public String[] DocType { get; set; }
    public String[] DocSerial { get; set; }

    public String Admin { get; set; }

	public ChecklistGeneration()
	{
        TabsName = ("Basic Documents~Charge Documents~Liability Takeover~Loan Documents~Mortgage Document~Other Documents~Syndication/Pledge Doc.~Undertaking").Split('~');
        DocType = ("Basic~Charge~Liability~Loan~Mortgage~Other~Syndication~Undertaking").Split('~');

        TabsName = ("GENERAL DOCUMENTS~MORTGAGE OF PROPERTIES~LIABILITY TAKE OVER FROM OTHER BANKS~HYPOTHECATION OF STOCK/ MACHINERY & EQUIPMENT/ RECEIVABLES~PLEDGE OF SHARES~ASSIGNMENT~LIEN~SET-OFF~CHARGE WITH RJSC~SYNDICATION~INSURANCE POLICY~UNDERTAKING~LETTER OF GUARANTEE~IDBP/ FDBP~OTHER DOCUMENTS").Split('~');
        DocType = ("GENERAL~MORTGAGE~LIABILITY~HYPOTHECATION~PLEDGE~ASSIGNMENT~LIEN~SET~CHARGE~SYNDICATION~INSURANCE~UNDERTAKING~LETTER~IDBP~OTHER").Split('~');
        DocSerial = ("A~B~C~D~E~F~G~H~I~J~K~L~M~N~O").Split('~'); ;


	}
    private void BuildDocumentTable()
    {
        StringBuilder sb = new StringBuilder();

        // Document section names
        String[] tabsName =
    {
        "GENERAL DOCUMENTS",
        "MORTGAGE OF PROPERTIES",
        "LIABILITY TAKE OVER FROM OTHER BANKS",
        "HYPOTHECATION OF STOCK/ MACHINERY & EQUIPMENT/ RECEIVABLES",
        "PLEDGE OF SHARES",
        "ASSIGNMENT",
        "LIEN",
        "SET-OFF",
        "CHARGE WITH RJSC",
        "SYNDICATION",
        "INSURANCE POLICY",
        "UNDERTAKING",
        "LETTER OF GUARANTEE",
        "IDBP/ FDBP",
        "OTHER DOCUMENTS"
    };

        // Document type
        String[] docType =
    {
        "GENERAL",
        "MORTGAGE",
        "LIABILITY",
        "HYPOTHECATION",
        "PLEDGE",
        "ASSIGNMENT",
        "LIEN",
        "SET",
        "CHARGE",
        "SYNDICATION",
        "INSURANCE",
        "UNDERTAKING",
        "LETTER",
        "IDBP",
        "OTHER"
    };

        // Serial
        String[] docSerial =
    {
        "A", "B", "C", "D", "E",
        "F", "G", "H", "I", "J",
        "K", "L", "M", "N", "O"
    };

        // Map DocType -> DataTable
        Dictionary<string, DataTable> tables =
            new Dictionary<string, DataTable>(StringComparer.OrdinalIgnoreCase)
    {
        { "GENERAL", TableData_GENERAL },
        { "MORTGAGE", TableData_MORTGAGE },
        { "LIABILITY", TableData_LIABILITY },
        { "HYPOTHECATION", TableData_HYPOTHECATION },
        { "PLEDGE", TableData_PLEDGE },
        { "ASSIGNMENT", TableData_ASSIGNMENT },
        { "LIEN", TableData_LIEN },
        { "SET", TableData_SET },
        { "CHARGE", TableData_CHARGE },
        { "SYNDICATION", TableData_SYNDICATION },
        { "INSURANCE", TableData_INSURANCE },
        { "UNDERTAKING", TableData_UNDERTAKING },
        { "LETTER", TableData_LETTER },
        { "IDBP", TableData_IDBP },
        { "OTHER", TableData_OTHER }
    };


        sb.Append(@"
<style>

 table {
        width: 100%;
        border-collapse: collapse;
    }

    th, td {
        border: 1px solid black;
        padding: 5px;
    }

    thead {
        display: table-header-group;
    }


 thead {
        display: table-header-group;
    }

   th,
  td {
        border: 1px solid black;

font-family:Cambria
    }

 .my-table
        {
            border-top: 1px solid #ddd !important;
        }

    
        .my-table th, .my-table td
        {
            border: 1px solid #ddd !important;
        }

.no-border {
    border: none;
    border-collapse: collapse;
}

.no-border th,
.no-border td {
    border: none !important;
}
</style>
");

        // Table opening

        //String CustomerName = TableData_Customer.Rows[0]["cus_name"].ToString();

        //String CustomerName = "Test";


        sb.AppendLine("<table class='no-border' style='width:100%;'>");
        sb.AppendLine("<tr><th style='text-align:center;font-size:18px;'>Mercantile Bank PLC</th></tr>");
        sb.AppendLine("<tr><th style='text-align:center;font-size:14px;'>Credit Administration Division</th></tr>");
        sb.AppendLine("<tr><th style='text-align:center;font-size:14px;'>Booking Branch : " + TableData_Sanction_Master.Rows[0]["branch_name"] + @"</th></tr>");
        sb.AppendLine("</table>");

        sb.AppendLine("<br/>");

        /*
        sb.AppendLine("<table class='table table-condensed my-table' style='width:100%;'>");

        sb.AppendLine("<thead>");
        sb.AppendLine("<tr>");
        sb.AppendLine("<th colspan='4' style='text-align:center;background-color:#D9EAF7;'>");
        sb.AppendLine("SANCTION INFORMATION");
        sb.AppendLine("</th>");
        sb.AppendLine("</tr>");
        sb.AppendLine("</thead>");

        sb.AppendLine("<tbody>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<th style='width:20%;'>Sanction ID</th>");
        sb.AppendLine("<td style='width:30%;'>" +TableData_Sanction_Master.Rows[0]["id"]  + "</td>");
        sb.AppendLine("<th style='width:20%;'>Reference No.</th>");
        sb.AppendLine("<td style='width:30%;'>" +TableData_Sanction_Master.Rows[0]["sanction_reference"]  + "</td>");
        sb.AppendLine("</tr>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<th>Sanction Segment</th>");
        sb.AppendLine("<td>" +TableData_Sanction_Master.Rows[0]["sanction_segment"]  + "</td>");
        sb.AppendLine("<th>Approval Authority</th>");
        sb.AppendLine("<td>" +TableData_Sanction_Master.Rows[0]["sanction_approval_authority"]  + "</td>");
        sb.AppendLine("</tr>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<th>Sanction Date</th>");
        sb.AppendLine("<td colspan='3'>" + TableData_Sanction_Master.Rows[0]["sanction_date"] + "</td>");
        sb.AppendLine("</tr>");

        sb.AppendLine("</tbody>");
        sb.AppendLine("</table>");
        */
        /*
        sb.AppendLine("<table class='table table-condensed my-table' style='width:100%;'>");

        sb.AppendLine("<tr>");

        sb.AppendLine("<td><b>Sanction ID:</b> " + TableData_Sanction_Master.Rows[0]["id"] + "</td>");

        sb.AppendLine("<td><b>Reference No:</b> " + TableData_Sanction_Master.Rows[0]["sanction_reference"] + "</td>");

        sb.AppendLine("<td><b>Segment:</b> " + TableData_Sanction_Master.Rows[0]["sanction_segment"] + "</td>");

        sb.AppendLine("<td><b>Approval Authority:</b> " + TableData_Sanction_Master.Rows[0]["sanction_approval_authority"] + "</td>");

        sb.AppendLine("<td><b>Sanction Date:</b> " + TableData_Sanction_Master.Rows[0]["sanction_date"] + "</td>");

        sb.AppendLine("</tr>");

        sb.AppendLine("</table>"); 
        */

        sb.AppendLine("<table class='table table-condensed my-table' style='width:100%;'>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<td colspan='2'>Loan Documentation Checklist</td>");
        sb.AppendLine("</tr>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<td>CFR " + EdocRefNo + "</td>");
        sb.AppendLine("<td style='text-align:right;'>" + System.DateTime.Now.ToString("MMM dd, yyyy") + "</td>");
        sb.AppendLine("</tr>");

        sb.AppendLine("</table>");

        sb.AppendLine("<br/>");

        sb.AppendLine("<table class='table table-condensed my-table' style='width:100%;'>");

        // Header row
        sb.AppendLine("<tr style='border-bottom:1px solid #000;'>");

        sb.AppendLine("<th>Sanction ID</th>");
        sb.AppendLine("<th>Reference No.</th>");
        sb.AppendLine("<th>Segment</th>");
        sb.AppendLine("<th>Approval Authority</th>");
        sb.AppendLine("<th>Sanction Date</th>");

        sb.AppendLine("</tr>");

        // Data row
        sb.AppendLine("<tr>");

        sb.AppendLine("<td>" + TableData_Sanction_Master.Rows[0]["id"] + "</td>");
        sb.AppendLine("<td>" + TableData_Sanction_Master.Rows[0]["sanction_reference"] + "</td>");
        sb.AppendLine("<td>" + TableData_Sanction_Master.Rows[0]["sanction_segment"] + "</td>");
        sb.AppendLine("<td>" + TableData_Sanction_Master.Rows[0]["sanction_approval_authority"] + "</td>");
        sb.AppendLine("<td>" + TableData_Sanction_Master.Rows[0]["sanction_date"] + "</td>");

        sb.AppendLine("</tr>");

        sb.AppendLine("</table>");
        sb.AppendLine("<br/>");



        sb.AppendLine("<table class='table table-condensed my-table' style='width:100%;'>");

        // Table Header
        sb.AppendLine("<thead>");

        //sb.AppendLine("<tr>");
        //sb.AppendLine("<th colspan='5' style='text-align:center;background-color:#D9EAF7;'>");
        //sb.AppendLine("SANCTION DETAILS");
        //sb.AppendLine("</th>");
        //sb.AppendLine("</tr>");

        sb.AppendLine("<tr>");
        sb.AppendLine("<th style='width:8%;'>SL#</th>");
        sb.AppendLine("<th style='width:32%;'>Customer Name</th>");
        sb.AppendLine("<th style='width:25%;'>Loan Nature</th>");
        sb.AppendLine("<th style='width:20%;text-align:right;'>Amount</th>");
        sb.AppendLine("<th style='width:15%;'>Validity</th>");
        sb.AppendLine("</tr>");

        sb.AppendLine("</thead>");

        // Table Body
        sb.AppendLine("<tbody>");

        int serial = 1;

        foreach (DataRow row in TableData_Sanction_Detail.Rows)
        {
            String customerName = Convert.ToString(row["customer_name"]);
            String loanNature = Convert.ToString(row["loan_nature"]);

            String amount = row["amount"] == DBNull.Value ? "" : Convert.ToDecimal(row["amount"]).ToString("N2");

            String validity = Convert.ToString(row["validity"]);

            sb.AppendLine("<tr>");

            sb.AppendLine("<td style='text-align:center;'>" + serial + "</td>");

            sb.AppendLine("<td>" + System.Web.HttpUtility.HtmlEncode(customerName) + "</td>");

            sb.AppendLine("<td>" + System.Web.HttpUtility.HtmlEncode(loanNature) + "</td>");

            sb.AppendLine("<td style='text-align:right;'>" + amount + "</td>");

            sb.AppendLine("<td>" + System.Web.HttpUtility.HtmlEncode(validity) + "</td>");

            sb.AppendLine("</tr>");

            serial++;
        }

        if (TableData_Sanction_Detail.Rows.Count == 0)
        {
            sb.AppendLine("<tr>");
            sb.AppendLine("<td colspan='5' style='text-align:center;'>No Details Found</td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</tbody>");

        sb.AppendLine("</table>");

        sb.AppendLine("<br/>");

        sb.AppendLine("<table class='table table-condensed my-table'>");

        // Header
        sb.AppendLine("<thead>");
        sb.AppendLine("<tr>");
        sb.AppendLine("<th>SL#</th>");
        sb.AppendLine("<th>Name</th>");
        sb.AppendLine("<th style='width:35px; height:100px; text-align:center;'>");

        sb.AppendLine("<svg width='35' height='100' xmlns='http://www.w3.org/2000/svg'>");
        sb.AppendLine("<text x='-50' y='23' transform='rotate(-90)' font-size='12'>Required ?</text>");
        sb.AppendLine("</svg>");

        sb.AppendLine("</th>");
        sb.AppendLine("<th>Status</th>");
        sb.AppendLine("<th>Document</th>");
        sb.AppendLine("<th>Remarks</th>");
        sb.AppendLine("<th>Expiry</th>");
        sb.AppendLine("<th>Others</th>");
        sb.AppendLine("</tr>");
        sb.AppendLine("</thead>");

        sb.AppendLine("<tbody>");


        // Sections
        for (int i = 0; i < docType.Length; i++)
        {
            DataTable tableData;

            if (!tables.TryGetValue(docType[i], out tableData))
                continue;

            if (tableData == null || tableData.Rows.Count == 0)
                continue;


            // Section header
            sb.AppendLine("<tr>");

            sb.AppendFormat(
                "<td><h3>{0}.</h3></td>",
                HttpUtility.HtmlEncode(docSerial[i])
            );

            sb.AppendFormat(
                "<td colspan='6'><h3>{0}</h3></td>",
                HttpUtility.HtmlEncode(tabsName[i])
            );

            sb.AppendLine("</tr>");


            //Documents
            foreach (DataRow row in tableData.Rows)
            {
                String pk = Convert.ToString(row["primary_key"]);
                String sl = Convert.ToString(row["Sl"]);
                String name = Convert.ToString(row["name"]);
                String required = Convert.ToString(row["required"]);


                if (required == "Y")
                    required = "Yes";

                if (required == "N")
                    required = "No";

                String status = Convert.ToString(row["status"]);


                if (required == "N")
                    status = "N/A";

                if (status == "Part")
                    status = "Not Obtained";

                String documents = Convert.ToString(row["file_name"]);


                if (documents == "" || documents == null)
                    documents = "";
                else
                    documents = "View";

                String remarks = Convert.ToString(row["remarks"]);
                String expiry = Convert.ToString(row["expiry"]);
                //String others = "";//Convert.ToString(row["reason"]);

                String others = "";

                DataRow[] matchedRows = TableData_Details.Select("PKNo = " + pk);

                if (matchedRows.Length > 0)
                {
                    others = Convert.ToString(matchedRows[0]["HTMLData"]);
                }


                sb.AppendLine("<tr>");

                sb.AppendFormat("<td>{0}</td>",
                    HttpUtility.HtmlEncode(sl)
                );

                sb.AppendFormat(
                    "<td style='width:33%;'>{0}</td>",
                    HttpUtility.HtmlEncode(name)
                );

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(required)
                );

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(status)
                );

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(documents)
                );

                sb.AppendFormat(
                   "<td>{0}</td>",
                   HttpUtility.HtmlEncode(remarks)
               );

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(expiry)
                );
                sb.AppendFormat(
                   "<td>{0}</td>",
                    //HttpUtility.HtmlEncode(others)
                   others
               );



                sb.AppendLine("</tr>");



            }
        }


        sb.AppendLine("</tbody>");
        sb.AppendLine("</table>");




        sb.AppendLine("<b>Any other document(s) requierd as per sanction but not incorporaetd in the checklist:</b>");

        if (TableData_AnyOtherDocument.Rows.Count == 0)
        {
            //sb.AppendLine("<table class='table table-condensed my-table'><tr><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>");
        }
        else
        {

            sb.AppendLine("<table  class='table table-condensed my-table'>");



            foreach (DataRow row in TableData_AnyOtherDocument.Rows)
            {

                String sl = Convert.ToString(row["doc_sl"]);
                String name = Convert.ToString(row["doc_name"]);
                String status = Convert.ToString(row["status"]);
                String reason = Convert.ToString(row["details"]);
                //String remarks = Convert.ToString(row["remarks"]);


                sb.AppendLine("<tr>");

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(sl)
                );

                sb.AppendFormat(
                    "<td style='width:33%;'>{0}</td>",
                    HttpUtility.HtmlEncode(name)
                );



                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(status)
                );

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(reason)
                );

                sb.AppendLine("<td></td>");

                sb.AppendLine("<td></td>");

                sb.AppendLine("</tr>");
            }
        }

        sb.AppendLine("</table>");

        sb.AppendLine("</br>");

        sb.AppendLine("<table  class='table table-condensed my-table'>");

        sb.AppendLine("<tr><td colspan='4'><h3>Confirmation</h3></td></tr>");

        sb.AppendLine("<tr><td><b>SL</b></td><td><b>Question</b></td><td><b>Reply(Yes/No)</b></td><td><b>Reasons</b></td></tr>");


        foreach (DataRow row in TableData_Confirmation.Rows)
        {

            String id = Convert.ToString(row["id"]);
            String question = Convert.ToString(row["question"]);
            String reply = Convert.ToString(row["reply"]);
            String reason = Convert.ToString(row["reason"]);

            if (reply == "Y")
                reply = "Yes";
            else
                reply = "No";

            sb.AppendLine("<tr>");

            sb.AppendFormat(
                "<td>{0}</td>",
                HttpUtility.HtmlEncode(id)
            );

            sb.AppendFormat(
                "<td style='width:33%;'>{0}</td>",
                HttpUtility.HtmlEncode(question)
            );



            sb.AppendFormat(
                "<td>{0}</td>",
                HttpUtility.HtmlEncode(reply)
            );



            sb.AppendFormat(
                "<td>{0}</td>",
                HttpUtility.HtmlEncode(reason)
            );



            sb.AppendLine("</tr>");
        }


        sb.AppendLine("</table>");

        sb.AppendLine("<b>We have verified the above securities and confirm the accuracy of information contained hereabove. The requierd document securities are in place are enforcable subject to the exceptions mention below :</b>");

        sb.AppendLine("<table class='table table-condensed my-table'><tr><td colspan='4'><h3>Exceptions of sanction terms, in respect of document, security,  and covenants/conditions if any</h3></td></tr>");
        sb.AppendLine("<tr><td><b>Sl. No</b></td><td><b>Particulars of Exception</b></td><td><b>Reason</b></td><td><b>Expected of Completion/Regularaization</b></td></tr>");

        if (TableData_Exception.Rows.Count >= 1)
        {

            foreach (DataRow row in TableData_Exception.Rows)
            {


                String id = Convert.ToString(row["doc_sl"]);
                String doc_name = Convert.ToString(row["doc_name"]);
                String details = Convert.ToString(row["details"]);
                String deadline = Convert.ToString(row["deadline"]);


                sb.AppendLine("<tr>");

                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(id)
                );

                sb.AppendFormat(
                    "<td style='width:33%;'>{0}</td>",
                    HttpUtility.HtmlEncode(doc_name)
                );



                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(details)
                );



                sb.AppendFormat(
                    "<td>{0}</td>",
                    HttpUtility.HtmlEncode(deadline)
                );

                sb.AppendLine("</tr>");


            }
        }

        sb.AppendLine("</table>");


        sb.AppendLine("<br/>");


        List<SignatureInfo> files = new List<SignatureInfo>
{
    new SignatureInfo
    {
        FileName = "20060630001_Scan_0002.jpg.jpg",
        Name = "MD.SAZZADUR RAHMAN",
        Designation = "PO",
        Role = "DM-CAD"
    },

    new SignatureInfo
    {
        FileName = "20070610002_Scan_0001.jpg.jpg",
        Name = "KALI PADA MOHANTA",
        Designation = "AVP",
        Role = "Unit-Head CAD"
    }
};

        if (Checklist_File_Type == "Decentralized")
        {

            files = new List<SignatureInfo>();

            files.Add(new SignatureInfo
            {
                FileName = "20100816035_Signature Khurshed.jpg.jpg",
                Name = "Khurshed",
                Designation = "EO",
                Role = "RM-Branch"
            });

            files.Add(new SignatureInfo
            {
                FileName = "20130331001_Sig_Misbah.jpg.jpg",
                Name = "Misbah",
                Designation = "FAVP",
                Role = "Credit Incharge"
            });

            files.Add(new SignatureInfo
            {
                FileName = "20150406003_Sig_Pallab.jpg.jpg",
                Name = "Pallab",
                Designation = "AVP",
                Role = "Head Of Branch"
            });




            files.Add(new SignatureInfo
            {
                FileName = "20060630001_Scan_0002.jpg.jpg",
                Name = "MD.SAZZADUR RAHMAN",
                Designation = "PO",
                Role = "DM-CAD"
            });

            files.Add(new SignatureInfo
            {
                FileName = "20070610002_Scan_0001.jpg.jpg",
                Name = "KALI PADA MOHANTA",
                Designation = "AVP",
                Role = "Unit-Head CAD"
            });



        }



        //If approved
        if (Status == 36)
        {



        }

        /*OLD Code*/
        /*
         
        
 sb.AppendLine("<table><tbody><tr>");




for (int i = 0; i < files.Length; i++)
{
    sb.AppendLine(@"
        <td>
            
            <img  width=""100"" height=""80"" src=""file:///E:/SOD_Signature/" + files[i] + @"/>

            ""<br/>"+"Name"+@"<br/>""

            ""<br/>" + "Designation" + @"<br/>""

        </td>");

    if ((i + 1) % 4 == 0 && i + 1 < files.Length)
    {
        sb.AppendLine("</tr><tr>");
    }
}

sb.AppendLine("</tr></tbody></table>");

    
        */

        sb.AppendLine(@"<table style='width:100%; border-collapse:collapse;'><tbody><tr>");

        for (int i = 0; i < files.Count; i++)
        {
            string imagePath = "file:///E:/SOD_Signature/" + files[i].FileName;

            sb.AppendLine(String.Format(@"
        <td style='width:25%; text-align:center; vertical-align:top; padding:10px;'>
            <img src='{0}' width='100' height='80' />
            <br/>
            <strong>{1}</strong>
            <br/>
            {2}
            <br/>
            {3}
        </td>",
                imagePath,
                files[i].Name,
                files[i].Designation,
                files[i].Role
            ));

            if ((i + 1) % 3 == 0 && i + 1 < files.Count)
            {
                sb.AppendLine("</tr><tr>");
            }
        }

        sb.AppendLine("</tr></tbody></table>");




        /*For Base64 images*/

        /*
        string imagePath = @"E:\SOD_Signature\" + files[i];

byte[] imageBytes = File.ReadAllBytes(imagePath);
string base64 = Convert.ToBase64String(imageBytes);

string imageSrc = "data:image/jpeg;base64," + base64;

sb.AppendLine(String.Format(@"
<td style='width:25%; text-align:center; vertical-align:top;'>
   <img src='{0}' width='100' height='80' />
   <br />
   Name
   <br />
   Designation
</td>", imageSrc));

        if ((i + 1) % 4 == 0 && i + 1 < files.Length)
        {
            sb.AppendLine("</tr><tr>");
        }
             
        */








        /*
        var converter = new NReco.PdfGenerator.HtmlToPdfConverter();
        byte[] pdf = converter.GeneratePdf(sb.ToString());
        */




        var htmlToPdf = new HtmlToPdfConverter
        {
            Size = PageSize.A4,
            Orientation = PageOrientation.Portrait,
            Margins = new PageMargins { Top = 20, Bottom = 20, Left = 15, Right = 15 }
        };



        htmlToPdf.CustomWkHtmlArgs = "--enable-local-file-access";


        //var html = String.Format("<body>Hello world: {0}</body>", DateTime.Now);


        byte[] pdfBytes = htmlToPdf.GeneratePdf(sb.ToString());

        /*
        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=Checklist.pdf");
        Response.BinaryWrite(pdfBytes);
        Response.End();
        */


        String folderPath = @"E:\eDoc_Checklist";

        String filePath = Path.Combine(folderPath, "Checklist_" + drawdown_id + ".pdf");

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



    }

    protected void LoadCheckList()
    {
        //drawdown_id = Request.QueryString[0].ToString();

        //Int32 cus_auto_id = Convert.ToInt32(Request.QueryString[1].ToString());
        //String c_type = Request.QueryString[2].ToString().Split('-')[0];

        //String cus_id = Request.QueryString[3].ToString();


        SqlConnection con = new SqlConnection(@"Data Source=HO-IT-101;Initial Catalog=db_CAD;User ID=sa;Password=Mbl@1234;Integrated Security=False;MultipleActiveResultSets=True;");
        SqlCommand cmd = con.CreateCommand();
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.CommandText = "usp_Checklist_View";
        cmd.Connection = con;


        /*
        SqlParameter[] parameters = 
                    {
                        
                         new SqlParameter("@primary_cus_id","100052469")
                        ,new SqlParameter("@drawdown_id", 1)

                        ,new SqlParameter("@Search_CUS","PVT")
                        ,new SqlParameter("@Search_LOAN", "OD,CC,EMFS,HBL,HP,SF")
                        ,new SqlParameter("@Search_COLL", "FI,PG,CG,TR,Assignment")

                    };
        */

        SqlParameter[] parameters = 
                    {
                        new SqlParameter("@drawdown_id", drawdown_id)
                    };


        cmd.Parameters.AddRange(parameters);

        cmd.CommandTimeout = 0;

        //con.Open();

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet Ds = new DataSet();
        try
        {
            da.Fill(Ds);

            //if (Ds.Tables[0].Rows.Count > 0)
            //{

            //TableData_Basic = Ds.Tables[0];
            //TableData_Charge = Ds.Tables[1];
            //TableData_Liability = Ds.Tables[2];
            //TableData_Loan = Ds.Tables[3];
            //TableData_Mortgage = Ds.Tables[4];
            //TableData_Other = Ds.Tables[5];
            //TableData_Syndication = Ds.Tables[6];
            //TableData_Undertaking = Ds.Tables[7];

            /*
             GENERAL DOCUMENTS
MORTGAGE OF PROPERTIES
LIABILITY TAKE OVER FROM OTHER BANKS
HYPOTHECATION OF STOCK/ MACHINERY & EQUIPMENT/ RECEIVABLES
PLEDGE OF SHARES
ASSIGNMENT
LIEN
SET-OFF
CHARGE WITH RJSC
SYNDICATION
INSURANCE POLICY
UNDERTAKING
LETTER OF GUARANTEE
IDBP/ FDBP
OTHER DOCUMENTS
             
             */

            TableData_GENERAL = Ds.Tables[0];
            TableData_MORTGAGE = Ds.Tables[1];
            TableData_LIABILITY = Ds.Tables[2];
            TableData_HYPOTHECATION = Ds.Tables[3];
            TableData_PLEDGE = Ds.Tables[4];
            TableData_ASSIGNMENT = Ds.Tables[5];
            TableData_LIEN = Ds.Tables[6];
            TableData_SET = Ds.Tables[7];
            TableData_CHARGE = Ds.Tables[8];
            TableData_SYNDICATION = Ds.Tables[9];
            TableData_INSURANCE = Ds.Tables[10];
            TableData_UNDERTAKING = Ds.Tables[11];
            TableData_LETTER = Ds.Tables[12];
            TableData_IDBP = Ds.Tables[13];
            TableData_OTHER = Ds.Tables[14];



            TableData_Exception = Ds.Tables[15];
            TableData_AnyOtherDocument = Ds.Tables[16];
            TableData_Confirmation = Ds.Tables[17];

            TableData_SanctionAdvices = Ds.Tables[18];
            TableData_Customers = Ds.Tables[19];
            TableData_Facilities = Ds.Tables[20];
            TableData_Securities = Ds.Tables[21];

            TableData_Drawdown_Info = Ds.Tables[22];

            TableData_Sanction_Master = Ds.Tables[23];

            EdocRefNo = TableData_Sanction_Master.Rows[0]["edoc_refno"].ToString();




            TableData_Sanction_Detail = Ds.Tables[24];

            TableData_Details = Ds.Tables[25];


            //GridView1.DataSource = TableData_Details;
            //GridView1.DataBind();


            Checklist_File_Type = TableData_Drawdown_Info.Rows[0]["cad_operation_mode"].ToString();


            Status = Convert.ToInt32(TableData_Drawdown_Info.Rows[0]["cad_operation_mode"].ToString());



            //GridView1.DataSource = Ds.Tables[18];
            //GridView1.DataBind();


            //GridView1.DataSource = Ds.Tables[0];
            //GridView1.DataBind();

            //}
            //else
            //{
            //Label0.Text = "No Data Found as a Account Holder";
            //}

        }
        catch (Exception ex)
        {
            //lblError.Text = ex.Message;
        }
    }



    public class SignatureInfo
    {
        public string FileName { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Role { get; set; }
    }
}