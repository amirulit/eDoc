using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Configuration;
using System.Text;

public partial class ProfileListing : System.Web.UI.Page
{
    public DataTable TableData;

    public Int32 Role;

    protected void Page_Load(object sender, EventArgs e)
    {

        Role = Convert.ToInt32(Session["Role"].ToString());

        TableData = Listing();
     

        LoadCusList();


    }


    [WebMethod(EnableSession = true)]
    public static Dictionary<string, string> GetCustomerSummary(string cus_code)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();

        string conStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            using (SqlCommand cmd = new SqlCommand("usp_CustomerSummary", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@cus_code", SqlDbType.VarChar, 50).Value = cus_code;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();

                    da.Fill(ds);

                    // Result 1: Total Sanction
                    result["Total"] = ConvertDataTableToHTML(ds.Tables[0]);

                    // Result 2: Drawdown Taken
                    result["Taken"] = ConvertDataTableToHTML(ds.Tables[1]);

                    // Result 3: Pending Drawdown
                    result["Pending"] = ConvertDataTableToHTML(ds.Tables[2]);
                }
            }
        }

        return result;
    }

    private static string ConvertDataTableToHTML(DataTable dt)
    {
        StringBuilder sb = new StringBuilder();

        if (dt.Rows.Count == 0)
        {
            return "<div class='alert alert-info'>No records found.</div>";
        }

        sb.Append("<div class='table-responsive'>");

        sb.Append("<table class='table table-bordered table-striped table-hover'>");

        sb.Append("<thead><tr>");

        foreach (DataColumn col in dt.Columns)
        {
            sb.Append("<th>");
            sb.Append(HttpUtility.HtmlEncode(col.ColumnName));
            sb.Append("</th>");
        }

        sb.Append("</tr></thead>");

        sb.Append("<tbody>");

        foreach (DataRow row in dt.Rows)
        {
            sb.Append("<tr>");

            foreach (DataColumn col in dt.Columns)
            {
                sb.Append("<td>");
                sb.Append(HttpUtility.HtmlEncode(Convert.ToString(row[col])));
                sb.Append("</td>");
            }

            sb.Append("</tr>");
        }

        sb.Append("</tbody></table></div>");

        return sb.ToString();
    }

    [WebMethod]
    public static object GetCustomerDetails(String cus_type,String customerId)
    {
        DataSet ds = new DataSet();

        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("usp_GetCustomerDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@cus_type", SqlDbType.VarChar).Value = cus_type;
                cmd.Parameters.Add("@CustomerId", SqlDbType.VarChar).Value = customerId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }

            return new
            {
                Master = ds.Tables.Count > 0 ? ConvertTable(ds.Tables[0]) : null,
                Details = ds.Tables.Count > 1 ? ConvertTable(ds.Tables[1]) : null
            };

        }
    }


    protected void LoadCusList()
    {
        //String cus_type = Request.QueryString[0].ToString();
        //Int32 cus_auto_id = Convert.ToInt32(Request.QueryString[1].ToString());
        //String c_type = Request.QueryString[2].ToString().Split('-')[0];


        SqlConnection con = new SqlConnection(@"Data Source=HO-IT-101;Initial Catalog=db_CAD;User ID=sa;Password=Mbl@1234;Integrated Security=False;MultipleActiveResultSets=True;");
        SqlCommand cmd = con.CreateCommand();
        cmd.CommandType = CommandType.Text;

        cmd.CommandText = "select cus_name,cus_code, cus_name+'-'+cus_code cid from t_CustomerInfo where cus_type='IND' ";
        cmd.Connection = con;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet Ds = new DataSet();
        try
        {
            da.Fill(Ds);
            Select4.DataSource = Ds.Tables[0];
            Select4.DataTextField = "cid";
            Select4.DataValueField = "cus_code";
            Select4.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    [WebMethod]
    public static String DeleteCustomerDetail(int id)
    {
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM t_Comp_OwnerInfo WHERE id=@Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        return "success";
    }
    private static List<Dictionary<string, object>> ConvertTable(DataTable dt)
    {
        var rows = new List<Dictionary<string, object>>();

        foreach (DataRow dr in dt.Rows)
        {
            var row = new Dictionary<string, object>();

            foreach (DataColumn col in dt.Columns)
            {
                row[col.ColumnName] = dr[col] == DBNull.Value ? null : dr[col];
            }

            rows.Add(row);
        }

        return rows;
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
        command.CommandText = "usp_CustomerListing_V2";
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
}