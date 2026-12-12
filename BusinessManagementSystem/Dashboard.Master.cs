using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Web.UI;

namespace BusinessManagementSystem
{
    public partial class Dashboard : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UpdateCounter();
            FindView();
        }

        public void FindView()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_ViewCounter";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            lblCount.Text = ds.Tables[0].Rows[0]["ViewCount"].ToString();
            MainClass.dbConnection.Close();
        }

        public void UpdateCounter()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_ViewCounter set ViewCount = ViewCount+1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        protected void btnCalculator_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(@"C:\Windows\System32\calc.exe");
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        protected void btnKeyBoard_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("C:\\Windows\\System32\\osk.exe");
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }
    }
}