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
    public partial class ViewProducts : System.Web.UI.Page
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
                    ShowProducts();
                    LoadCategories();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                AddProduct();
                ClearData();
                ShowProducts();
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

                // Check if a row is selected
                if (GridView1.SelectedIndex >= 0)
                {
                    GridViewRow row = GridView1.SelectedRow;

                    // Check if DataKeys is not null and contains the selected row's data
                    if (GridView1.DataKeys != null && GridView1.DataKeys.Count > row.RowIndex)
                    {
                        IDHidden.Value = row.Cells[0].Text;
                        nameTxtEdit.Text = row.Cells[1].Text;
                        barcodeTxtEdit.Text = row.Cells[2].Text;
                        categoryDDLEdit.SelectedValue = GridView1.DataKeys[row.RowIndex]["CategoryID"].ToString(); ;
                        categoryDDLEdit.SelectedItem.Text = row.Cells[4].Text;
                        purchaseTxtEdit.Text = row.Cells[5].Text;
                        saleTxtEdit.Text = row.Cells[6].Text;
                        stockTxtEdit.Text = row.Cells[7].Text;

                        // Showing Update Modal
                        ClientScript.RegisterStartupScript(this.GetType(), "ShowModalScript", "<script> showModal('updateModal'); </script>");
                    }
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

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "cmdDelete")
                {
                    DeleteProduct(e.CommandArgument.ToString());
                    ShowProducts();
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateProduct(IDHidden.Value);
                ClearData();
                ShowProducts();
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
        DataTable dt = new DataTable();

        public void ShowProducts()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select p.productId as ID, p.productName as [Name], p.barCode as 'Bar Code',  c.CategoryID, c.categoryName as Category, p.purchaseRate as [Purchase Rate], p.saleRate as [Sale Rate], p.openingStock as [Opening Stock] from tbl_Products as p inner join tbl_Category as c on c.categoryID = p.categoryID where p.productStatus = 1";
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

        public void AddProduct()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "insert into tbl_Products values ((select COUNT(productID)+1 from tbl_Products), @name, @barcode, @categoryid, @purchaserate, @salerate, @openingstock, 1)";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@barcode", barcodeTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@categoryid", categoryDDL.SelectedValue);
                cmd.Parameters.AddWithValue("@purchaserate", purchaseTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@salerate", saleTxt.Text.Trim());
                cmd.Parameters.AddWithValue("@openingstock", stockTxt.Text.Trim());

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Product', 'Product Added Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Product', 'Product Could Not Be Added.', 'error')", true);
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

        public void UpdateProduct(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Products set productName = @name, barCode= @barcode, categoryID = @categoryid, purchaseRate = @purchaserate, saleRate = @saleRate, openingStock =  @openingstock where productID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@name", nameTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@barcode", barcodeTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@categoryid", categoryDDLEdit.SelectedValue);
                cmd.Parameters.AddWithValue("@purchaserate", purchaseTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@salerate", saleTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@openingstock", stockTxtEdit.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Product', 'Product Updated Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Product', 'Product Could Not Be Updated.', 'error')", true);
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

        public void DeleteProduct(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Products set productStatus = 0 where productID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Product', 'Product Deleted Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete Product', 'Product Could Not Be Deleted.', 'error')", true);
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
            barcodeTxt.Text = barcodeTxtEdit.Text = string.Empty;
            categoryDDL.ClearSelection();
            categoryDDLEdit.ClearSelection();
            purchaseTxt.Text = purchaseTxtEdit.Text = string.Empty;
            saleTxt.Text = saleTxtEdit.Text = string.Empty;
            stockTxt.Text = stockTxtEdit.Text = string.Empty;
        }

        public void LoadCategories()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from tbl_Category where categoryStatus = 1";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                categoryDDL.DataSource = categoryDDLEdit.DataSource = dt;
                categoryDDL.DataTextField = categoryDDLEdit.DataTextField = "categoryName";
                categoryDDL.DataValueField = categoryDDLEdit.DataValueField = "categoryID";
                categoryDDL.DataBind();
                categoryDDLEdit.DataBind();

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