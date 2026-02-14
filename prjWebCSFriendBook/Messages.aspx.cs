 using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjWebCSFriendBook
{
    public partial class Messages : System.Web.UI.Page
    {
        static string mode = "";
        static SqlConnection con;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadReceivedMessages(); mode = "view"; //default to view received messages on page load
                LoadMembers();
                btnSend.Enabled = false;
                btnDelete.Enabled = false;
                txtMessageBody.Enabled = false; //cant type message until a member is selected

                lstMessages.Visible = true;
                lstMembers.Visible = false; //hide members list by default showing th emessages rn
                
            }


        }

        private void LoadMembers()
        {
            //lblError.Text += "loading members";

            string currentUserId = Session["MembersId"].ToString();

            con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\alexa\\source\\repos\\prjWebCSFriendBook\\prjWebCSFriendBook\\App_Data\\Lavalife.mdf;Integrated Security=True");
            con.Open();

            //string sexPref = Session["SexPref"].ToString();

            string sql = "SELECT MembersId, FirstName, LastName FROM Members WHERE MembersId != @curuser"; // WHERE SexPref = @sexPref";
            SqlCommand cmd = new SqlCommand(sql, con);
            //cmd.Parameters.AddWithValue("@sexPref", sexPref);
            cmd.Parameters.AddWithValue("@curuser", currentUserId);
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                string memberName = rdr["FirstName"].ToString() + " " + rdr["LastName"].ToString();
                string memberId = rdr["MembersId"].ToString();
                ListItem item = new ListItem(memberName, memberId);
                lstMembers.Items.Add(item);
                //lblError.Text += "added member " + memberName;

            }
            lstMembers.Visible = true;
            lstMessages.Visible = false;

            rdr.Close();
            con.Close();


        }

        private void LoadReceivedMessages()
        {
            //lblError.Text += "loading recieved messages";

            string currentUserId = Session["MembersId"].ToString(); 

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~/App_Data/Lavalife.mdf;Integrated Security=True"));
            con.Open();

            string sql = @"SELECT m.FirstName + ' ' + m.LastName AS SenderName,
            LEFT (msg.Body, 50) AS Snippet, msg.Date, msg.SenderId, msg.MessageId
            FROM Messages msg
            INNER JOIN Members m ON msg.SenderId = m.MembersId 
            WHERE msg.ReceiverId = @receiverId"; //sender = member to et hte senders name that why i gotta do the whole join

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@receiverId", currentUserId);
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                string displayText = $"{rdr["SenderName"]} - {rdr["Snippet"]}... ({Convert.ToDateTime(rdr["Date"]).ToString("g")})";
                string messageId = rdr["MessageId"].ToString();
                lstMessages.Items.Add(new ListItem(displayText, messageId));
               
            }

            rdr.Close();
            con.Close();

        }

        protected void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
        {

            //lblError.Text += "index changed for the list messages";

            //only shows messages when i click e them the go to send and it dosnt show me the Memebrs when iclicke send

            //int selectedMessageId = Convert.ToInt32(lstMembers.SelectedValue);
            string selectedMessageId = lstMessages.SelectedValue;
            Session["SelectedMessageId"] = selectedMessageId; //so i can get it when deleting the message


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~/App_Data/Lavalife.mdf;Integrated Security=True"));
            con.Open();
            string sql = "SELECT Messages.Body, Messages.SenderId ,Members.FirstName FROM Messages, Members WHERE Messages.MessageId = @messageId AND Members.MembersId = SenderId";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@messageId", selectedMessageId);
            //cmd.Parameters.AddWithValue("@sendId", Session["MembersId"].ToString());

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                lblMessageSent.Text = rdr["FirstName"]+ "<br> " + rdr["Body"].ToString();
                lblMessageSent.Visible = true; //show the message body box when a message is selected
                btnDelete.Enabled = true; //enable delete button when a message is selected
            }
            lblMessageSent.Visible = true; //show the message body box when a message is selected


            //ig we can reply
            //int selectedMemberId = Convert.ToInt32(lstMessages.SelectedValue);
            //sender of this messagae is gonna be the reciver of the reply message
            int selectedMemberId = Convert.ToInt32(rdr["SenderId"].ToString());
            txtMessageBody.Visible = true; //show the message body box when a member is selected
            btnSend.Enabled = true; //show the send button when a member is selected
            btnDelete.Enabled = true;
            Session["MemberIdToSendTo"] = selectedMemberId; ///so i can get it when sending the message\
            txtMessageBody.Enabled = true;

            //lblError.Text = "getting messages from db";

            rdr.Close();
            con.Close();

        }



        protected void lnkSend_Click(object sender, EventArgs e)
        {
            //lblError.Text += "clicked link send";
            mode = "send";
            /*lstMessages.Items.Clear();
            LoadMembers();*/ 
            //instead off relaoding ima just makee it not visiable, since its messing up my ids
            lstMessages.Visible = false;
            lstMembers.Visible = true;
            lblMessageSent.Text = "";
        }

        protected void lnkReceived_Click(object sender, EventArgs e)
        {
            //lblError.Text += "clicked link Recived";
            mode = "view";
            /*lstMembers.Items.Clear();
            LoadReceivedMessages();*/
            //instead of clearing and loading again ima jsut amke it not visable
            lstMembers.Visible = false;
            lstMessages.Visible = true;
            lblMessageSent.Text = "";
        }


        protected void btnSend_Click(object sender, EventArgs e)
        {
            //get the logged in members number
            
            string body = txtMessageBody.Text.Trim();

            if (body != "")
            {
                string senderId = Session["MembersId"].ToString(); //im the sender rn
                DateTime nowDateTime = DateTime.Now;
                //string receiverId = Session["MemberIdToSendTo"].ToString();///lstMembers.SelectedValue;
                string receiverId = "";

                string messageId = Session["SelectedMessageId"].ToString();
                lblError.Text = "Message id is "+ messageId;

                //sql to insert the message into the database
                SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~\\App_Data\\Lavalife.mdf;Integrated Security=True"));
                 conn.Open();


                
                     receiverId = Session["MemberIdToSendTo"].ToString();

                 lblError.Text += "Sending message to member id: " + receiverId + " sender id"+ senderId;

                 //lblError.Text = "ReceiverId = " + receiverId;

                 string sql = "INSERT INTO Messages (Body, Date, ReceiverId, SenderId, New) ";
                 sql += "VALUES (@msg, @date, @rceiv, @snder, 'True')";
                 SqlCommand cmd = new SqlCommand(sql, conn);
                 cmd.Parameters.AddWithValue("@msg", body);
                 cmd.Parameters.AddWithValue("@date", nowDateTime);
                 cmd.Parameters.AddWithValue("@rceiv", receiverId);
                 cmd.Parameters.AddWithValue("@snder", senderId);
                 cmd.ExecuteNonQuery();

                 conn.Close();



                 lblMessageSent.Text += "<br/> <br/> you: <br/>"+ body;
                 txtMessageBody.Text = "";
            }
            else
            {
                lblError.Text = "Message body cannot be empty.";
            }
        }

        protected void btnDelete_Click(object sender, ImageClickEventArgs e)
        {

            if (mode == "view")
            {
                con.Open();
                //string sql = "DELETE FROM Messages WHERE SenderId = @snderId";
                string sql = "DELETE FROM Messages WHERE MessageId = @msgId";
                SqlCommand cmd = new SqlCommand(sql, con);
                //cmd.Parameters.AddWithValue("@snderId", Session["MemberNumber"].ToString());
                cmd.Parameters.AddWithValue("@msgId", Session["SelectedMessageId"].ToString());
                cmd.ExecuteNonQuery();
                con.Close();

                lblError.Text = "All sent messages sent to this person have been deleted.";
            }
            else if (mode == "send")
            {
                txtMessageBody.Text = "";
                //clear the message body box if in send mode, like a cancle btn
            }

            con.Close();

        }

        protected void lstMembers_SelectedIndexChanged(object sender, EventArgs e)
        {
            //lblError.Text += "index changed for the list messages";

            int selectedMemberId = Convert.ToInt32(lstMembers.SelectedValue);
            Session["MemberIdToSendTo"] = selectedMemberId; //so i can get it when sending the message

            //lblError.Text += "setting member id to " + selectedMemberId;

            txtMessageBody.Visible = true;
            txtMessageBody.Enabled = true;

            btnSend.Enabled = true;
            btnDelete.Enabled = true;

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + Server.MapPath("~/App_Data/Lavalife.mdf;Integrated Security=True"));
            con.Open();
            string sql = "SELECT FirstName, LastName FROM Members WHERE MembersId = @memberId";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@memberId", selectedMemberId);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                string memberName = rdr["FirstName"].ToString() + " " + rdr["LastName"].ToString();
                lblMessageSent.Text = "Send a message to: " + memberName;
                lblMessageSent.Visible = true; //show the message body box when a member is selected
            }

            rdr.Close();
            con.Close();
        }

        protected void btnReturn_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Welcome.aspx");
        }


    }
}