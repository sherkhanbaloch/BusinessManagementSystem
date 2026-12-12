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
    public partial class PaidBalances : System.Web.UI.Page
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
                    fetchPaidList();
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

        protected void searchTxt_TextChanged(object sender, EventArgs e)
        {

        }

        protected void suppliersDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_SupplierRemaining where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", suppliersDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                phoneTxt.Text = dt.Rows[0]["Phone"].ToString();
                addressTxt.Text = dt.Rows[0]["Address"].ToString();
                balanceTxt.Text = dt.Rows[0]["Remaining Balance"].ToString();
                MainClass.dbConnection.Close();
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

        DataTable dt = new DataTable();

        protected void btnSave_Click(object sender, EventArgs e)
        {
            addPayBalance();
            fetchPaidList();
        }

        public void LoadSuppliers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_SupplierRemaining;";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                suppliersDDL.DataSource = dt;
                suppliersDDL.DataTextField = "Name";
                suppliersDDL.DataValueField = "ID";
                suppliersDDL.DataBind();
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

        public void addPayBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_PaySupplier values ((select count(payID)+1 as ID from tbl_PaySupplier), '" + suppliersDDL.SelectedValue + "', '" + dateTxt.Text + "', '" + amountTxt.Text + "', '" + descriptionTxt.Text + "', '" + methodDDL.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        public void fetchPaidList()
        {
            MainClass.dbConnection.Open();
            string qry = "select p.payID as ID, s.supplierName as [Name], payDate as [Date], payAmount as Amount, payDescription as [Description], payMethod as [Pay Method] from tbl_PaySupplier as P inner join tbl_suppliers as S on S.supplierID = P.supplierID";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }
    }
}