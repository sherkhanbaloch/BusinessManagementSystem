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
    public partial class SupplierLedger : System.Web.UI.Page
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
                    LoadSuppliers();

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

        protected void supplierDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CustomerLedgerBalance where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", supplierDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                phoneTxt.Text = dt.Rows[0]["Phone"].ToString();
                addressTxt.Text = dt.Rows[0]["Address"].ToString();
                balanceTxt.Text = dt.Rows[0]["Balance"].ToString();
                MainClass.dbConnection.Close();

                //fetchLedger();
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

        public void LoadSuppliers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_SupplierLedgerBalance";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                supplierDDL.DataSource = dt;
                supplierDDL.DataTextField = "Name";
                supplierDDL.DataValueField = "ID";
                supplierDDL.DataBind();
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
            string qry = " declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from tbl_SupplierLedger where SupplierID = '" + supplierDDL.SelectedValue + "' and ledgerDate between @fromMonth and GETDATE()";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["ledgerDebit"]);
                int credit = Convert.ToInt32(reader["ledgerCredit"]);
                balance += credit - debit;

                dt.Rows.Add(reader["ledgerDate"], reader["ledgerDescription"], reader["ledgerDebit"], reader["ledgerCredit"], balance);
            }

            ViewState["table"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            MainClass.dbConnection.Close();
        }

        public void fetchLedgerProcedure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_SupplierLedger '" + supplierDDL.SelectedValue + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }
    }
}