using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

namespace BusinessManagementSystem
{
    public partial class ViewUsers : System.Web.UI.Page
    {

        String encryptPassword;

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
                    ShowUsers();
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

        public static string userID;

        protected void searchTxt_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                AddUser();
                ClearData();
                ShowUsers();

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
                UpdateUser(userID);
                ClearData();
                ShowUsers();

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

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {

                userID = e.CommandArgument.ToString();

                if (e.CommandName == "cmdEdit")
                {
                    Label lblUserName = (Label)e.Item.FindControl("LabelUserName");
                    Label lblRole = (Label)e.Item.FindControl("LabelRole");

                    HiddenField lblPassword = (HiddenField)e.Item.FindControl("passwordHidden");
                    System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("Image1");

                    nameTxtEdit.Text = lblUserName.Text;
                    roleDDLEdit.SelectedItem.Text = lblRole.Text;
                    passwordTxtEdit.Text = lblPassword.Value;
                    ImageBoxEdit.ImageUrl = img.ImageUrl;

                    // Showing Update Modal
                    ClientScript.RegisterStartupScript(this.GetType(), "ShowModalScript", "<script> showModal('updateModal'); </script>");
                }
                else if (e.CommandName == "cmdDelete")
                {
                    DeleteUser(userID);
                    ShowUsers();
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
        public void ShowUsers()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "select * from tbl_Users where userStatus = 1";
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

        public void AddUser()
        {
            try
            {
                encryption(passwordTxt);

                string filePath = Server.MapPath("Images/Users/");
                string fileName = Path.GetFileName(FileUpload1.FileName);
                string extension = Path.GetExtension(fileName);
                HttpPostedFile postedFile = FileUpload1.PostedFile;
                int size = postedFile.ContentLength;

                if (FileUpload1.HasFile == true)
                {
                    if (extension.ToLower() == ".jpeg" || extension.ToLower() == ".jpg" || extension.ToLower() == ".png")
                    {
                        if (size <= 5000000)
                        {
                            //FileUpload1.SaveAs(filePath + fileName);
                            //string imagePath = "Images/Users/" + fileName;

                            // Saving Images With User Name
                            FileUpload1.SaveAs(filePath + nameTxt.Text + extension);
                            string imagePath = "Images/Users/" + nameTxt.Text + extension;

                            MainClass.dbConnection.Open();
                            string qry = "insert into tbl_Users (userID, userName, userRole, userPassword, userStatus, userImageURL) values ((select COUNT(userID)+1 from tbl_Users), @name, @role, @password, 1, @imageURL)";
                            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                            cmd.Parameters.AddWithValue("@name", nameTxt.Text.Trim());
                            cmd.Parameters.AddWithValue("@role", roleDDL.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@password", encryptPassword);
                            cmd.Parameters.AddWithValue("@imageURL", imagePath);

                            int a = cmd.ExecuteNonQuery();

                            if (a > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save User', 'User Added Successfully.', 'success')", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Save User', 'User Could Not Be Added.', 'error')", true);
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Image Should Not Be More Than 5 MB.";
                            lblMessage.ForeColor = Color.Red;
                            lblMessage.Visible = true;
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Image Format Is Not Supported.";
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                    }
                }
                else
                {
                    lblMessage.Text = "Please Upload Image.";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Visible = true;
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

        public void UpdateUser(string id)
        {
            try
            {
                encryption(passwordTxtEdit);
                string filePath = Server.MapPath("Images/Users/");
                string fileName = Path.GetFileName(FileUpload2.FileName);
                string extension = Path.GetExtension(fileName);
                HttpPostedFile postedFile = FileUpload2.PostedFile;
                int size = postedFile.ContentLength;

                string updatePath = "Images/Users/";

                if (FileUpload2.HasFile == true)
                {
                    if (extension.ToLower() == ".jpeg" || extension.ToLower() == ".jpg" || extension.ToLower() == ".png")
                    {
                        if (size <= 5000000)
                        {
                            string DeletePath = Server.MapPath(ImageBoxEdit.ImageUrl.ToString());

                            if (File.Exists(DeletePath) == true)
                            {
                                File.Delete(DeletePath);
                            }

                            updatePath = "Images/Users/" + nameTxtEdit.Text + extension;
                            FileUpload2.SaveAs(Server.MapPath(updatePath));

                            MainClass.dbConnection.Open();
                            string qry = "update tbl_Users set userName = @name, userRole = @role, userPassword = @password, userImageURL = @imageURL where userID = @id";
                            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                            cmd.Parameters.AddWithValue("@name", nameTxtEdit.Text.Trim());
                            cmd.Parameters.AddWithValue("@role", roleDDLEdit.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@password", encryptPassword);
                            cmd.Parameters.AddWithValue("@imageURL", updatePath);
                            cmd.Parameters.AddWithValue("@id", id);

                            int a = cmd.ExecuteNonQuery();

                            if (a > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update User', 'User Updated Successfully.', 'success')", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update User', 'User Could Not Be Updated.', 'error')", true);
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Image Should Not Be More Than 5 MB.";
                            lblMessage.ForeColor = Color.Red;
                            lblMessage.Visible = true;
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Image Format Is Not Supported.";
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                    }
                }
                else
                {
                    updatePath = ImageBoxEdit.ImageUrl.ToString();

                    MainClass.dbConnection.Open();
                    string qry = "update tbl_Users set userName = @name, userRole = @role, userPassword = @password, userImageURL = @imageURL where userID = @id";
                    SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                    cmd.Parameters.AddWithValue("@name", nameTxtEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", roleDDLEdit.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@password", encryptPassword);
                    cmd.Parameters.AddWithValue("@imageURL", updatePath);
                    cmd.Parameters.AddWithValue("@id", id);

                    int a = cmd.ExecuteNonQuery();

                    if (a > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update User', 'User Updated Successfully.', 'success')", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Update User', 'User Could Not Be Updated.', 'error')", true);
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

        public void DeleteUser(string id)
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_Users set userStatus = 0 where userID = @id";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.Parameters.AddWithValue("@id", id);

                int a = cmd.ExecuteNonQuery();

                if (a > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete User', 'User Deleted Successfully.', 'success')", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Swal.fire('Delete User', 'User Could Not Be Deleted.', 'error')", true);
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

        public void encryption(TextBox passTxt)
        {
            string strmsg = string.Empty;
            byte[] encode = new byte[passTxt.ToString().Length];
            encode = Encoding.UTF8.GetBytes(passTxt.Text);
            strmsg = Convert.ToBase64String(encode);
            encryptPassword = strmsg;
        }

        public void ClearData()
        {
            nameTxt.Text = nameTxtEdit.Text = string.Empty;
            roleDDL.ClearSelection();
            roleDDLEdit.ClearSelection();
            passwordTxt.Text = passwordTxtEdit.Text = string.Empty;
        }

    }
}