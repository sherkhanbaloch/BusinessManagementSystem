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
    public partial class Dashboard1 : System.Web.UI.Page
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
                    Image1.ImageUrl = Login.userImage.ToString();
                    lblLoginTime.Text = Login.userLoginDateTime.ToString();
                    lblLastLogin.Text = Login.userLastLogin.ToString();

                    countCustomers();
                    countProducts();
                    countSuppliers();
                    countEmployees();
                    countCompanies();
                    countCategories();
                    countUsers();

                    todaySale();
                    todayPuchased();
                    todayReceived();
                    todayPaidBalance();
                    todayCredit();
                    todayDebit();
                    todayTransactions();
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

        // Custom Methods

        public void countCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountCustomers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalCustomers.Text = dt.Rows[0][0].ToString();
            lblCustomerBalance.Text = dt.Rows[1][0].ToString();
            lblActiveCustomers.Text = dt.Rows[2][0].ToString();
            lblDeactiveCustomers.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }
        public void countProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountProducts";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalProducts.Text = dt.Rows[0][0].ToString();
            lblOutofStock.Text = dt.Rows[1][0].ToString();
            lblNearExpiry.Text = dt.Rows[2][0].ToString();
            lblExpired.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void countSuppliers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountSuppliers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalSupplier.Text = dt.Rows[0][0].ToString();
            lblSupplierBalance.Text = dt.Rows[1][0].ToString();
            lblActiveSuppliers.Text = dt.Rows[2][0].ToString();
            lblDeactiveSuppliers.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }
        public void countEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountEmployees";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalEmployee.Text = dt.Rows[0][0].ToString();
            lblEmployeeSalary.Text = dt.Rows[1][0].ToString();
            lblPresentEmployee.Text = dt.Rows[2][0].ToString();
            int absent = Convert.ToInt32(dt.Rows[0][0].ToString()) - Convert.ToInt32(dt.Rows[2][0].ToString());
            lblAbsentEmployee.Text = absent.ToString();
            MainClass.dbConnection.Close();
        }

        public void countCompanies()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(companyID) as Companies from tbl_Company where companyStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCompanies.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void countCategories()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(categoryID) as Categories from tbl_Category where categoryStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCategories.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }


        public void countUsers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountUsers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblUsers.Text = dt.Rows[0][0].ToString();
            lblActiveUsers.Text = dt.Rows[1][0].ToString();
            lblDeactiveUsers.Text = dt.Rows[2][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void todaySale()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(netAmount), 0) as todaySale from tbl_Bill where Format(billDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblSaleToday.Text = dt.Rows[0]["todaySale"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayPuchased()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(netAmount), 0) as todayPurchased from tbl_Purchase where Format(purchaseDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblPurchasedToday.Text = dt.Rows[0]["todayPurchased"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayReceived()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(receivedAmount), 0) as todayReceived from tbl_CustomerReceived where Format(receivedDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblReceivedToday.Text = dt.Rows[0]["todayReceived"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayPaidBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(payAmount), 0) as todayPaid from tbl_PaySupplier where Format(payDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblPaidToday.Text = dt.Rows[0]["todayPaid"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayCredit()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(Credit), 0) as todayCredit from vw_Cashbook where Format(Date, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCreditToday.Text = dt.Rows[0]["todayCredit"].ToString();
            MainClass.dbConnection.Close();
        }


        public void todayDebit()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(Debit), 0) as todayDebit from vw_Cashbook where Format(Date, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblDebitToday.Text = dt.Rows[0]["todayDebit"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayTransactions()
        {
            int transactions = Convert.ToInt32(lblSaleToday.Text) + Convert.ToInt32(lblPurchasedToday.Text) + Convert.ToInt32(lblReceivedToday.Text) + Convert.ToInt32(lblPaidToday.Text);
            lblTransaction.Text = transactions.ToString();
        }

    }
}