using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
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
    public partial class AddSales : System.Web.UI.Page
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
                    InvoiceID();
                    LoadCustomers();
                    LoadProducts();

                    dt.Columns.Add("ID", typeof(int));
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("Purchase Rate", typeof(int));
                    dt.Columns.Add("Sale Rate", typeof(int));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("Discount", typeof(int));
                    dt.Columns.Add("Amount", typeof(int));

                    ViewState["table"] = dt;

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }

                if (Request.QueryString["id"] != null)
                {
                    invoiceIDTxt.Text = Request.QueryString["id"].ToString();
                    FetchInvoice();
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
                addressTxt.Text = dt.Rows[0]["Address"].ToString();
                maxcreditTxt.Text = dt.Rows[0]["Max Credit"].ToString();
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

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                dt = (DataTable)ViewState["table"];

                dt.Rows.Add(productDDL.SelectedValue, productDDL.SelectedItem.Text, prateTxt.Text, srateTxt.Text, quantityTxt.Text, productDiscountTxt.Text, (Convert.ToInt32(srateTxt.Text) * Convert.ToInt32(quantityTxt.Text)));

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
                    modifyBill();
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

        // Custom Methods
        public void InvoiceID()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select count(billID)+1 from tbl_Bill";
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

        public void LoadProducts()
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
                    sum += Convert.ToInt32(GridView1.Rows[i].Cells[6].Text);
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
                string qry = "insert into tbl_Bill values (@billID, @customerid, @date, @discount, @netamount, @cash, @description, 1)";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@billID", invoiceIDTxt.Text);
                cmd.Parameters.AddWithValue("@customerid", customerDDL.SelectedValue);
                cmd.Parameters.AddWithValue("@date", dateTxt.Text);
                cmd.Parameters.AddWithValue("@discount", discountRSTxt.Text);
                cmd.Parameters.AddWithValue("@netamount", netTotalTxt.Text);
                cmd.Parameters.AddWithValue("@cash", cashTxt.Text);
                cmd.Parameters.AddWithValue("@description", descriptionTxt.Text);

                int a = cmd.ExecuteNonQuery();
                int b = 0;

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    string qry2 = "insert into tbl_billDetails values (@billID, @productID, @purchase, @sale, @qty, @discount)";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.Parameters.AddWithValue("@billID", invoiceIDTxt.Text);
                    cmd2.Parameters.AddWithValue("@productID", GridView1.Rows[i].Cells[0].Text);
                    cmd2.Parameters.AddWithValue("@purchase", GridView1.Rows[i].Cells[3].Text);
                    cmd2.Parameters.AddWithValue("@sale", GridView1.Rows[i].Cells[4].Text);
                    cmd2.Parameters.AddWithValue("@qty", GridView1.Rows[i].Cells[5].Text);
                    cmd2.Parameters.AddWithValue("@discount", GridView1.Rows[i].Cells[6].Text);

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

        public void FetchInvoice()
        {
            try
            {

                MainClass.dbConnection.Open();
                string qry = "select * from vw_fetchInvoice where billID = '" + invoiceIDTxt.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dateTxt.Text = reader["billDate"].ToString();
                    customerDDL.SelectedValue = reader["ID"].ToString();
                    customerDDL.Text = reader["Name"].ToString();
                    phoneTxt.Text = reader["Phone"].ToString();
                    addressTxt.Text = reader["Address"].ToString();
                    balanceTxt.Text = reader["Balance"].ToString();

                    dt = (DataTable)ViewState["table"];
                    dt.Rows.Add(reader["productID"], reader["productName"], reader["purchaseRate"], reader["saleRate"], reader["qty"], reader["discount"], reader["amount"]);
                    ViewState["table"] = dt;

                    discountRSTxt.Text = reader["billDiscount"].ToString();
                    netTotalTxt.Text = reader["netAmount"].ToString();
                    cashTxt.Text = reader["Cash"].ToString();
                    int remaining = Convert.ToInt32(netTotalTxt.Text) - Convert.ToInt32(cashTxt.Text);
                    remainingTxt.Text = remaining.ToString();
                }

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

        public void modifyBill()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_bill set customerID = '" + customerDDL.SelectedValue + "', billDate = '" + dateTxt.Text + "', discount = '" + discountRSTxt.Text + "', netAmount = '" + netTotalTxt.Text + "', billCash = '" + cashTxt.Text + "' where billID = '" + invoiceIDTxt.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.ExecuteNonQuery();

                int a = cmd.ExecuteNonQuery();
                int b = 0;

                string qry1 = "delete tbl_billDetails where billID = '" + invoiceIDTxt.Text + "'";
                SqlCommand cmd1 = new SqlCommand(qry1, MainClass.dbConnection);
                cmd1.ExecuteNonQuery();

                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    string qry2 = "insert into tbl_billDetails values (@billID, @productID, @purchase, @sale, @qty, @discount)";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.Parameters.AddWithValue("@billID", invoiceIDTxt.Text);
                    cmd2.Parameters.AddWithValue("@productID", GridView1.Rows[i].Cells[0].Text);
                    cmd2.Parameters.AddWithValue("@purchase", GridView1.Rows[i].Cells[2].Text);
                    cmd2.Parameters.AddWithValue("@sale", GridView1.Rows[i].Cells[3].Text);
                    cmd2.Parameters.AddWithValue("@qty", GridView1.Rows[i].Cells[4].Text);
                    cmd2.Parameters.AddWithValue("@discount", GridView1.Rows[i].Cells[5].Text);

                    b = cmd2.ExecuteNonQuery();
                }

                if (a > 0 && b > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Invoice', 'Invoice Updated Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update Invoice', 'Invoice Could Not Be Updated.', 'error')", true);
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


        protected void discountPercentTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (discountPercentTxt.Text != "")
                {
                    double discount = Convert.ToDouble(discountPercentTxt.Text) / 100 * Convert.ToDouble(subtotalTxt.Text);
                    discountRSTxt.Text = Convert.ToInt32(discount).ToString();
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


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select *, '" + Session["userName"].ToString() + "' as currentUser from vw_fetchInvoice where billID = '" + invoiceIDTxt.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet dataSet = new DataSet();
                da.Fill(dataSet, "DataTable1");

                ReportDocument reportDocument = new ReportDocument();
                reportDocument.Load(Server.MapPath(@"~\Reports\rptCustomerInvoice.rpt"));
                reportDocument.SetDataSource(dataSet);

                reportDocument.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, invoiceIDTxt.Text + " Customer Invoice");

                MainClass.dbConnection.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
                MainClass.dbConnection.Close();
            }
        }
    }
}