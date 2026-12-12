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
    public partial class RecycleBin : System.Web.UI.Page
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
                    fetchRecord();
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
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Exception', '" + ex.Message + "', 'error')", true);
            }
            finally
            {
                MainClass.dbConnection.Close();
            }
        }

        DataTable dt = new DataTable();
        public void fetchRecord()
        {
            string qry = "select * from vw_RecycleBin";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();

            ViewState["dt"] = dt;
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = GridView1.SelectedRow;

                MainClass.dbConnection.Open();
                string qry = "update tbl_" + row.Cells[2].Text + "s set " + row.Cells[2].Text + "status = 1 where " + row.Cells[2].Text + "ID = " + row.Cells[0].Text;
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.ExecuteNonQuery();
                MainClass.dbConnection.Close();
                dt.Clear();
                fetchRecord();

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

        protected void filterDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dt = (DataTable)ViewState["dt"];
                dt.DefaultView.RowFilter = string.Format("Type LIKE '%" + filterDDL.SelectedItem.ToString() + "%'", filterDDL.SelectedItem.ToString());
                GridView1.DataSource = dt;
                GridView1.DataBind();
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