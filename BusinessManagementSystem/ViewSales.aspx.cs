using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection.Emit;

namespace BusinessManagementSystem
{
    public partial class ViewSales : System.Web.UI.Page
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
                    fetchAllBills();
                    totalAmount();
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
                dt.DefaultView.RowFilter = string.Format("[Customer Name] LIKE '%" + searchTxt.Text + "%'", searchTxt.Text);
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

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("AddSales.aspx?id=" + GridView1.Rows[GridView1.SelectedIndex].Cells[0].Text);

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

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        public static string billID;

        // Methods Starts Here:
        public void fetchAllBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_ViewBills";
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

        public void todayBills()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "declare @today as date = getdate() select * from vw_ViewBills where[Bill Date] = @today";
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
                string qry = "declare @yesterday as date = DATEADD(DAY,-1,GETDATE()) select * from vw_ViewBills where [Bill Date] = @yesterday";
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
                string qry = "declare @fromWeek as date =  DATEADD(WEEK,-1,GETDATE()) select * from vw_ViewBills where [Bill Date] between @fromWeek and GETDATE()";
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
                string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_ViewBills where [Bill Date] between @fromMonth and GETDATE()";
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
                string qry = "declare @fromYear as date = Format(GETDATE(), 'yyyy') + '-01-01' select * from vw_ViewBills where [Bill Date] between @fromYear and GETDATE()";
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
                string qry = "select * from vw_ViewBills where [Bill Date] between '" + fromDateTxt.Text + "' and '" + toDateTxt.Text + "'";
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

        int sum;
        public void totalAmount()
        {
            try
            {

                totalAmountTxt.Text = string.Empty;

                sum = 0;

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    sum += Convert.ToInt32(GridView1.Rows[i].Cells[5].Text);
                }

                totalAmountTxt.Text = sum.ToString();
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (filterDDL.SelectedItem.ToString() == "All")
                {
                    dt.Clear();
                    fetchAllBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "Today")
                {
                    todayBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "Yesterday")
                {
                    yesterdayBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Week")
                {
                    thisWeekBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Month")
                {
                    thisMonthBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "This Year")
                {
                    thisYearBills();
                    totalAmount();
                }

                else if (filterDDL.SelectedItem.ToString() == "Date Wise")
                {
                    dateWiseFilter();
                    totalAmount();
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
    }
}