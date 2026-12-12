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
    public partial class ViewCustomers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["userName"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                string role = Session["role"] as string;
                if (role != "Admin")
                {
                    // Redirect to Dashboard.aspx if not authorized
                    Response.Redirect("ErrorPage.aspx");
                }

                if (!IsPostBack)
                {
                    ShowCustomers();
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

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = GridView1.SelectedRow;

                IDHidden.Value = row.Cells[0].Text;
                nameTxtEdit.Text = row.Cells[1].Text;
                phoneTxtEdit.Text = row.Cells[2].Text;
                addressTxtEdit.Text = row.Cells[3].Text;
                balanceTxtEdit.Text = row.Cells[4].Text;
                creditTxtEdit.Text = row.Cells[5].Text;

                // Showing Update Modal
                ClientScript.RegisterStartupScript(this.GetType(), "ShowModalScript", "<script> showModal('updateModal'); </script>");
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
            try
            {
                if (e.CommandName == "cmdDelete")
                {
                    DeleteCustomer(e.CommandArgument.ToString());
                    ShowCustomers();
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
            try
            {
                AddCustomer();
                ClearData();
                ShowCustomers();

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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateCustomer(IDHidden.Value);
                ClearData();
                ShowCustomers();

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

        // Custom Methods

        DataTable dt = new DataTable();

        public void ShowCustomers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select customerID as ID, customerName as Name, customerPhone as Phone, customerAddress as Address, openingBalance as 'Opening Balance', maxcredit as 'Max Credit' from tbl_customers where customerStatus = 1";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();

                ViewState["dt"] = dt;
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

        public void AddCustomer()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "insert into tbl_customers values ((select COUNT(customerID)+1 from tbl_Customers), @name, @phone, @address, @openingbalance, @maxcredit, 1)";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", phoneTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@address", addressTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@openingbalance", balanceTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@maxcredit", creditTxt.Text.Trim());

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Customer', 'Customer Added Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Customer', 'Customer Could Not Be Added.', 'error')", true);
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

        public void UpdateCustomer(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Customers set customerName = @name, customerPhone = @phone, customerAddress = @address, openingBalance = @openingbalance, maxCredit = @maxcredit where customerID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", phoneTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@address", addressTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@openingbalance", balanceTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@maxcredit", creditTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Customer', 'Customer Updated Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Customer', 'Customer Could Not Be Updated.', 'error')", true);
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

        public void DeleteCustomer(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_customers set customerStatus = 0 where customerID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Customer', 'Customer Deleted Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Customer', 'Customer Could Not Be Deleted.', 'error')", true);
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

        public void ClearData()
        {
            nameTxt.Text = nameTxtEdit.Text = string.Empty;
            phoneTxt.Text = phoneTxtEdit.Text = string.Empty;
            addressTxt.Text = addressTxtEdit.Text = string.Empty;
            balanceTxt.Text = balanceTxtEdit.Text = string.Empty;
            creditTxt.Text = creditTxtEdit.Text = string.Empty;
        }
    }
}