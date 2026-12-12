using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BusinessManagementSystem
{
    public partial class SMSService : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["userName"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                if (!IsPostBack)
                {
                    loadSMSDetails();
                    receiveSMS();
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

        protected void accountDDL_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string MyApiKey = "923150346814-59efb85e-736a-4406-b26c-681ce648033f";
                string toNumber = phoneTxt.Text;
                string Masking = defaultSMSTitle;
                string MessageText = messageTxt.Text;
                string jsonResponse = SendSMS(Masking, toNumber, MessageText, "923150346814", "afaquejaansendpk");
                Console.Write(jsonResponse);

                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Sent SMS', 'SMS Sent To: '" + phoneTxt.Text + "'', 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                phoneTxt.Text = messageTxt.Text = "";

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        string defaultSMSTitle = "";
        public void loadSMSDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select defaultSMSTitle from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                defaultSMSTitle = dt.Rows[0]["defaultSMSTitle"].ToString();
            }
            MainClass.dbConnection.Close();
        }


        public static string SendSMS(string Masking, string toNumber, string MessageText, string MyUsername, string MyPassword)
        {
            String URI = "https://sendpk.com" +
            "/api/sms.php?" +
            "api_key=" + "923150346814-59efb85e-736a-4406-b26c-681ce648033f" +
            "&sender=" + Masking +
            "&mobile=" + toNumber +
            "&message=" + Uri.UnescapeDataString(MessageText); // Visual Studio 10-15

            //"//&message=" + System.Net.WebUtility.UrlEncode(MessageText);// Visual Studio 12
            try
            {
                WebRequest req = WebRequest.Create(URI);
                WebResponse resp = req.GetResponse();
                var sr = new System.IO.StreamReader(resp.GetResponseStream());
                return sr.ReadToEnd().Trim();
            }
            catch (WebException ex)
            {
                var httpWebResponse = ex.Response as HttpWebResponse;
                if (httpWebResponse != null)
                {
                    switch (httpWebResponse.StatusCode)
                    {
                        case HttpStatusCode.NotFound:
                            return "404:URL not found :" + URI;
                            break;
                        case HttpStatusCode.BadRequest:
                            return "400:Bad Request";
                            break;
                        default:
                            return httpWebResponse.StatusCode.ToString();
                    }
                }
            }
            return null;
        }

        public void receiveSMS()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("Message", typeof(string));
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}