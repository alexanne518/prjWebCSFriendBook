using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjWebCSFriendBook
{
    public partial class Registration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None; //it was tweaking with out this somthing about json query i dont even hav any but wtv

            if (Page.IsPostBack == false)
            {
                fillYear();
                fillMonth();
                fillDay();
                fillGenderPref();

            }

        }

        private void fillGenderPref()
        {
            ListItem itm = new ListItem();
            itm.Text = "Select option";
            itm.Value = "0";
            itm.Selected = true;

            cboGenderPref.Items.Add(itm);

            cboGenderPref.Items.Add(new ListItem("Man interested in Women", "1"));
            cboGenderPref.Items.Add(new ListItem("Women interested in Men", "2"));
            cboGenderPref.Items.Add(new ListItem("Men interested in Men", "3"));
            cboGenderPref.Items.Add(new ListItem("Women interested in Women", "4"));

        }

        private void fillDay()
        {
            ListItem itm = new ListItem();
            itm.Text = "Day";
            itm.Value = "0";
            itm.Selected = true;
            cboDay.Items.Add(itm);


            for (int i = 1; i <= 31; i++)
            {
                cboDay.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }   
        }

        private void fillMonth()
        {
            ListItem itm = new ListItem();
            itm.Text = "Month";
            itm.Value = "0";
            itm.Selected = true;
            cboMonth.Items.Add(itm);

            cboMonth.Items.Add(new ListItem("January", "0"));
            cboMonth.Items.Add(new ListItem("February", "1"));
            cboMonth.Items.Add(new ListItem("March", "2"));
            cboMonth.Items.Add(new ListItem("April", "3"));
            cboMonth.Items.Add(new ListItem("May", "4"));
            cboMonth.Items.Add(new ListItem("June", "5"));
            cboMonth.Items.Add(new ListItem("July", "6"));
            cboMonth.Items.Add(new ListItem("August", "7"));
            cboMonth.Items.Add(new ListItem("September", "8"));
            cboMonth.Items.Add(new ListItem("October", "9"));
            cboMonth.Items.Add(new ListItem("November", "10"));
            cboMonth.Items.Add(new ListItem("December", "11"));

        }

        private void fillYear()
        {
            ListItem itm = new ListItem();
            itm.Text = "Year";
            itm.Value = "0";
            itm.Selected = true;
            cboYear.Items.Add(itm);

            for (int i = DateTime.Now.Year; i >= 1926; i--)
            {
                cboYear.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e) //slight problem these erors dont show up untill the other ones are solved kinda
        {
            //check if any of the cbo are on 0 cant register need them to choose proper info

            int countMissingfields = 0;

            if (cboDay.SelectedValue == "0" || cboMonth.SelectedValue == "0" || cboYear.SelectedValue == "0")
            {
                lblErrorDOB.Text = "You must select your date of birth.";
                countMissingfields++;

            }

            if (DateTime.Now.Year - (int.Parse(cboYear.SelectedValue)) < 18) 
            {
                lblErrorDOB.Text = "You must be at least 18 years old.";
                countMissingfields++;

            }

           

            if (cboGenderPref.SelectedValue == "0")
            {
                lblErrorGenderPref.Text = "Please make sure to select a valid option";
                countMissingfields++;
            }

            if(countMissingfields > 0)
            {
                return; 
            }

            string email = txtEmail.Text;
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            string sexPref = cboGenderPref.SelectedItem.Text;
            int day = int.Parse(cboDay.SelectedValue);
            int month = int.Parse(cboMonth.SelectedValue);
            int year = int.Parse(cboYear.SelectedValue);
            DateTime birthday = new DateTime(year, month + 1, day); //month starts 0 so i add 1 to get the actual month
            string password = txtPassword.Text;
            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();


            try //gonna fail if the email is the same to gotta put it in a try catch
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Members (Email, FirstName, LastName, SexPref, Birthday, Password)" +
                    " VALUES (@email, @firstName, @lastName, @sexPref, @birthday, @password)", conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@firstName", firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                cmd.Parameters.AddWithValue("@sexPref", sexPref);
                cmd.Parameters.AddWithValue("@birthday", birthday);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.ExecuteNonQuery();


                SqlCommand cmd2 = new SqlCommand("SELECT MembersId FROM Members WHERE Email = @email", conn); //i can search by the email since its unique
                cmd2.Parameters.AddWithValue("@email", email);
                SqlDataReader reader = cmd2.ExecuteReader();

                if (reader.Read())
                {
                    int memberId = reader.GetInt32(0);
                    Session["MembersId"] = memberId; //store the member id in session to continue ading  to the db in the next registration page
                }

                conn.Close();
                Response.Redirect("Registration2.aspx");

            } catch (Exception ex) {

                lblError.Text = "There was a problem creating your account: ";
                lblError.ForeColor = System.Drawing.Color.Red;
                Console.WriteLine( ex.Message);

            }
            
        }



        protected void lnkBtnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}