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

public partial class DrawdownListing_V2 : System.Web.UI.Page
{
    public DataTable TableData { get; set; }

    public Int32 Role { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {

        Role = Convert.ToInt32(Session["Role"].ToString());



      

        TableData = Listing();


        if (!IsPostBack)
        {

            DataTable dt = LoadStatus();

            ddlStatus.DataSource = dt;
            ddlStatus.DataTextField = "status_desc";   // The column name to display (e.g., "CategoryName")
            ddlStatus.DataValueField = "status_code"; // The column name for the value (e.g., "CategoryID")
            ddlStatus.DataBind();
        }

    }



    public DataTable LoadStatus()
    {


        //if (Session["UserType"].ToString() == "Admin")
        //    Status = "A";
        //else if (Session["UserType"].ToString() == "Admin(Back Office)")
        //    Status = "Approved";
        //else
        //    Status = "ALL";

        //String ConStr = @"Data Source=.;Initial Catalog=db_CAD;Integrated Security=False;User ID=sa;Password=Mbl@1234;Connection Timeout=0";

        String ConStr = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;



        SqlConnection connection = new SqlConnection(ConStr);

        SqlCommand command = new SqlCommand();
        command.CommandType = CommandType.StoredProcedure;
        command.CommandText = "usp_StatusList";
        command.Connection = connection;
        //command.Parameters.Add(new SqlParameter("@Working_Area", Working_Area));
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
    public class DeclineReason
    {
        public string cus_name { get; set; }
        public string cr_reason { get; set; }
        public string hob_reason { get; set; }
        public string dm_reason { get; set; }
        public string unit_reason { get; set; }
    }

    [WebMethod]
    public static DeclineReason GetDeclineReason(int drawdown_id)
    {
        DeclineReason obj = null;

        string cs = ConfigurationManager
                    .ConnectionStrings["dbConn"]
                    .ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand(
                "usp_Show_Decline_Reason", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@drawdown_id", SqlDbType.Int)
                              .Value = drawdown_id;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        obj = new DeclineReason
                        {
                            cus_name = Convert.ToString(dr["cus_name"]),
                            cr_reason = Convert.ToString(dr["cr_incharge_decline_reason"]),
                            hob_reason = Convert.ToString(dr["hob_decline_reason"]),
                            dm_reason = Convert.ToString(dr["dm_decline_reason"]),
                            unit_reason = Convert.ToString(dr["unit_head_decline_reason"])
                        };
                    }
                }
            }
        }

        return obj;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String SaveSSCConditions(
        int drawdown_id,
        String conditions,
         String status,
              String reason,
        String deadline
        )
    {
        try
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_SSC_Conditions_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value = drawdown_id;

                    cmd.Parameters.Add("@conditions", SqlDbType.VarChar, 8000).Value =
                        conditions ?? "";

                    cmd.Parameters.Add("@status", SqlDbType.VarChar, 50).Value =
                     status ?? "";
                    cmd.Parameters.Add("@reason", SqlDbType.VarChar, 50).Value =
                     reason ?? "";


                    cmd.Parameters.Add("@deadline", SqlDbType.VarChar, 50).Value =
            string.IsNullOrWhiteSpace(deadline) ? DBNull.Value : (object)deadline;


                    //cmd.Parameters.Add("@deadline", SqlDbType.DateTime).Value =
                    //    string.IsNullOrEmpty(deadline)
                    //    ? (object)DBNull.Value
                    //    : Convert.ToDateTime(deadline);


                    cmd.Parameters.Add("@create_date", SqlDbType.DateTime).Value =
                        DateTime.Now;

                    cmd.Parameters.Add("@create_by", SqlDbType.VarChar, 500).Value =
                        "Test";

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return "Success";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }




    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String SaveSSC_Office_Note(
        int drawdown_id,
        //String conditions,
        //String status,
        //String reason,
            String office_note,
          String file_name
        )
    {
        try
        {
            String connectionString = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_SSC_OfficeNote_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value = drawdown_id;

                    cmd.Parameters.Add("@office_note", SqlDbType.VarChar, 8000).Value = office_note ?? "";


                    cmd.Parameters.Add("@file_name", SqlDbType.VarChar, 8000).Value = file_name ?? "";


                    //cmd.Parameters.Add("@status", SqlDbType.VarChar, 50).Value =
                    // status ?? "";
                    //cmd.Parameters.Add("@reason", SqlDbType.VarChar, 50).Value =
                    // reason ?? "";


                    //cmd.Parameters.Add("@deadline", SqlDbType.VarChar, 50).Value =
                    //deadline ?? "";


                    //cmd.Parameters.Add("@deadline", SqlDbType.DateTime).Value =
                    //    string.IsNullOrEmpty(deadline)
                    //    ? (object)DBNull.Value
                    //    : Convert.ToDateTime(deadline);


                    cmd.Parameters.Add("@create_date", SqlDbType.DateTime).Value = DateTime.Now;

                    cmd.Parameters.Add("@create_by", SqlDbType.VarChar, 500).Value = "Test";

                    con.Open();

                    cmd.ExecuteNonQuery();

                }
            }

