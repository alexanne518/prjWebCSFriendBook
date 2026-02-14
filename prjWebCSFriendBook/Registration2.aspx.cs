using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace prjWebCSFriendBook
{
    public partial class Registration2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillCboRelationships();
            }
        }

        private void FillCboRelationships()
        {
            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT RelationshipId, RelationshipType FROM Relationships", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            cboRelationshipTypes.Items.Add(new ListItem("Select One", "0")); //default value
            while (rdr.Read())
            {
                string relationshipType = rdr.GetString(1);
                string relationshipTypeId = rdr.GetInt32(0).ToString();
                cboRelationshipTypes.Items.Add(new ListItem(relationshipType, relationshipTypeId));
            }
            conn.Close();

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            //check if any of the cbo are on 0 cant register need them to choose proper info

            int countMissingfields = 0;

            



            if (cboRelationshipTypes.SelectedValue == "0")
            {
                lblErrorRelationshipTypes.Text = "Please make sure to select a valid option";
                countMissingfields++;
            }

            if (countMissingfields > 0)
            {
                return;
            }

            string seeking = cboRelationshipTypes.SelectedItem.Text;
            //if(txtBio.Text.Trim().Length > 1) /see if it works with out the validation
            //{
            string bio = txtBio.Text;
            //}
            string city = txtCity.Text;
            string MembersId = Session["MembersId"].ToString();
            lblError.Text = MembersId;
            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();


            try //gonna fail if the email is the same to gotta put it in a try catch
            {
                SqlCommand cmd = new SqlCommand("UPDATE Members SET Seeking = @seek, Bio = @bio, City = @city WHERE MembersId = @membId", conn);
                cmd.Parameters.AddWithValue("@seek", seeking);
                cmd.Parameters.AddWithValue("@bio", bio);
                cmd.Parameters.AddWithValue("@city", city);
                cmd.Parameters.AddWithValue("@membId", MembersId);

                cmd.ExecuteNonQuery();


                conn.Close();
                Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {

                lblError.Text += "There was a problem creating your account: ";
                lblError.ForeColor = System.Drawing.Color.Red;
                Console.WriteLine(ex.Message);

            }

        }

        protected void cboRelationshipTypes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void lnkBtnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}