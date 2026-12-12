using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BusinessManagementSystem
{
    public partial class ViewAttendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["userName"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            fetchAttendance();
        }

        public void fetchAttendance()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ViewAttendance where Date = @date";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.SelectCommand.Parameters.AddWithValue("@date", Convert.ToDateTime(dateTxt.Text).ToString("dd-MMM-yyyy"));
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }
    }
}