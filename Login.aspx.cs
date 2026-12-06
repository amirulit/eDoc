using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.DirectoryServices.AccountManagement;
using System.Web.Services;
using System.Web.Script.Services;
using System.IO;


public partial class Login_20261112 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object Login(string domainID, string password)
    {
        try
        {
            if (String.IsNullOrWhiteSpace(domainID) ||
                String.IsNullOrEmpty(password))
            {
                return new
                {
                    success = false,
                    message = "Please enter Domain ID and Password."
                };
            }

            domainID = domainID.Trim();

            // STEP 1: Active Directory Authentication






            using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, "mblbd.com"))
            {
                if (!pc.ValidateCredentials(domainID, password))
                {
                    return new
                    {
                        success = false,
                        message = "Invalid Domain ID or Password."
                    };
                }
            }

            // STEP 2: SQL Server Employee Validation

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                string sql = @"
                SELECT
                    empid,
                    name,
                    designation,
                    role,
                    branchcode,
                    branchname,
                    phone,
                    domain,
                    signature_image_name
                FROM dbo.t_User
                WHERE domain = @DomainID
                  AND status = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@DomainID", SqlDbType.VarChar, 150)
                        .Value = domainID;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            return new
                            {
                                success = false,
                                message = "Invalid Domain ID or Password."
                            };
                        }

                        // STEP 3: Session Binding

                        HttpContext ctx = HttpContext.Current;

                        if (ctx == null || ctx.Session == null)
                        {
                            throw new Exception("ASP.NET Session is unavailable.");
                        }

                        ctx.Session.Clear();

                        ctx.Session["DomainID"] = dr["domain"].ToString();
                        ctx.Session["Name"] = dr["name"].ToString();
                        ctx.Session["RoleName"] = dr["designation"].ToString();
                        ctx.Session["Role"] = dr["role"];

                        ctx.Session["BranchCode"] = dr["branchcode"].ToString();
                        ctx.Session["BranchName"] = dr["branchname"].ToString();

                        ctx.Session["EmpID"] = dr["empid"].ToString();
                        ctx.Session["Phone"] = dr["phone"].ToString();

                        ctx.Session["SignatureImage"] =
                            dr["signature_image_name"] == DBNull.Value
                            ? ""
                            : dr["signature_image_name"].ToString();

                        return new
                        {
                            success = true,
                            message = "Login successful.",
                            redirectUrl = "Dashboard.aspx"
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Error logging

            System.Diagnostics.Trace.TraceError("Login Error: " + ex.ToString());

            try
            {
                String logPath = @"E:\eDoc_Log\";

                if (!Directory.Exists(logPath))
                    Directory.CreateDirectory(logPath);

                String fileName = "Error_" +
                     DateTime.Now.ToString("yyyyMMdd") + ".txt";

                String fullPath = Path.Combine(logPath, fileName);

                File.AppendAllText(
                    fullPath,
                    Environment.NewLine +
                    "Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    Environment.NewLine +
                    "Error: " + ex.ToString() +
                    Environment.NewLine +
                    "----------------------------------------" +
                    Environment.NewLine
                );
            }
            catch
            {
                // Logging failure
            }

            return new
            {
                success = false,
                message = "Unable to process login. Please contact administrator."
            };
        }
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        Session["DomainID"] = "md.amirul@mblbd.com";

        Session["Role"] = 2;

        Session["UserType"] = "CADMaker";

        if (txtDomainID.Text == "cadmaker@mblbd.com")
            Session["UserType"] = "CADMaker";
        if (txtDomainID.Text == "cadchecker@mblbd.com")
            Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");




    }

    protected void btnRM_Click(object sender, EventArgs e)
    {



        Session["DomainID"] = "md.amirul@mblbd.com";

        Session["Name"] = "Mohammad Amirul Islam";

        Session["Role"] = 5;

        Session["RoleName"] = "RM(Branch)";


        Session["BranchCode"] = "BD0010101";


        Response.Redirect("Dashboard.aspx");


    }


    protected void btnCD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "RM-CBD";

        Session["Name"] = "Ahsanul Islam";

        Session["Role"] = 21;

        Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }


    protected void btnCI_Click(object sender, EventArgs e)
    {


        Session["DomainID"] = "nowfel.ahmed@mblbd.com";

        Session["Name"] = "Sheikh Nowfel Ahmed";

        Session["Role"] = 7;

        Session["RoleName"] = "Credit Incharge";


        Session["BranchCode"] = "BD0010101";


        Response.Redirect("Dashboard.aspx");





    }


    protected void btnMOP_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "md.amirul@mblbd.com";

        Session["Name"] = "Manager Operation";

        Session["Role"] = 10;

        Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnHOB_Click(object sender, EventArgs e)
    {

        Session["DomainID"] = "ahsanul.islam@mblbd.com";

        Session["Name"] = "Ahsanul Islam";

        Session["Role"] = 11;

        Session["RoleName"] = "HOB";


        Session["BranchCode"] = "BD0010101";


        Response.Redirect("Dashboard.aspx");





        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnAdmin_Click(object sender, EventArgs e)
    {

        Session["DomainID"] = "ashiqur.rahman@mblbd.com"; 

        Session["Name"] = "MD ASHIQUR RAHMAN"; 

        Session["Role"] = 97;

        Session["RoleName"] = "Admin";

        //Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");


    }
    protected void btnDM_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "DM";

        Session["Name"] = "Documentation Manager";

        Session["Role"] = 2;

        Session["UserType"] = "CADMaker";

        if (txtDomainID.Text == "cadmaker@mblbd.com")
            Session["UserType"] = "CADMaker";
        if (txtDomainID.Text == "cadchecker@mblbd.com")
            Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnUnitHead_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "UH";


        Session["Name"] = "Unit Head";

        Session["Role"] = 20;

        Session["UserType"] = "CADMaker";

        if (txtDomainID.Text == "cadmaker@mblbd.com")
            Session["UserType"] = "CADMaker";
        if (txtDomainID.Text == "cadchecker@mblbd.com")
            Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_CBD_Click(object sender, EventArgs e)
    {

        Session["DomainID"] = "Prabal@mblbd.com"; 

        Session["Name"] = "Lutful Hoque Prabal";

        Session["RoleName"] = "RM-CBD";

        Session["Role"] = 21;

        Session["BranchCode"] = "Credit";





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_SME_Click(object sender, EventArgs e)
    {

        Session["DomainID"] = "nazrul@mblbd.com";

        Session["RoleName"] = "RM-CMSME";

        Session["Name"] = "Nazrul Islam";

        Session["Role"] = 25;

        Session["BranchCode"] = "Credit";



        Response.Redirect("Dashboard.aspx");


    }
    protected void btnCD_Retail_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "rejoan@mblbd.com";

        Session["Name"] = "Rejoanul Hoque";

        Session["Role"] = 29;

        Session["RoleName"] = "RM-Retail";

        Session["BranchCode"] = "Credit";



        Response.Redirect("Dashboard.aspx");


    }
    protected void btnCD_Agri_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "sadek@mblbd.com";

        Session["Name"] = "A T M SADIQUSSALAM CHOWDHURY";

        Session["Role"] = 33;
        Session["RoleName"] = "RM-Agri";

        Session["BranchCode"] = "Credit";


        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_CBD_SAMD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "RM-CBD(SAMD)";

        Session["Name"] = "RM-CBD(SAMD)";

        Session["Role"] = 33;





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_SME_SAMD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "RM-CMSME(SAMD)";

        Session["Name"] = "RM-CMSME(SAMD)";

        Session["Role"] = 41;





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_Retail_SAMD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "RM-Retail(SAMD)";

        Session["Name"] = "RM-Retail(SAMD)";

        Session["Role"] = 45;





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_Agri_SAMD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "RM-Agri(SAMD)";

        Session["Name"] = "RM-Agri(SAMD)";

        Session["Role"] = 49;





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCAD_DM_CBD_Click(object sender, EventArgs e)
    {
        Session["BranchCode"] = "CAD";
        Session["DomainID"] = "mahmudulhasan@mblbd.com";

        Session["Name"] = "MD. MAHMUDUL HASAN";

        Session["Role"] = 57;
        Session["RoleName"] = "DM-Corporate";


        Response.Redirect("Dashboard.aspx");



    }
    protected void btnCAD_UH_CBD_Click(object sender, EventArgs e)
    {

        Session["func_role"] = "Unit Head-Corporate";

        Session["DomainID"] = "mohanta@mblbd.com";

        Session["Name"] = "KALI PADA MOHANTA";

        Session["RoleName"] = "Unit Head-Corporate";

        Session["Role"] = 59;

        Session["BranchCode"] = "CAD";


        Session["Working_Area"] = "Corporate";

        Response.Redirect("Dashboard.aspx");


    }
    protected void btnCAD_DM_SME_Click(object sender, EventArgs e)
    {
        Session["BranchCode"] = "CAD";
        Session["DomainID"] = "assad.talukder@mblbd.com";

        Session["Name"] = "MUHAMMAD ASADUZZAMAN TALUKDER";

        Session["Role"] = 61;
        Session["RoleName"] = "DM-CMSME & Agri";


        //Session["BranchCode"] = "SME-CAD";


        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCAD_UH_SME_Click(object sender, EventArgs e)
    {
        Session["Working_Area"] = "CMSME & Agri";



        Session["BranchCode"] = "CAD";

        Session["DomainID"] = "fayz@mblbd.com";



        Session["Name"] = "MOHAMMAD FAYZUL ISLAM";
        Session["RoleName"] = "Unit Head-CMSME & Agri";


        Session["Role"] = 63;





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCAD_DM_Retail_Click(object sender, EventArgs e)
    {
        Session["BranchCode"] = "CAD";
        Session["DomainID"] = "jenat.jahan@mblbd.com";

        Session["Name"] = "JENAT JAHAN";

        Session["Role"] = 65;
        Session["RoleName"] = "DM-Retail";


        //Session["BranchCode"] = "SME-CAD";


        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCAD_UH_Retail_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "amotaleb@mblbd.com";

        Session["Name"] = "MOHAMMAD ABDUL MOTALEB";

        Session["Role"] = 67;

        Session["BranchCode"] = "CAD";
        Session["RoleName"] = "Unit Head-Retail";


        Session["Working_Area"] = "Retail";

        Response.Redirect("Dashboard.aspx");
    }

    protected void btnCAD_DM_Agri_Click(object sender, EventArgs e)
    {

    }
    protected void btnCAD_UH_Agri_Click(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        //String domainID = txtDomainID.Text.Trim();
        //String password = txtPassword.Text.Trim();

        //if (ValidateUser(domainID, password))
        //{
        //    Response.Redirect("Dashboard.aspx", false);
        //    Context.ApplicationInstance.CompleteRequest();
        //}
        //else
        //{
            
          


        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "LoginError", "swal('Error!', 'Invalid Domain ID or Password!', 'error');", true);


        //}



        Session["DomainID"] = "md.amirul@mblbd.com";

        Session["Name"] = "Mohammad Amirul Islam";

        Session["Role"] = 5;

        Session["RoleName"] = "RM(Branch)";


        Session["BranchCode"] = "BD0010102";


        Response.Redirect("Dashboard.aspx");
    }

    private bool ValidateUser(string domainID, string password)
    {
        try
        {
            // Step 1: Validate Active Directory credentials

            using (PrincipalContext pc =
                new PrincipalContext(ContextType.Domain, "mblbd.com"))
            {
                if (!pc.ValidateCredentials(domainID, password))
                    return false;
            }

            // Step 2: Get employee information from SQL Server

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                string sql = @"
                SELECT empid, name, designation, role,
                       branchcode, branchname, phone,
                       domain, signature_image_name
                FROM dbo.t_User
                WHERE domain = @DomainID
                  AND status = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@DomainID", SqlDbType.VarChar, 150)
                        .Value = domainID;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return false;

                        // Step 3: Initialize Session

                        Session["DomainID"] = dr["domain"].ToString();
                        Session["Name"] = dr["name"].ToString();
                        Session["RoleName"] = dr["designation"].ToString();
                        Session["Role"] = dr["role"];
                        Session["BranchCode"] = dr["branchcode"].ToString();
                        Session["BranchName"] = dr["branchname"].ToString();
                        Session["EmpID"] = dr["empid"].ToString();
                        Session["Phone"] = dr["phone"].ToString();

                        Session["SignatureImage"] =
                            dr["signature_image_name"].ToString();

                        return true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log exception internally
            return false;
        }
    }


    protected void Button2_Click(object sender, EventArgs e)
    {


        Session["DomainID"] = "nowfel.ahmed@mblbd.com";

        Session["Name"] = "Sheikh Nowfel Ahmed";

        Session["Role"] = 7;

        Session["RoleName"] = "Credit Incharge";


        Session["BranchCode"] = "BD0010102";


        Response.Redirect("Dashboard.aspx");


    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "ahsanul.islam@mblbd.com";

        Session["Name"] = "Ahsanul Islam";

        Session["Role"] = 11;

        Session["RoleName"] = "HOB";


        Session["BranchCode"] = "BD0010102";


        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_UH_CBD_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "Prabal@mblbd.com";

        Session["Name"] = "Lutful Hoque Prabal";
        Session["RoleName"] = "Unit Head-CBD";

        Session["Role"] = 23;

        Session["BranchCode"] = "Credit";





        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_UH_SME_Click(object sender, EventArgs e)
    {



        Session["DomainID"] = "nazrul@mblbd.com";

        Session["RoleName"] = "Unit Head-CMSME";
        Session["Name"] = "Nazrul Islam";

        Session["Role"] = 27;

        Session["BranchCode"] = "Credit";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_UH_Retail_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "rejoan@mblbd.com";

        Session["Name"] = "Rejoanul Hoque";

        Session["Role"] = 31;

        Session["RoleName"] = "Unit Head-Retail";

        Session["BranchCode"] = "Credit";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnCD_UH_Agri_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "sadek@mblbd.com";

        Session["Name"] = "A T M SADIQUSSALAM CHOWDHURY";

        Session["Role"] = 35;
        Session["RoleName"] = "Unit Head-Agri";

        Session["BranchCode"] = "Credit";


        Response.Redirect("Dashboard.aspx");
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        Session["BranchCode"] = "CAD";
        Session["DomainID"] = "raihan.reza@mblbd.com";

        Session["Name"] = "MD. RAIHAN REZA CHOWDHURY";

        Session["Role"] = 81;
        Session["RoleName"] = "Limit-Manager";


        Response.Redirect("Dashboard.aspx");
    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        Session["BranchCode"] = "CAD";
        Session["DomainID"] = "paritosh31@mblbd.com";

        Session["Name"] = "PARITOSH KUMAR DHAR";

        Session["Role"] = 83;
        Session["RoleName"] = "Unit Head-Limit Unit";


        Response.Redirect("Dashboard.aspx");
    }
    protected void Button6_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "IFTIKHAR AHMED CHOWDHURYashiqur.rahman@mblbd.com";


        Session["Name"] = "MD ASHIQUR RAHMAN";


        Session["Role"] = 97;

        Session["RoleName"] = "Admin";

        //Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";



        Response.Redirect("Dashboard.aspx");
    }
    protected void btnDHead_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "iftikhar.ahmed@mblbd.com";


        Session["Name"] = "	IFTIKHAR AHMED CHOWDHURY";


        Session["Role"] = 97;

        Session["RoleName"] = "Admin";


        Session["BranchCode"] = "CAD";

        //Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";

        Response.Redirect("Dashboard.aspx");

    }
    protected void btnHead_Click(object sender, EventArgs e)
    {
        Session["DomainID"] = "ashiqur.rahman@mblbd.com";


        Session["Name"] = "MD ASHIQUR RAHMAN";


        Session["Role"] = 99;

        Session["RoleName"] = "Admin";
        Session["BranchCode"] = "CAD";

        //Session["UserType"] = "CADMaker";

        //if (txtDomainID.Text == "cadmaker@mblbd.com")
        //    Session["UserType"] = "CADMaker";
        //if (txtDomainID.Text == "cadchecker@mblbd.com")
        //    Session["UserType"] = "CADChecker";


        Response.Redirect("Dashboard.aspx");
    }
}