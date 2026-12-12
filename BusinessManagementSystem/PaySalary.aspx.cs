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
    public partial class PaySalary : System.Web.UI.Page
    {
        DataTable dt = new DataTable();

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
                    calculateSalary();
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
                saveSalary();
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
            string qry = "select count(salaryID)+1 as salaryID from tbl_Salary";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idTxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void fetchEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select employeeID as ID, employeeName as Name, basicPay as 'Basic Pay' from tbl_Employee where employeeStatus = 1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }

        public void calculateSalary()
        {
            foreach (GridViewRow row in GridView1.Rows)
            {
                int basicPay = Convert.ToInt32(row.Cells[2].Text);

                TextBox allowanceTxt = (row.Cells[3].FindControl("allowanceTxt") as TextBox);
                int allowance = Convert.ToInt32(allowanceTxt.Text);

                TextBox accountBalanceTxt = (row.Cells[4].FindControl("accountBalanceTxt") as TextBox);
                int accountBalance = Convert.ToInt32(accountBalanceTxt.Text);

                TextBox advanceTxt = (row.Cells[5].FindControl("advanceTxt") as TextBox);
                int advance = Convert.ToInt32(advanceTxt.Text);

                int totalPay = basicPay + allowance - advance;

                Label lblTotal = (row.Cells[6].FindControl("lblTotalPaid") as Label);
                lblTotal.Text = totalPay.ToString();
            }
        }

        public void saveSalary()
        {
            MainClass.dbConnection.Open();
            string qry1 = "insert into tbl_Salary values ('" + idTxt.Text + "', '" + Convert.ToDateTime(dateTxt.Text).ToString("yyyy-MM-dd") + "', '" + monthTxt.Text + "', 1)";
            SqlCommand cmd1 = new SqlCommand(qry1, MainClass.dbConnection);
            cmd1.ExecuteNonQuery();
            foreach (GridViewRow row in GridView1.Rows)
            {
                TextBox allowanceTxt = (row.Cells[3].FindControl("allowanceTxt") as TextBox);

                TextBox accountBalanceTxt = (row.Cells[4].FindControl("accountBalanceTxt") as TextBox);

                TextBox advanceTxt = (row.Cells[5].FindControl("advanceTxt") as TextBox);

                Label lblTotal = (row.Cells[6].FindControl("lblTotalPaid") as Label);

                CheckBox status = (row.Cells[7].FindControl("CheckBox1") as CheckBox);

                if (status.Checked == true)
                {
                    string qry2 = "insert into tbl_SalaryDetails values ('" + idTxt.Text + "', '" + row.Cells[0].Text + "', '" + row.Cells[2].Text + "', '" + allowanceTxt.Text + "', '" + advanceTxt.Text + "', '" + lblTotal.Text + "')";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Salary', 'Salary Added Successfully.', 'success')", true);

            MainClass.dbConnection.Close();
        }

        protected void allowanceTxt_TextChanged(object sender, EventArgs e)
        {
            calculateSalary();
        }

        protected void accountBalanceTxt_TextChanged(object sender, EventArgs e)
        {
            calculateSalary();
        }

        protected void advanceTxt_TextChanged(object sender, EventArgs e)
        {
            calculateSalary();
        }
    }
}