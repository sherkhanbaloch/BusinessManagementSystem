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
    public partial class CustomerLedger : System.Web.UI.Page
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
                    LoadCustomers();

                    dt.Columns.Add("Date", typeof(string));
                    dt.Columns.Add("Description", typeof(string));
                    dt.Columns.Add("Debit", typeof(int));
                    dt.Columns.Add("Credit", typeof(int));
                    dt.Columns.Add("Balance", typeof(int));

                    ViewState["table"] = dt;

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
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

        protected void customerDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CustomerLedgerBalance where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", customerDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                phoneTxt.Text = dt.Rows[0]["Phone"].ToString();
                addressTxt.Text = dt.Rows[0]["Address"].ToString();
                balanceTxt.Text = dt.Rows[0]["Balance"].ToString();
                MainClass.dbConnection.Close();

                // fetchLedger();
                fetchLedgerProcedure();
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

        public void LoadCustomers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CustomerLedgerBalance";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                customerDDL.DataSource = dt;
                customerDDL.DataTextField = "Name";
                customerDDL.DataValueField = "ID";
                customerDDL.DataBind();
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

        public void fetchLedger()
        {
            dt = ViewState["table"] as DataTable;

            int balance = Convert.ToInt32(balanceTxt.Text);

            MainClass.dbConnection.Open();
            string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_CustomerLedger where [Customer ID] = '" + customerDDL.SelectedValue + "' and Date between @fromMonth and GETDATE() order by Date asc";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["Debit"]);
                int credit = Convert.ToInt32(reader["Credit"]);
                balance += debit - credit;

                dt.Rows.Add(reader["Date"], reader["Description"], reader["Debit"], reader["Credit"], balance);
            }

            ViewState["table"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            MainClass.dbConnection.Close();
        }

        public void fetchLedgerProcedure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_CustomerLedger '" + customerDDL.SelectedValue + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }
    }
}