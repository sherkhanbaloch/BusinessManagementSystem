using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ASPSnippets.GoogleAPI;
using System.Web.Script.Serialization;
using System.Reflection.Emit;
using System.Web.Security;
using System.Text;

namespace BusinessManagementSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // For Destroy Session.
                    //  Session.Abandon();

                    if (Request.Cookies["username"] != null)
                    {
                        userNameTxt.Text = Request.Cookies["username"].Value.ToString();
                    }
                    if (Request.Cookies["password"] != null)
                    {
                        // Decrypting Password
                        string ecryptedPassword = Request.Cookies["password"].Value.ToString();
                        byte[] b = Convert.FromBase64String(ecryptedPassword);
                        string decryptPassword = ASCIIEncoding.ASCII.GetString(b);

                        passwordTxt.Text = decryptPassword;
                    }
                    if (Request.Cookies["username"] != null && Request.Cookies["password"] != null)
                    {
                        rememberMeChk.Checked = true;
                    }
                }

                // Google Auth Here.

                if (!IsPostBack)
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["code"]))
                    {
                        string code = Request.QueryString["code"];
                        string json = GoogleConnect.Fetch("me", code);
                        GoogleProfile profile = new JavaScriptSerializer().Deserialize<GoogleProfile>(json);

                        Session["id"] = profile.Id;
                        Session["userName"] = profile.DisplayName;
                        Session["email"] = profile.Emails.Find(email => email.Type == "account").Value;
                        Session["imageURL"] = profile.Image.Url;

                        Response.Redirect("Dashboard.aspx");
                    }
                    if (Request.QueryString["error"] == "access_denied")
                    {
                        ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "alert('Access denied.')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                userLogIn();
                addLoginDetails();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }
        protected void btnGoogleSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                GoogleConnect.Authorize("profile", "email");
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        // Custom Methods

        public static string userImage, userLoginDateTime, userLastLogin = "";
        public void userLogIn()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from tbl_Users where userRole = @role and userName = @username and userPassword = @password and userStatus = 1";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@role", roleDDL.SelectedItem.Text);
                da.SelectCommand.Parameters.AddWithValue("@username", userNameTxt.Text.Trim());
                da.SelectCommand.Parameters.AddWithValue("@password", passwordTxt.Text.Trim());
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    if (rememberMeChk.Checked == true)
                    {
                        Response.Cookies["username"].Value = userNameTxt.Text;
                        Response.Cookies["username"].Expires = DateTime.Now.AddDays(2);

                        // Encrypting Cookies
                        byte[] b = ASCIIEncoding.ASCII.GetBytes(passwordTxt.Text);
                        string ecryptedPassword = Convert.ToBase64String(b);

                        Response.Cookies["password"].Value = ecryptedPassword;
                        Response.Cookies["password"].Expires = DateTime.Now.AddDays(2);
                    }
                    else
                    {
                        Response.Cookies["username"].Expires = DateTime.Now.AddDays(-2);
                        Response.Cookies["password"].Expires = DateTime.Now.AddDays(-2);
                    }


                    Session["id"] = dt.Rows[0]["userID"].ToString();
                    Session["userName"] = dt.Rows[0]["userName"].ToString();
                    Session["role"] = dt.Rows[0]["userRole"].ToString();
                    Session["password"] = dt.Rows[0]["userPassword"].ToString();

                    userImage = dt.Rows[0]["userImageURL"].ToString();
                    userLoginDateTime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");

                    // Authentication successful
                    //FormsAuthentication.RedirectFromLoginPage(userNameTxt.Text, false);

                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Login Failed.', 'Invalid User Name or Password.', 'error')", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        public void addLoginDetails()
        {
            MainClass.dbConnection.Open();
            // For Insertion New Record
            string qry = "insert into tbl_LoginDetails values ('" + Session["id"].ToString() + "', '" + userLoginDateTime + "')";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();

            // For Retrive Same Record
            string qry2 = "select Top 2 loginID, userID, format(loginDate, 'dd-MMM-yyyy hh:mm:ss tt') as loginDate from tbl_LoginDetails where userID = '" + Session["id"].ToString() + "' order by loginID desc";
            SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                userLastLogin = dt.Rows[1]["loginDate"].ToString();
            }
            else
            {
                userLastLogin = "No Previous Login Record Found.";
            }
            MainClass.dbConnection.Close();
        }

        // Customm Classes
        public class GoogleProfile
        {
            public string Id { get; set; }
            public string DisplayName { get; set; }
            public Image Image { get; set; }
            public List<Email> Emails { get; set; }
            public string Gender { get; set; }
            public string ObjectType { get; set; }
        }

        public class Email
        {
            public string Value { get; set; }
            public string Type { get; set; }
        }

        public class Image
        {
            public string Url { get; set; }
        }

    }
}