            return "Success";


        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    public class QueryDetails
    {
        public string query { get; set; }
        public string query_by_role { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
    }

    [WebMethod]
    public static List<QueryDetails> GetQueryDetails(int drawdown_id)
    {
        List<QueryDetails> list = new List<QueryDetails>();

        String cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("usp_ShowQuery", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@drawdown_id", SqlDbType.Int).Value = drawdown_id;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        QueryDetails obj = new QueryDetails();

                        obj.query = Convert.ToString(dr["query"]);
                        obj.query_by_role = Convert.ToString(dr["query_by_role"]);

                        obj.create_date = dr["create_date"] == DBNull.Value ? "" : Convert.ToDateTime(dr["create_date"]).ToString("dd-MM-yyyy hh:mm tt");

                        obj.create_by = Convert.ToString(dr["create_by"]);


                        list.Add(obj);



                    }
                }
            }
        }

        return list;
    }
    /*
    [WebMethod]
    public static string SaveSSCConditions(int drawdown_id, string conditions, string status, string reason, string deadline)
    {
        String cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("usp_SSC_Conditions_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@drawdown_id", drawdown_id);
                cmd.Parameters.AddWithValue("@conditions", conditions);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@reason", reason);
                cmd.Parameters.AddWithValue("@deadline", deadline);
                cmd.Parameters.AddWithValue("@create_date", DateTime.Now);

                String username = HttpContext.Current.User.Identity.Name;
                cmd.Parameters.AddWithValue("@create_by", String.IsNullOrEmpty(username) ? "Test" : username);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        return "Success";
    }
    */

    public class SSCCondition
    {
        public int condition_id { get; set; }
        public string conditions { get; set; }
        public string status { get; set; }
        public string reason { get; set; }

        public string deadline { get; set; }

        public string remarks { get; set; }
    }

    [WebMethod]
    public static List<SSCCondition> GetSSCConditions(Int32 drawdown_id)
    {
        List<SSCCondition> list = new List<SSCCondition>();

        string cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            String sql = @"SELECT id, conditions,status, reason, convert(varchar(10), deadline,23)deadline
                       FROM t_SSC_Conditions
                       WHERE drawdown_id = @drawdown_id
                       ORDER BY id asc";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@drawdown_id", drawdown_id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new SSCCondition
                        {
                            condition_id = Convert.ToInt32(dr["id"]),
                            conditions = dr["conditions"].ToString(),
                            status = dr["status"].ToString(),
                            reason = dr["reason"].ToString(),
                            deadline = dr["deadline"].ToString()
                            //deadline = dr["deadline"] == DBNull.Value ? "" : Convert.ToDateTime(dr["deadline"]).ToString("dd-MMM-yyyy"),
                            //remarks = dr["remarks"] == DBNull.Value ? "" : dr["remarks"].ToString()
                        });
                    }
                }
            }
        }

        return list;
    }



    [WebMethod]
    public static List<SSCCondition> GetSSCConditions_Existing(Int32 drawdown_id)
    {
        List<SSCCondition> list = new List<SSCCondition>();

        string cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            String sql = @"
 


select 
	row_number() over (order by id asc )  doc_sl
	,*
from 
(
select
	e.id
	,e.name doc_name
	,e.status
	,e.reason details
	,convert(varchar(10),e.date,103)deadline
from
(

select e.*,m.name from t_Drawdown_Document_Master m
join
(

select * from [dbo].[t_Uploads_Drawdown] d where required='Y' and  status in ('Part','Not')   and drawdown_id=@drawdown_id
union 
select * from [dbo].[t_Uploads_Drawdown] o where required='Y' and  o.status not in  ('Obtained') and drawdown_id=@drawdown_id


)e
on
e.doc_id=m.primary_key
)e
union

select id,doc_name,status,details,deadline from t_OtherDocuments where drawdown_id=@drawdown_id and status in ('Part','Not')
)e
";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@drawdown_id", drawdown_id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new SSCCondition
                        {
                            condition_id = Convert.ToInt32(dr["id"]),
                            conditions = dr["conditions"].ToString(),
                            status = dr["status"].ToString(),
                            reason = dr["reason"].ToString(),
                            deadline = dr["deadline"].ToString()
                            //deadline = dr["deadline"] == DBNull.Value ? "" : Convert.ToDateTime(dr["deadline"]).ToString("dd-MMM-yyyy"),
                            //remarks = dr["remarks"] == DBNull.Value ? "" : dr["remarks"].ToString()
                        });
                    }
                }
            }
        }

        return list;
    }


    [WebMethod]
    public static string DeleteSSCConditions(int condition_id, int drawdown_id)
    {
        string cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            string sql = @"DELETE FROM t_SSC_Conditions
                       WHERE id = @condition_id
                       AND drawdown_id = @drawdown_id";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@condition_id", condition_id);
                cmd.Parameters.AddWithValue("@drawdown_id", drawdown_id);

                con.Open();

                int result = cmd.ExecuteNonQuery();

                return result > 0 ? "Success" : "Record not found";
            }
        }
    }
    [System.Web.Services.WebMethod]
    public static object GetReason(int drawdown_id)
    {
        String cs = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        using (SqlCommand cmd = new SqlCommand("usp_Show_Decline_Reason", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@drawdown_id", drawdown_id);

            con.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    return new
                    {
                        id = dr["id"],
                        cus_name = dr["cus_name"],
                        cr_incharge_decline_reason = dr["cr_incharge_decline_reason"],
                        hob_decline_reason = dr["hob_decline_reason"],
                        dm_decline_reason = dr["dm_decline_reason"],
                        unit_head_decline_reason = dr["unit_head_decline_reason"]
                    };
                }
            }
        }

        return null;
    }


    //[System.Web.Services.WebMethod]
    //public static List<Employee> GetEmployees()
    //{
    //    List<Employee> employees = new List<Employee>();

    //    string connectionString =
    //        ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

    //    using (SqlConnection con = new SqlConnection(connectionString))
    //    {
    //        using (SqlCommand cmd = new SqlCommand("usp_Show_Decline_Reason", con))
    //        {
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            con.Open();

    //            using (SqlDataReader dr = cmd.ExecuteReader())
    //            {
    //                while (dr.Read())
    //                {
    //                    employees.Add(new Employee
    //                    {
    //                        EmployeeId = Convert.ToInt32(dr["EmployeeId"]),
    //                        EmployeeName = dr["EmployeeName"].ToString(),
    //                        Department = dr["Department"].ToString(),
    //                        Salary = Convert.ToDecimal(dr["Salary"])
    //                    });
    //                }
    //            }
    //        }
    //    }

    //    return employees;
    //}




    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object LockRecord(
      
        string drawdownId)
    {
        try
        {
            // Session validation
            if (HttpContext.Current.Session["DomainID"] == null)
            {
                return new
                {
                    Success = false,
                    Message = "Session expired. Please login again."
                };
            }

            string DomainID = HttpContext.Current.Session["DomainID"].ToString();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE t_Drawdown_V2
                  SET dm_domain_id = @dm_domain_id,
                    
                      locked_date = GETDATE()
                  WHERE 
                      drawdown_id = @DrawdownId
                   ", con))
                {
                    cmd.Parameters.AddWithValue("@DrawdownId", drawdownId);
                    cmd.Parameters.AddWithValue("@dm_domain_id", DomainID);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        return new
                        {
                            Success = true,
                            Message = "Record locked successfully."
                        };
                    }
                    else
                    {
                        return new
                        {
                            Success = false,
                            Message = "Record not found or already locked."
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
                Message = "Unable to lock record."
            };
        }
    }
    public DataTable Listing()
    {



        String DomainID = Session["DomainID"].ToString();

        //if (Session["UserType"].ToString() == "Admin")
        //    Status = "A";
        //else if (Session["UserType"].ToString() == "Admin(Back Office)")
        //    Status = "Approved";
        //else
        //    Status = "ALL";

        //String ConStr = @"Data Source=.;Initial Catalog=db_CAD;Integrated Security=False;User ID=sa;Password=Mbl@1234;Connection Timeout=0";

        String ConStr = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

        SqlConnection connection = new SqlConnection(ConStr);

        SqlCommand command = new SqlCommand();
        command.CommandType = CommandType.StoredProcedure;



        //command.CommandText = "usp_Drawdown_Listing_V3";
        command.Connection = connection;
        //command.Parameters.Add(new SqlParameter("@branchcode", Session["BranchCode"]));
        //command.Parameters.Add(new SqlParameter("@status", Status));

        //command.Parameters.Add(new SqlParameter("@ValueDate", ValueDate));
        //SqlCommand cmd = new SqlCommand("select * from t_FundRequsition", connection);
        //SqlCommand cmd = new SqlCommand(Sql, connection);

        String BranchCode = Session["BranchCode"].ToString();
         

        ////For Branch
        if (Role == 5 || Role == 7 || Role == 9 || Role == 11)
        {

            //Response.Write(Role);

            //Response.Write(BranchCode);

            command.Parameters.Add(new SqlParameter("@BranchCode", BranchCode));

            command.CommandText = "usp_Drawdown_Listing_For_Branch_Update";


        }
        else if (Role == 97 || Role == 99)
        {

            command.CommandText = "usp_Drawdown_Listing_For_Admin";

        }
        else
        {

            command.Parameters.Add(new SqlParameter("@Role", Role));
            command.Parameters.Add(new SqlParameter("@DomainID", DomainID));

            command.CommandText = "usp_Drawdown_Listing_For_CAD_Update";

        }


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
            lblMsg.Text = ex.Message;
            //Response.Write(ex.Message);

        }

        return ds.Tables[0];

    }



