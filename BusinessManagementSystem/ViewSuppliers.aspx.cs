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
    public partial class ViewSuppliers : System.Web.UI.Page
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
                    ShowSuppliers();
                    LoadCompanies();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                AddSupplier();
                ClearData();
                ShowSuppliers();

                Response.Redirect("ViewSuppliers.aspx");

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
                UpdateSupplier(supplierID);
                ClearData();
                ShowSuppliers();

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

        public static string supplierID;

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {

                supplierID = e.CommandArgument.ToString();

                if (e.CommandName == "cmdEdit")
                {
                    // Getting Data From Data Table of Repeater
                    Label lblID = (Label)e.Item.FindControl("LabelID");
                    Label lblName = (Label)e.Item.FindControl("LabelName");
                    HiddenField hidCategoryID = (HiddenField)e.Item.FindControl("hidCompanyID");
                    Label lblCompany = (Label)e.Item.FindControl("LabelCompany");
                    Label lblPhone = (Label)e.Item.FindControl("LabelPhone");
                    Label lblAddress = (Label)e.Item.FindControl("LabelAddress");
                    Label lblOpeningBalance = (Label)e.Item.FindControl("LabelOpeningBalance");

                    // Setting That Data Into Text Boxes of Update Modal
                    nameTxtEdit.Text = lblName.Text;
                    companyDDLEdit.SelectedValue = hidCategoryID.Value;
                    companyDDLEdit.SelectedItem.Text = lblCompany.Text;
                    phoneTxtEdit.Text = lblPhone.Text;
                    addressTxtEdit.Text = lblAddress.Text;
                    balanceTxtEdit.Text = lblOpeningBalance.Text;

                    // Showing Update Modal
                    ClientScript.RegisterStartupScript(this.GetType(), "ShowModalScript", "<script> showModal('updateModal'); </script>");
                }
                else if (e.CommandName == "cmdDelete")
                {
                    DeleteSupplier(supplierID);
                    ShowSuppliers();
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
        public void ShowSuppliers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select s.supplierID as ID, s.supplierName as Name, s.companyID as [Company ID], c.companyName as Company, s.supplierPhone as Phone, s.supplierAddress as Address, s.openingBalance as [Opening Balance] from tbl_Suppliers as s inner join tbl_Company as c on c.companyID = s.companyID where s.supplierStatus = 1";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                Repeater1.DataSource = dt;
                Repeater1.DataBind();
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

        public void AddSupplier()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "insert into tbl_suppliers values ((select COUNT(supplierID)+1 from tbl_Suppliers), @name, @companyID, @phone, @address, @openingbalance, 1)";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@companyID", companyDDL.SelectedValue);
                cmd.Parameters.AddWithValue("@phone", phoneTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@address", addressTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@openingbalance", balanceTxt.Text.Trim());

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Supplier', 'Supplier Added Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Supplier', 'Supplier Could Not Be Added.', 'error')", true);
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

        public void UpdateSupplier(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Suppliers set supplierName = @name, companyID  = @companyID, supplierPhone = @phone, supplierAddress = @address, openingBalance = @openingbalance where supplierID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@companyID ", companyDDLEdit.SelectedValue);
                cmd.Parameters.AddWithValue("@phone", phoneTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@address", addressTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@openingbalance", balanceTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Supplier', 'Supplier Updated Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Supplier', 'Supplier Could Not Be Updated.', 'error')", true);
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

        public void DeleteSupplier(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Suppliers set supplierStatus = 0 where supplierID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Supplier', 'Supplier Deleted Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Supplier', 'Supplier Could Not Be Deleted.', 'error')", true);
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
            companyDDL.ClearSelection();
            companyDDLEdit.ClearSelection();
        }

        public void LoadCompanies()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from tbl_Company where companyStatus = 1";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                companyDDL.DataSource = companyDDLEdit.DataSource = dt;
                companyDDL.DataTextField = companyDDLEdit.DataTextField = "companyName";
                companyDDL.DataValueField = companyDDLEdit.DataValueField = "companyID";
                companyDDL.DataBind();
                companyDDLEdit.DataBind();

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
    }
}