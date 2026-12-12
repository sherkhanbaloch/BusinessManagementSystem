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
    public partial class ReceiveBalance : System.Web.UI.Page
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

                    fetchReceivedList();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            addCustomerBalance();
            fetchReceivedList();
        }

        protected void searchTxt_TextChanged(object sender, EventArgs e)
        {

        }

        DataTable dt = new DataTable();
        protected void customerDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CustomerRemaining where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", customerDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                phoneTxt.Text = dt.Rows[0]["Phone"].ToString();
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

        public void LoadCustomers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_CustomerRemaining";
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

        public void addCustomerBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_CustomerReceived values ((select count(receivedID)+1 as ID from tbl_CustomerReceived), '" + customerDDL.SelectedValue + "', '" + dateTxt.Text + "', '" + balanceTxt.Text + "', '" + amountTxt.Text + "', '" + descriptionTxt.Text + "', '" + methodDDL.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        public void fetchReceivedList()
        {
            MainClass.dbConnection.Open();
            string qry = "select receivedID as ID, tbl_customers.customerName as [Name], receivedDate as [Date], previousBalance as 'Previous Amount', receivedAmount as 'Received Amount', receivedDescription as [Description], receivedMethod as [Receive Method] from tbl_CustomerReceived inner join tbl_customers on tbl_customers.customerID = tbl_CustomerReceived.customerID";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            MainClass.dbConnection.Close();
        }
    }
}