//    [System.Web.Services.WebMethod]
//    public static List<DocumentInfo> GetUploadedDocuments(String sanctionids, Int32 drawdownid)
//    {


//        List<DocumentInfo> documents = new List<DocumentInfo>();

//        String connectionString = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;

//        String query = @"
//
//
//
//        SELECT
//            id,
//            edoc_id,
//            file_type,
//            file_name,
//            upload_by,
//            upload_time
//        FROM 
//            dbo.t_Document_Upload_By_CD
//       -WHERE edoc_id in (" + sanctionids + @")
//        --WHERE edoc_id in (@edoc_id )
//        ORDER BY 
//            id DESC
//
//
//
//
//
//
//
//
//
//
//";

//        using (SqlConnection con = new SqlConnection(connectionString))
//        {
//            using (SqlCommand cmd = new SqlCommand(query, con))
//            {
//                // Adjust SqlDbType and length to match your edoc_id column.
//                //cmd.Parameters.Add("@edoc_id", SqlDbType.NVarChar, 100).Value = edocId;

//                con.Open();

//                using (SqlDataReader dr = cmd.ExecuteReader())
//                {
//                    while (dr.Read())
//                    {
//                        string fileName = Convert.ToString(dr["file_name"]);

//                        documents.Add(new DocumentInfo
//                        {
//                            Id = Convert.ToInt32(dr["id"]),
//                            FileType = Convert.ToString(dr["file_type"]),
//                            FileName = fileName,
//                            UploadBy = Convert.ToString(dr["upload_by"]),
//                            UploadTime = Convert.ToDateTime(dr["upload_time"]).ToString("dd-MMM-yyyy hh:mm tt"),


