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
    public partial class TrialBalance : System.Web.UI.Page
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
                    dt.Columns.Add("Account ID", typeof(int));
                    dt.Columns.Add("Account Name", typeof(string));
                    dt.Columns.Add("Account Type", typeof(string));
                    dt.Columns.Add("Debit", typeof(int));
                    dt.Columns.Add("Credit", typeof(int));

                    ViewState["table"] = dt;

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    fetchTrialBalance();

                    calculateBalance();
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

        protected void searchTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt = (DataTable)ViewState["dt"];
                dt.DefaultView.RowFilter = string.Format("[Account Name] LIKE '%" + searchTxt.Text + "%'", searchTxt.Text);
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

        public void fetchTrialBalance()
        {
            dt = ViewState["table"] as DataTable;

            MainClass.dbConnection.Open();
            string qry = "select * from vw_TrialBalance where Debit > 0 or Credit > 0";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["Debit"]);
                int credit = Convert.ToInt32(reader["Credit"]);
                int dr = 0;
                int cr = 0;
                if (debit > credit)
                {
                    dr = debit - credit;
                }
                else if (credit > debit)
                {
                    cr = credit - debit;
                }
                dt.Rows.Add(reader["ID"], reader["Name"], reader["Type"], dr, cr);
            }

            ViewState["table"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            int debitSum = 0;
            int creditsum = 0;
            int drSum = 0;
            int crSum = 0;

            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                debitSum += Convert.ToInt32(GridView1.Rows[i].Cells[3].Text);
                creditsum += Convert.ToInt32(GridView1.Rows[i].Cells[4].Text);
            }

            int total = debitSum - creditsum;

            if (debitSum > creditsum)
            {
                crSum = debitSum - creditsum;
            }
            else if (creditsum > debitSum)
            {
                drSum = creditsum - debitSum;
            }

            dt.Rows.Add(1, "Cash", "Cash", drSum, crSum);

            ViewState["table"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            MainClass.dbConnection.Close();
        }

        public void calculateBalance()
        {
            int debit = 0;
            int credit = 0;

            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                debit += Convert.ToInt32(GridView1.Rows[i].Cells[3].Text);
                credit += Convert.ToInt32(GridView1.Rows[i].Cells[4].Text);
            }
            debitTxt.Text = debit.ToString();
            creditTxt.Text = credit.ToString();
        }
    }
}