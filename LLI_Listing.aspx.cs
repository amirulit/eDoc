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
    public static List<SSCFileInfo> GetSSCFiles()
    {
        List<SSCFileInfo> list = new List<SSCFileInfo>();

        string cs = ConfigurationManager
            .ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        using (SqlCommand cmd = new SqlCommand(@"
        SELECT drawdown_id, file_name, ssc_mode,
               type, create_by, create_date
        FROM dbo.t_SSC_Files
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
}