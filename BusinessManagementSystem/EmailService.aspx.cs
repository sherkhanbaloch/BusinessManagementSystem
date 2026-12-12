using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BusinessManagementSystem
{
    public partial class EmailService : System.Web.UI.Page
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
                    loadEmailDetails();
                    receiveEmail();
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
                sendEmail();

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
                emailTxt.Text = subjectTxt.Text = messageTxt.Text = attachmentTxt.Text = "";

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        string mailSmtp, fromMailAddress, userPassword = "";

        public void loadEmailDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select mailSmtp, mailEmailAddress, mailPassword from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                mailSmtp = dt.Rows[0]["mailSmtp"].ToString();
                fromMailAddress = dt.Rows[0]["mailEmailAddress"].ToString();
                userPassword = dt.Rows[0]["mailPassword"].ToString();
            }
            MainClass.dbConnection.Close();
        }

        public void sendEmail()
        {
            try
            {
                MailMessage mailMessage = new MailMessage(fromMailAddress, emailTxt.Text, subjectTxt.Text, messageTxt.Text);

                if (attachmentTxt.Text != "")
                {
                    mailMessage.Attachments.Add(new Attachment(attachmentTxt.Text.ToString()));
                }

                SmtpClient smtpClient = new SmtpClient(mailSmtp);

                // Port Number: 587 or 465 or 25
                smtpClient.Port = 587;

                smtpClient.Credentials = new NetworkCredential(fromMailAddress, userPassword);

                smtpClient.EnableSsl = true;

                smtpClient.Send(mailMessage);

                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Sent Email', 'Email Has Been Sent To: '" + emailTxt.Text + "'' , 'success')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        public void receiveEmail()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("Subject", typeof(string));
            dt.Columns.Add("Message", typeof(string));
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

    }
}