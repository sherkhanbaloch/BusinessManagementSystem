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
    public partial class AddPurchases : System.Web.UI.Page
    {

        DataTable dt = new DataTable();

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
                    fetchID();
                    fetchBatchID();
                    fetchSuppliers();
                    fetchProducts();

                    dt.Columns.Add("Product ID", typeof(int));
                    dt.Columns.Add("Product Name", typeof(string));
                    dt.Columns.Add("Batch ID", typeof(int));
                    dt.Columns.Add("Purchase Rate", typeof(int));
                    dt.Columns.Add("Sale Rate", typeof(int));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("Discount", typeof(int));
                    dt.Columns.Add("Amount", typeof(int));
                    dt.Columns.Add("Expiry Date", typeof(string));

                    ViewState["table"] = dt;

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }

                if (Request.QueryString["id"] != null)
                {
                    invoiceIDTxt.Text = Request.QueryString["id"].ToString();
                    btnSave.Text = "Update Invoice";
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

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                dt = (DataTable)ViewState["table"];

                dt.Rows.Add(productDDL.SelectedValue, productDDL.SelectedItem.Text, batchTxt.Text, prateTxt.Text, srateTxt.Text, quantityTxt.Text, productDiscountTxt.Text, (Convert.ToInt32(srateTxt.Text) * Convert.ToInt32(quantityTxt.Text) - Convert.ToInt32(productDiscountTxt.Text)), expiryTxt.Text);

                ViewState["table"] = dt;
                GridView1.DataSource = dt;
                GridView1.DataBind();

                totalAmount();

                productDDL.SelectedIndex = -1;
                barcodeTxt.Text = string.Empty;
                categoryTxt.Text = string.Empty;
                prateTxt.Text = string.Empty;
                srateTxt.Text = string.Empty;
                stockTxt.Text = string.Empty;
                quantityTxt.Text = string.Empty;
                productDiscountTxt.Text = string.Empty;

                int batchID = Convert.ToInt32(batchTxt.Text);
                batchID++;
                batchTxt.Text = batchID.ToString();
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
                if (btnSave.Text == "Save Invoice")
                {
                    SaveBill();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Success', 'Invoice Saved.', 'success')", true);
                }
                else if (btnSave.Text == "Update Invoice")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Success', 'Invoice Updated.', 'success')", true);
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

        protected void productDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select ID, [Name], [Bar Code], Category, [Purchase Rate], [Sale Rate], [Available Stock] from vw_Products where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", productDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                barcodeTxt.Text = dt.Rows[0]["Bar Code"].ToString();
                categoryTxt.Text = dt.Rows[0]["Category"].ToString();
                prateTxt.Text = dt.Rows[0]["Purchase Rate"].ToString();
                srateTxt.Text = dt.Rows[0]["Sale Rate"].ToString();
                stockTxt.Text = dt.Rows[0]["Available Stock"].ToString();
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
                dt = (DataTable)ViewState["table"];

                dt.Rows.RemoveAt(GridView1.SelectedRow.RowIndex);

                ViewState["table"] = dt;
                GridView1.DataSource = dt;
                GridView1.DataBind();

                totalAmount();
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

        protected void discountPercentTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (discountPercentTxt.Text != "")
                {
                    double discount = Convert.ToDouble(discountPercentTxt.Text) / 100 * Convert.ToDouble(subtotalTxt.Text);
                    double netTotal = Convert.ToDouble(subtotalTxt.Text) - discount;
                    int finalInteger = Convert.ToInt32(netTotal);
                    netTotalTxt.Text = finalInteger.ToString();
                    cashTxt.Focus();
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

        protected void supplierDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_SupplierRemaining where ID = @id";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                da.SelectCommand.Parameters.AddWithValue("@id", supplierDDL.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                phoneTxt.Text = dt.Rows[0]["Phone"].ToString();
                addressTxt.Text = dt.Rows[0]["Address"].ToString();
                balanceTxt.Text = dt.Rows[0]["Remaining Balance"].ToString();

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
        public void fetchID()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select count(purchaseID)+1 from tbl_Purchase";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                invoiceIDTxt.Text = cmd.ExecuteScalar().ToString();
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

        public void fetchBatchID()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select isnull(max(batchID),0)+1 as BatchID from tbl_PurchaseDetails";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                batchTxt.Text = cmd.ExecuteScalar().ToString();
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

        public void fetchSuppliers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from vw_SupplierRemaining";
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

        public void fetchProducts()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select ID, [Name], [Bar Code], Category, [Purchase Rate], [Sale Rate], [Available Stock] from vw_Products";
                SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                productDDL.DataSource = dt;
                productDDL.DataTextField = "Name";
                productDDL.DataValueField = "ID";
                productDDL.DataBind();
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

        public void totalAmount()
        {
            try
            {
                int sum = 0;

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    sum += Convert.ToInt32(GridView1.Rows[i].Cells[7].Text);
                }
                netTotalTxt.Text = subtotalTxt.Text = sum.ToString();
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

        public void SaveBill()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "insert into tbl_Purchase values (@purchaseID, @supplierID, @date, @discount, @netamount, @cash, 'Purchased Amount', 1)";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@purchaseID", invoiceIDTxt.Text);
                cmd.Parameters.AddWithValue("@supplierID", supplierDDL.SelectedValue);
                cmd.Parameters.AddWithValue("@date", dateTxt.Text);
                cmd.Parameters.AddWithValue("@discount", discountPercentTxt.Text);
                cmd.Parameters.AddWithValue("@netamount", netTotalTxt.Text);
                cmd.Parameters.AddWithValue("@cash", cashTxt.Text);

                int a = cmd.ExecuteNonQuery();
                int b = 0;

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    string qry2 = "insert into tbl_PurchaseDetails values (@purchaseID, @productID, @batchID, @purchase, @sale, @qty, @discount, @expiryDate)";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.Parameters.AddWithValue("@purchaseID", invoiceIDTxt.Text);
                    cmd2.Parameters.AddWithValue("@productID", GridView1.Rows[i].Cells[0].Text);
                    cmd2.Parameters.AddWithValue("@batchID", GridView1.Rows[i].Cells[2].Text);
                    cmd2.Parameters.AddWithValue("@purchase", GridView1.Rows[i].Cells[3].Text);
                    cmd2.Parameters.AddWithValue("@sale", GridView1.Rows[i].Cells[4].Text);
                    cmd2.Parameters.AddWithValue("@qty", GridView1.Rows[i].Cells[5].Text);
                    cmd2.Parameters.AddWithValue("@discount", GridView1.Rows[i].Cells[6].Text);
                    cmd2.Parameters.AddWithValue("@expiryDate", GridView1.Rows[i].Cells[8].Text);

                    b = cmd2.ExecuteNonQuery();
                }

                if (a > 0 && b > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Invoice', 'Invoice Added Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save Invoice', 'Invoice Could Not Be Added.', 'error')", true);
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