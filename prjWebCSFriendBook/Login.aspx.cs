using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjWebCSFriendBook
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None; //it was tweaking with out this somthing about json query i dont even hav any but wtv


            //btnForgotPwd.Enabled = false;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {


            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();

            SqlCommand cmd = new SqlCommand("SELECT MembersId, FirstName, LastName, SexPref FROM Members WHERE Email = @Email AND Password = @Password", conn);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                // Successful login
                /*Session["FirstName"] = reader["FirstName"].ToString(); 
                Session["LastName"] = reader["LastName"].ToString();*/
                Session["SexPref"] = reader["SexPref"].ToString();
                Session["MembersId"] = reader["MembersId"].ToString();
                Session["MemberName"] = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                Response.Redirect("Welcome.aspx");
            }
            else
            {
                // Failed login
                lblErrorLogin.Text = "Invalid login credentials.";



            }
        }

        protected void lnkBtnRegistration_Click(object sender, EventArgs e)
        {
            Response.Redirect("Registration.aspx");
        }
    }
}