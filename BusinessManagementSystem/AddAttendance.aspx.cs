using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BusinessManagementSystem
{
    public partial class AddAttendance : System.Web.UI.Page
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
                    fetchID();
                    fetchEmployees();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                addAttendance();
                fetchID();
                fetchEmployees();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
        }


        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(attendanceID)+1 as ID from tbl_Attendance";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idTxt.Text = dt.Rows[0]["ID"].ToString();
            MainClass.dbConnection.Close();
        }

        public void fetchEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select employeeID as ID, employeeName as Name, employeeCNIC as CNIC, employeePhone as Phone, employeeAddress as Address from tbl_Employee where employeeStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }

        public void addAttendance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Attendance values ('" + idTxt.Text + "', '" + dateTxt.Text + "')";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();

            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox status = (row.Cells[5].FindControl("CheckBox1") as CheckBox);

                if (status.Checked == true)
                {
                    string qry2 = "insert into tbl_AttendanceDetails values ('" + idTxt.Text + "', '" + row.Cells[0].Text + "')";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Attendance', 'Attendance Added Successfully.', 'success')", true);

            MainClass.dbConnection.Close();
        }

        int total = 0;
        int present = 0;
        int absent = 0;

        public void calculatePresentAbsent()
        {
            // Method 02
            foreach (GridViewRow row in GridView1.Rows)
            {
                total++;

                CheckBox status = (row.Cells[5].FindControl("CheckBox1") as CheckBox);

                if (status.Checked == true)
                {
                    present++;
                }
                else if (status.Checked == true)
                {
                    absent++;
                }
            }
            //presenttxt.Text = present.ToString();
            //absenttxt.Text = absent.ToString();
            //MessageBox.Show("Total: " + total + "\n" + " Present: " + total + "\n" + " Absent: " + total);

        }
    }
}