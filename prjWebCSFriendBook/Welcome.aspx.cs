using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjWebCSFriendBook
{
    public partial class Welcome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblWelcome.Text = Session["MemberName"]?.ToString(); //ima jus put the ? so i dont need to log in all the time
                //lblWelcome.Text = "Welcome, " + Session["FirstName"]?.ToString() + " " + Session["LastName"]?.ToString();
                FillGenderPref();
                FillRelationshipTypes();
            }
        }

        private void FillGenderPref()
        {
            cboGenderPref.Items.Clear();
            cboGenderPref.Items.Add(new ListItem("Select option", ""));

            cboGenderPref.Items.Add(new ListItem("Man interested in Women", "Man interested in Women"));
            cboGenderPref.Items.Add(new ListItem("Women interested in Men", "Women interested in Men"));
            cboGenderPref.Items.Add(new ListItem("Man interested in Men", "Man interested in Men"));
            cboGenderPref.Items.Add(new ListItem("Women interested in Women", "Women interested in Women"));

        }

        private void FillRelationshipTypes()
        {
            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT RelationshipType FROM Relationships", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            cboRelationshipTypes.Items.Add(new ListItem("Select One", "0")); //default value
            while (rdr.Read())
            {
                string relationshipType = rdr["RelationshipType"].ToString();
                cboRelationshipTypes.Items.Add(new ListItem(relationshipType, relationshipType));
            }
            conn.Close();
        }

 

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            tabResults.Rows.Clear();

            string city = txtCity.Text.Trim();
            string relationship = cboRelationshipTypes.SelectedValue;
            string genderPref = cboGenderPref.SelectedValue;


            TableRow headerRow = new TableRow();

            TableCell cell = new TableCell();
            cell.Text = "Full Name";
            headerRow.Cells.Add(cell);

            cell = new TableCell();
            cell.Text = "Birthday";
            headerRow.Cells.Add(cell);

            cell = new TableCell();
            cell.Text = "City";
            headerRow.Cells.Add(cell);

            cell = new TableCell();
            cell.Text = "Bio";
            cell.ColumnSpan = 2;
            headerRow.Cells.Add(cell);


            tabResults.Rows.Add(headerRow);

            //lblError.Text = city +", "+ genderPref + ", " + relationship;

            SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
            conn.Open();
            string sql = "SELECT Email, FirstName, LastName, Birthday, City, Bio FROM Members WHERE MembersId != @membId"; //say where 1 = 1 becase then i can justt add the word and i nthe other sql querys
            SqlCommand cmd = new SqlCommand(sql,conn);//innitialize it or else im a get erros
            cmd.Parameters.AddWithValue("@membId", Session["MembersID"]);


            if (!string.IsNullOrEmpty(city))
            {
                sql += " AND City LIKE @City";
                cmd.Parameters.Add(new SqlParameter("@City", "%" + city + "%"));
            }

            if (!string.IsNullOrEmpty(relationship) && cboRelationshipTypes.SelectedIndex != 0 )
            {
                sql += " AND Seeking = @Relationship";
                cmd.Parameters.AddWithValue("@Relationship", relationship);
            }

            if (!string.IsNullOrEmpty(genderPref))
            {
                //sql += " AND SexPref LIKE @Gender + '%'"; // adjust to your actual column
                sql += " AND SexPref = @Gender";
                cmd.Parameters.AddWithValue("@Gender", genderPref);
            }

            cmd.CommandText = sql; //i need to do this to udate the swql text after i first declaer it
            //lblError.Text += $"<br/> {sql}";

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    

                    TableRow row = new TableRow();

                    cell = new TableCell();
                    //cell.Text = rdr["FirstName"] + " " + rdr["LastName"];
                    string memberName = rdr["FirstName"] + " " + rdr["LastName"];
                    string memberEmail = rdr["Email"].ToString(); // ima just do it this even tho i can use the session id to practice
                    //cell.Text = $"<a href='ProfileView.aspx'>{memberName}</a>";
                    cell.Text = $"<a href='ProfileView.aspx?email="+memberEmail+"'>"+memberName+"</a>";

                    cell.HorizontalAlign = HorizontalAlign.Left;
                    row.Cells.Add(cell);

                    cell = new TableCell();
                    DateTime dob = Convert.ToDateTime(rdr["Birthday"]);
                    cell.Text = dob.ToString("yyyy-MM-dd");
                    row.Cells.Add(cell);

                    
                    cell = new TableCell();
                    cell.Text = rdr["City"].ToString();
                    row.Cells.Add(cell);

                    cell = new TableCell();
                    cell.Text = rdr["Bio"] == DBNull.Value ? "—" : rdr["Bio"].ToString(); //dbnull make it so the - shos when thers nothing
                    cell.ColumnSpan = 2;
                    row.Cells.Add(cell);



                    tabResults.Rows.Add(row);

                }
            }else
            {
                // didnt find any resutlsr
                TableRow row = new TableRow();
                cell = new TableCell();
                cell.ColumnSpan = 4;
                cell.Text = "No results found.";
                cell.HorizontalAlign = HorizontalAlign.Center;
                cell.ForeColor = Color.Gray;
                row.Cells.Add(cell);
                tabResults.Rows.Add(row);
            }


            rdr.Close();
            conn.Close();

            city = "";
            relationship = "";
            genderPref = "";

        }

        protected void btnLogout_Click1(object sender, EventArgs e)
        {
            Session["MemberName"] = null;
            Session["MembersID"] = null;

            Response.Redirect("Login.aspx");
        }
    }
}