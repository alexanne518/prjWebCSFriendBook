using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjWebCSFriendBook
{
    public partial class ProfileView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Request.QueryString["email"];
                if (!string.IsNullOrEmpty(email))
                {
                    LoadProfile(email);
                }
                else
                {
                    Response.Redirect("Welcome.aspx");
                }
            }
        }

        private void LoadProfile(string email)
        {
            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();


            string sql = "SELECT FirstName, LastName, SexPref, Birthday, Seeking, Bio, City FROM Members WHERE Email = @Email";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                lblFullName.InnerText = rdr["FirstName"] + " " + rdr["LastName"];
                lblSexPref.InnerText = rdr["SexPref"].ToString();
                DateTime dob = Convert.ToDateTime(rdr["Birthday"]);
                lblBirthday.InnerText = dob.ToString("yyyy-MM-dd");
                lblSeeking.InnerText = rdr["Seeking"].ToString();
                lblBio.InnerText = rdr["Bio"] == DBNull.Value ? "—" : rdr["Bio"].ToString();
                lblCity.InnerText = rdr["City"].ToString();
            }
            else
            {
                lblFullName.InnerText = "Profile not found.";
            }
            rdr.Close();
        }

        protected void btnReturn_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Welcome.aspx");
        }
    }
}