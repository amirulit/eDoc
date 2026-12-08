using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Services;
using System.Web.Script.Services;
 
using System.IO;
using Newtonsoft.Json.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Web.Script.Serialization;

public partial class LLI_Listing : System.Web.UI.Page
{
    public DataTable TableData;


    public Int32 Role { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {

        Role = Convert.ToInt32(Session["Role"].ToString());


        TableData = Listing();
    }

    public class DropdownItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Division { get; set; }
    }

    public class EmployeeEditResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public string RoleId { get; set; }
        public string BranchId { get; set; }

        public List<DropdownItem> Roles { get; set; }
        public List<DropdownItem> Branches { get; set; }
    }

    public class UpdateResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
    [System.Web.Services.WebMethod]
    public static EmployeeEditResponse GetEmployeeEditData(string id)
    {
        EmployeeEditResponse result = new EmployeeEditResponse();

        result.Roles = new List<DropdownItem>();
        result.Branches = new List<DropdownItem>();

        try
        {
            string cs = ConfigurationManager
                .ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Get current employee role and branch
                string query = @"SELECT role, branchcode
                             FROM t_User
                             WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            result.Success = false;
                            result.Message = "Employee not found";
                            return result;
                        }

                        result.RoleId = dr["role"].ToString();
                        result.BranchId = dr["branchcode"].ToString();
                    }
                }

                // Get roles
                query = @"SELECT RoleID, RoleName, Division
          FROM t_Role
          ORDER BY Division, RoleName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Roles.Add(new DropdownItem
                        {
                            Id = dr["RoleID"].ToString(),
                            Name = dr["RoleName"].ToString(),
                            Division = dr["Division"].ToString()
                        });
                    }
                }

                // Get branches
                query = @"SELECT branch_code, branch_name
                      FROM t_BranchInfo
                      ORDER BY branch_name  asc";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Branches.Add(new DropdownItem
                        {
                            Id = dr["branch_code"].ToString(),
                            Name = dr["branch_name"].ToString()
                        });
                    }
                }
            }

            result.Success = true;
            result.Message = "Success";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = "Unable to load data:" + ex.Message;
        }

        return result;
    }

    [System.Web.Services.WebMethod]
    public static UpdateResponse UpdateEmployee(
        string id,
        string roleId,
        string branchId)
    {
        UpdateResponse result = new UpdateResponse();

        try
        {
            string cs = ConfigurationManager
                .ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                UPDATE t_user
                SET role = @roleId,
                    branchcode = @branchId
                WHERE id = @id
/*
                AND EXISTS (
                    SELECT 1 FROM RoleMaster
                    WHERE role_id = @roleId
                )
                AND EXISTS (
                    SELECT 1 FROM BranchMaster
                    WHERE branch_code = @branchId
                )

*/";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@roleId", roleId);
                    cmd.Parameters.AddWithValue("@branchId", branchId);

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    result.Success = rows > 0;
                    result.Message = rows > 0
                        ? "Updated successfully"
                        : "Employee not found or invalid selection";
                }
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = "Error updating employee";
        }

        return result;
    }

    public class SSCFileInfo
    {
        public int DrawdownId { get; set; }
        public string FileName { get; set; }
        public string SscMode { get; set; }
        public string Type { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string ViewUrl { get; set; }
    }


    [WebMethod(EnableSession = true)]
    public static List<SSCFileInfo> GetSSCFiles(Int32 drawdown_id)
    {
        List<SSCFileInfo> list = new List<SSCFileInfo>();

        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        using (SqlCommand cmd = new SqlCommand(@"
        SELECT drawdown_id, file_name, ssc_mode,
               type, create_by, create_date
        FROM dbo.t_SSC_Files where drawdown_id=" + drawdown_id + @"
        ORDER BY create_date DESC", con))
        {
            con.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    SSCFileInfo item = new SSCFileInfo();

                    item.DrawdownId = Convert.ToInt32(dr["drawdown_id"]);
                    item.FileName = dr["file_name"].ToString();
                    item.SscMode = dr["ssc_mode"].ToString();
                    item.Type = dr["type"].ToString();
                    item.CreateBy = dr["create_by"].ToString();

                    item.CreateDate = Convert.ToDateTime(
                        dr["create_date"]).ToString("dd-MMM-yyyy hh:mm tt");

                    item.ViewUrl = VirtualPathUtility.ToAbsolute(
                        "~/ViewSSC.ashx?id=" + item.DrawdownId);

                    list.Add(item);
                }
            }
        }

        return list;


    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object SaveLLIQuery(int drawdownId, string reason)
    {
        try
        {
            if (HttpContext.Current.Session["DomainID"] == null)
            {
                return new
                {
                    Success = false,
                    Message = "Session expired. Please login again."
                };
            }

            if (drawdownId <= 0 || string.IsNullOrWhiteSpace(reason))
            {
                return new
                {
                    Success = false,
                    Message = "Invalid query information."
                };
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                UPDATE t_LLI_Submissions
                SET QueryBy_Limit_Unit_Head = @Reason,Status=11
                WHERE DrawdownId = @DrawdownId", con))
                {
                    cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, -1).Value =
                        reason.Trim();

                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value =
                        drawdownId;

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        return new
                        {
                            Success = true,
                            Message = "LLI query submitted successfully."
                        };
                    }

                    return new
                    {
                        Success = false,
                        Message = "LLI submission record not found."
                    };
                }
            }
        }
        catch (Exception ex)
        {
            // Log exception
            return new
            {
                Success = false,
                Message = "Unable to submit query. Please contact administrator."
            };
        }
    }
    public DataTable Listing()
    {


        //if (Session["UserType"].ToString() == "Admin")
        //    Status = "A";
        //else if (Session["UserType"].ToString() == "Admin(Back Office)")
        //    Status = "Approved";
        //else
        //    Status = "ALL";

        String ConStr = @"Data Source=.;Initial Catalog=db_CAD;Integrated Security=False;User ID=sa;Password=Mbl@1234;Connection Timeout=0";


        SqlConnection connection = new SqlConnection(ConStr);

        SqlCommand command = new SqlCommand();
        command.CommandType = CommandType.StoredProcedure;
        command.CommandText = "usp_LLI_Listing";
        command.Connection = connection;
        //command.Parameters.Add(new SqlParameter("@branchcode", Session["BranchCode"]));
        //command.Parameters.Add(new SqlParameter("@status", Status));

        //command.Parameters.Add(new SqlParameter("@ValueDate", ValueDate));
        //SqlCommand cmd = new SqlCommand("select * from t_FundRequsition", connection);
        //SqlCommand cmd = new SqlCommand(Sql, connection);


        SqlDataAdapter sda = new SqlDataAdapter(command);
        DataSet ds = new DataSet();

        try
        {
            sda.Fill(ds);
            //ErrorMSG = "";
        }
        catch (Exception ex)
        {
            //ErrorMSG = ex.Message;
        }
        return ds.Tables[0];

    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static Object ProcessLLI(int drawdownId, int status)
    {
        try
        {
            String user = HttpContext.Current.Session["DomainID"] != null ? HttpContext.Current.Session["DomainID"].ToString() : "";

            if (string.IsNullOrEmpty(user))
            {
                return new
                {
                    Success = false,
                    Message = "Session expired. Please login again."
                };
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_LLI_Process", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownId;
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                    cmd.Parameters.Add("@By", SqlDbType.VarChar, 500).Value = user;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return new
            {
                Success = true,
                Message = "LLI processed successfully."
            };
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
    public static object GenerateLLIPdf(int drawdownid)
    {


        try
        {


            byte[] pdfBytes = GenerateSanctionPrimerPdf(drawdownid);

            String folderPath = @"E:\eDoc_LLI";

            String filePath = System.IO.Path.Combine(folderPath, drawdownid + "_LLI.pdf");

            //Create folder if it doesn't exist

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





    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object AssignLimitManager(
        int id,
        int drawdownId,
        string employeeID)
    {
        try
        {
            string user = Convert.ToString(
                HttpContext.Current.Session["DomainID"]);

            if (string.IsNullOrEmpty(user))
            {
                return new
                {
                    Success = false,
                    Message = "Session expired. Please login again."
                };
            }

            // Validate employee
            string[] allowedEmployees =
        {
            "20010416002",
            "20211228049",
            "20250407023"
        };

            if (Array.IndexOf(allowedEmployees, employeeID) < 0)
            {
                return new
                {
                    Success = false,
                    Message = "Invalid Limit Manager."
                };
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings[
                    "dbconn"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                UPDATE dbo.t_LLI_Submissions
                SET
                    LimitManager = @DomainID
                    --,AssignBy = @AssignBy,
                    --AssignDate = GETDATE()
                WHERE Id = @Id
                AND DrawdownId = @DrawdownId
            ", con))
                {
                    cmd.Parameters.Add("@DomainID",
                        SqlDbType.VarChar, 20).Value = employeeID;

                    cmd.Parameters.Add("@AssignBy",
                        SqlDbType.VarChar, 100).Value = user;

                    cmd.Parameters.Add("@Id",
                        SqlDbType.Int).Value = id;

                    cmd.Parameters.Add("@DrawdownId",
                        SqlDbType.Int).Value = drawdownId;

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        return new
                        {
                            Success = false,
                            Message = "Limit record not found."
                        };
                    }
                }
            }

            return new
            {
                Success = true,
                Message = "Limit Manager assigned successfully."
            };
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



    public class FacilityInfo
    {
        public string loan_nature { get; set; }
        public string amount { get; set; }
        public string validity { get; set; }
        public string customer_code { get; set; }
        public string customer_name { get; set; }
        public string child_code { get; set; }
        public string parent_code { get; set; }
        public string drawdown_asked_for { get; set; }
        public string limit_reference { get; set; }
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static Object GetFacilityDetails(int drawdownid)
    {
        try
        {
            String connectionString =
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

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
                FROM t_LLI_Submissions
                WHERE DrawdownId = @DrawdownId";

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

                                MasterJson = dr["MasterJson"] == DBNull.Value
                                    ? ""
                                    : dr["MasterJson"].ToString(),

                                FacilitiesJson = dr["FacilitiesJson"] == DBNull.Value
                                    ? "[]"
                                    : dr["FacilitiesJson"].ToString(),

                                RemarksJson = dr["RemarksJson"] == DBNull.Value
                                    ? ""
                                    : dr["RemarksJson"].ToString(),

                                MasterHtml = dr["MasterHtml"].ToString(),
                                FacilitiesHtml = dr["FacilitiesHtml"].ToString(),
                                RemarksHtml = dr["RemarksHtml"].ToString()
                            };
                        }
                    }
                }
            }

            return new { Success = false, Message = "No data found." };
        }
        catch (Exception ex)
        {
            return new { Success = false, Message = ex.Message };
        }
    }




    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static Object SaveLLI_Update(
        Int32 drawdownid,
        String facilitiesJson, String facilitiesHtml)
    {


        String DomainID = HttpContext.Current.Session["DomainID"] != null ? HttpContext.Current.Session["DomainID"].ToString() : "";


        try
        {
            if (String.IsNullOrEmpty(facilitiesJson))
            {
                return new
                {
                    Success = false,
                    Message = "Facility information is empty."
                };
            }

            // Validate JSON
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            Object jsonData = serializer.DeserializeObject(facilitiesJson);

            if (!(jsonData is Object[]))
            {
                return new
                {
                    Success = false,
                    Message = "Invalid facility JSON format."
                };
            }

            String connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                String query = @"
                UPDATE t_LLI_Submissions
                    SET 
                        FacilitiesJson = @FacilitiesJson
                        ,FacilitiesHtml=@FacilitiesHtml
                        ,Updated_By=@DomainID

                WHERE DrawdownId = @DrawdownId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@DrawdownId", SqlDbType.Int).Value = drawdownid;

                    cmd.Parameters.Add("@FacilitiesJson", SqlDbType.NVarChar, -1).Value = facilitiesJson;

                    cmd.Parameters.Add("FacilitiesHtml", SqlDbType.NVarChar, -1).Value = facilitiesHtml;

                    cmd.Parameters.Add("@DomainID", SqlDbType.NVarChar, -1).Value = DomainID;

                    Int32 rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        return new
                        {
                            Success = true,
                            Message = "Facility information updated successfully."
                        };
                    }
                    else
                    {
                        return new
                        {
                            Success = false,
                            Message = "No matching DrawdownId found."
                        };
                    }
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






    public static byte[] GenerateSanctionPrimerPdf(int drawdownid)
    {
        String masterJson = "";
        String facilityJson = "";
        String remarksJson = "";

        String cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        // 1. Get JSON from SQL Server

        using (SqlConnection con = new SqlConnection(cs))
        {
            String sql = @"
            SELECT DrawdownId,MasterJson, FacilitiesJson,RemarksJson,CreatedBy,AuthBy,ReviewBy,ApproveBy
            FROM t_LLI_Submissions
            WHERE DrawdownId = @DrawdownId";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@DrawdownId", drawdownid);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        throw new Exception("Sanction information not found.");

                    masterJson = dr["MasterJson"].ToString();
                    facilityJson = dr["FacilitiesJson"].ToString();
                    remarksJson = dr["RemarksJson"].ToString();
                }
            }
        }

        // 2. Deserialize JSON

        JObject master = JObject.Parse(masterJson);
        JArray facilities = JArray.Parse(facilityJson);
        JArray remartks = JArray.Parse(remarksJson);

        // 3. PDF initialization

        using (MemoryStream ms = new MemoryStream())
        {
            //Document doc = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);

            Document doc = new Document(PageSize.A4, 50, 50, 50, 50);

            PdfWriter writer = PdfWriter.GetInstance(doc, ms);

            doc.Open();

            // Fonts

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);

            Font headingFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

            Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);

            Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);

            Font smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 7);

            // 4. PDF title

            Paragraph title = new Paragraph("SANCTION PRIMER", titleFont);

            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 15;

            doc.Add(title);

            // 5. Master information heading

            doc.Add(new Paragraph("SANCTION INFORMATION", headingFont));

            doc.Add(new Paragraph(" "));

            // Master information table

            PdfPTable masterTable = new PdfPTable(2);

            masterTable.WidthPercentage = 100;

            masterTable.SetWidths(new float[] { 25f, 75f });

            AddMasterRow(masterTable, "Sanction ID",master["id"], labelFont, normalFont);

            AddMasterRow(masterTable, "eDoc ID",master["edoc_id"], labelFont, normalFont);

            AddMasterRow(masterTable, "Reference No.",master["edoc_refno"], labelFont, normalFont);

            AddMasterRow(masterTable, "Booking Branch",master["booking_branch"], labelFont, normalFont);

            AddMasterRow(masterTable, "Sanction Reference",master["sanction_reference"], labelFont, normalFont);

            AddMasterRow(masterTable, "Sanction Date",master["sanction_date"], labelFont, normalFont);

            doc.Add(masterTable);

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("FACILITY INFORMATION", headingFont));

            doc.Add(new Paragraph(" "));

            // 6. Dynamic horizontal facility table

            if (facilities.Count > 0)
            {
                int totalFacilities = facilities.Count;

                PdfPTable facilityTable =new PdfPTable(totalFacilities);

                facilityTable.WidthPercentage = 100;

                float[] widths =    new float[totalFacilities];

                for (int i = 0; i < totalFacilities; i++)
                {
                    widths[i] = 100f / totalFacilities;
                }

                facilityTable.SetWidths(widths);

                // Facility header

                for (int i = 0; i < totalFacilities; i++)
                {
                    PdfPCell cell = new PdfPCell(new Phrase("FACILITY " + (i + 1), labelFont));

                    cell.BackgroundColor = new BaseColor(220, 230, 241);

                    cell.HorizontalAlignment = Element.ALIGN_CENTER;

                    cell.Padding = 6;

                    facilityTable.AddCell(cell);
                }

                // Facility details - horizontal columns

                foreach (JObject facility in facilities)
                {


                    PdfPCell cell = new PdfPCell();

                    cell.Padding = 7;

                    cell.VerticalAlignment = Element.ALIGN_TOP;

                    cell.AddElement(new Paragraph(GetValue(facility, "loan_nature"), labelFont));

                    cell.AddElement(new Paragraph("Amount: " + GetValue(facility, "amount"), normalFont));

                    cell.AddElement(new Paragraph("Customer: " + GetValue(facility, "customer_name"), smallFont));

                    cell.AddElement(new Paragraph("Validity: " + GetValue(facility, "validity"), smallFont));

                    cell.AddElement(new Paragraph("Child Code: " + GetValue(facility, "child_code"), smallFont));

                    cell.AddElement(new Paragraph("Parent Code: " + GetValue(facility, "parent_code"), smallFont));

                    cell.AddElement(new Paragraph("Drawdown Asked For: " + GetValue(facility, "drawdown_asked_for"), smallFont));

                    cell.AddElement(new Paragraph("Limit Reference: " + GetValue(facility, "limit_reference"), smallFont));

                    facilityTable.AddCell(cell);


                }

                doc.Add(facilityTable);


            }

            doc.Close();

            return ms.ToArray();
        }
    }


    // Helper: Master information row

    private static void AddMasterRow(
        PdfPTable table,
        string label,
        JToken value,
        Font labelFont,
        Font valueFont)
    {
        PdfPCell c1 = new PdfPCell(
            new Phrase(label, labelFont));

        PdfPCell c2 = new PdfPCell(
            new Phrase(
                value == null ? "" : value.ToString(),
                valueFont));

        c1.Padding = 5;
        c2.Padding = 5;

        c1.BackgroundColor =
            new BaseColor(240, 240, 240);

        table.AddCell(c1);
        table.AddCell(c2);
    }


    // Helper: Safe JSON value

    private static string GetValue(
        JObject obj,
        string key)
    {
        JToken value = obj[key];

        if (value == null ||
            value.Type == JTokenType.Null)
            return "";

        return value.ToString();
    }
}