//                            /*
//                            FileUrl = "~/UploadedDocuments/" +
//                                      Uri.EscapeDataString(
//                                          System.IO.Path.GetFileName(fileName))

//                            */
//                            /*
//                            FileUrl = "~/UploadedDocuments/" +
//                                     Uri.EscapeDataString(
//                                         System.IO.Path.GetFileName(fileName))
//                            */

//                            FileUrl = "ViewDocument.ashx?id=" + Convert.ToInt32(dr["id"])


//                        });
//                    }
//                }
//            }
//        }

//        return documents;

//    }






    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static Object GetUploadedDocuments(String sanctionids, Int32 drawdownid)
    {

        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();



        String connectionString = ConfigurationManager.ConnectionStrings["dbConn"].ConnectionString;



        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("SP_GetUploadedDocuments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@sanctionids", sanctionids);
                cmd.Parameters.AddWithValue("@drawdownid", drawdownid);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables.Count > 0)
                        dt1 = ds.Tables[0];

                    if (ds.Tables.Count > 1)
                        dt2 = ds.Tables[1];
                }
            }
        }

        //Convert DataTables into Lists
        List<DocumentInfo> list1 = ConvertToList(dt1);
        List<DocumentInfo> list2 = ConvertToList(dt2);

        return new
        {
            Table1 = list1,
            Table2 = list2
        };


    }

    private static List<DocumentInfo> ConvertToList(DataTable dt)
    {
        List<DocumentInfo> list = new List<DocumentInfo>();

        foreach (DataRow row in dt.Rows)
        {
            DocumentInfo item = new DocumentInfo();

            item.Id = Convert.ToInt32(row["id"]);
            item.FileType = Convert.ToString(row["File_Type"]);
            item.FileName = Convert.ToString(row["File_Name"]);
            item.UploadBy = Convert.ToString(row["Upload_By"]);
            item.UploadTime = Convert.ToString(row["Upload_Time"]);
            //item.FileUrl = Convert.ToString(row["FileUrl"]);

            item.FileUrl = "ViewDocument.ashx?id=" + Convert.ToInt32(row["id"]) + "&Typ=" + Convert.ToString(row["Typ"]) + "&FileName=" + Convert.ToString(row["File_Name"]);

            //item.FileUrl = "ViewDocument.ashx?id=" + Convert.ToInt32(row["id"]) + "&Typ=" + HttpUtility.UrlEncode(Convert.ToString(row["Typ"])) + "&FileName=" + HttpUtility.UrlEncode(Convert.ToString(row["File_Name"]));

            //item.FileUrl = "ViewDocument.ashx?id=" + Convert.ToInt32(row["id"]);


            item.Typ = Convert.ToString(row["Typ"]);


            //FileUrl = "ViewDocument.ashx?id=" + Convert.ToInt32(dr["id"])


            list.Add(item);
        }

        return list;
    
    
    }

    public class DocumentInfo
    {
        public int Id { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public string UploadBy { get; set; }
        public string UploadTime { get; set; }
        public string FileUrl { get; set; }

        public string Typ { get; set; }
    
    
    }



    protected void btnSearchAdvance_Click(object sender, EventArgs e)
    {

        List<string> selectedValues = ddlStatus.Items
    .Cast<ListItem>()
    .Where(x => x.Selected)
    .Select(x => x.Value)
    .ToList();

        string status = String.Join(",", selectedValues);


        Response.Write("Statuses:" + status);


    }
}

