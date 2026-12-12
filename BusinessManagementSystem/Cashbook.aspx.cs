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
    public partial class Cashbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["username"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                if (!IsPostBack)
                {
                    fetchcCashbook();
                    calculateBalance();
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

        DataTable dt = new DataTable();

        protected void searchTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt = (DataTable)ViewState["dt"];
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + searchTxt.Text + "%'", searchTxt.Text);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception','" + ex.Message + "','error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (filterDDL.SelectedItem.ToString() == "All")
                {
                    dt.Clear();
                    fetchcCashbook();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "Today")
                {
                    todayBills();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "Yesterday")
                {
                    yesterdayBills();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Week")
                {
                    thisWeekBills();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Month")
                {
                    thisMonthBills();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Year")
                {
                    thisYearBills();
                    calculateBalance();
                }

                else if (filterDDL.SelectedItem.ToString() == "Date Wise")
                {
                    dateWiseFilter();
                    calculateBalance();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception','" + ex.Message + "','error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        // Methods Starts Here:
        public void fetchcCashbook()
        {
            try
            {
                MainClass.dbConnection.Open();
                //string qry = "select transactionID as 'Transaction ID', accountName as 'Account Name', cashbookDescription as 'Description', cashbookDate as 'Date', cashbookDebit as 'Debit', cashbookCredit as 'Credit' from tbl_Cashbook";
                string qry2 = "select * from vw_Cashbook where Debit > 0 or Credit > 0 order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void fetchcCashbookWithAccountName()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CashbookWithAccountName where Debit > 0 or Credit > 0 order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void fetchcCashbookWithCashAccount()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry2 = "select * from vw_CashbookWithCashAccount where Debit > 0 or Credit > 0 order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void calculateBalance()
        {
            try
            {
                int debit = 0;
                int credit = 0;

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    debit += Convert.ToInt32(GridView1.Rows[i].Cells[4].Text);
                    credit += Convert.ToInt32(GridView1.Rows[i].Cells[5].Text);
                }
                debitTxt.Text = debit.ToString();
                creditTxt.Text = credit.ToString();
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

        public void todayBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "declare @today as date = getdate() select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') = @today order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void yesterdayBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "declare @yesterday as date = DATEADD(DAY,-1,GETDATE()) select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') = @yesterday order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void thisWeekBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "declare @fromWeek as date =  DATEADD(WEEK,-1,GETDATE()) select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromWeek and GETDATE() order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void thisMonthBills()
        {
            try
            {

                MainClass.dbConnection.Open();
                string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromMonth and GETDATE() order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void thisYearBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "declare @fromYear as date = Format(GETDATE(), 'yyyy') + '-01-01' select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromYear and GETDATE() order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        public void dateWiseFilter()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Clear();
                MainClass.dbConnection.Open();
                string qry = "select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between '" + fromDateTxt.Text + "' and '" + toDateTxt.Text + "' order by Date asc";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
                MainClass.dbConnection.Close();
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

        protected void typeDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (typeDDL.SelectedItem.ToString() == "Fully Detailed")
                {
                    dt.Clear();
                    fetchcCashbook();
                    calculateBalance();
                }
                else if (typeDDL.SelectedItem.ToString() == "With Account Name")
                {
                    dt.Clear();
                    fetchcCashbookWithAccountName();
                    calculateBalance();
                }
                else if (typeDDL.SelectedItem.ToString() == "With Cash Account")
                {
                    dt.Clear();
                    fetchcCashbookWithCashAccount();
                    calculateBalance();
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
    }
}
