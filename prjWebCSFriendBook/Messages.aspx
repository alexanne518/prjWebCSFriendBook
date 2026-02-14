<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Messages.aspx.cs" Inherits="prjWebCSFriendBook.Messages" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Messages</title>
    <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />


    <style>
        body {
            margin: 0;
            font-family: Arial, sans-serif;
        }

        .container {
            display: flex;
            height: 650px;
        }

        .left {
            width: 500px;
            background: #f2f2f2;
            border-right: 1px solid #ccc;
            display: flex;
            flex-direction: column;
        }

        .tabs {
            display: flex;
            background: white;
            border-bottom: 1px solid #ccc;
        }

        .tab {
            flex: 1;
            text-align: center;
            padding: 12px;
            font-weight: bold;
            border-right: 1px solid #ccc;
            color: black;   
        }

        .message-item {
            padding: 15px;
            border-bottom: 1px solid #ddd;
        }

        .message-item:hover {
            background: #e8e8e8;
        }

        .right {
            flex: 1;
            display: flex;
            flex-direction: column;
        }

        .conversation {
            flex: 1;
            padding: 20px;
            overflow-y: auto;
        }

        



        .input-area {
            padding: 10px;
            border-top: 1px solid #ccc;
            display: flex;
        }

        textarea {
            flex: 1;
            height: 60px;
            padding: 30px;
            resize: none;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .send {
            background: red;
            color: white;
            border: none;
            height:30px;
            width: 80px;
            border-radius: 5px;
        }

        .action-row {
            display: flex;
            justify-content: flex-end;
            align-items: center;
            gap: 10px;
            margin-top: 10px;
        }

        #btnDelete {
            vertical-align: middle;
            height: 30px;          
        }

    </style>

</head>

<body>
    <form id="form1" runat="server">
        <header style="background-color: aquamarine; color:white; padding: 5px; padding-left: 50px; display:flex; align-items:center; gap:21px;">
            <asp:ImageButton ID="btnReturn" ImageUrl="~/MyImages/backBtn.png" height="20px" padding-right="20px" OnClick="btnReturn_Click"  runat="server" />
            <h2>Messages</h2>
        </header>


        

        <div class="container">

            <div class="left">

                <div class="tabs">
                    <!--idk if i should maek this the messages the user has recived or the pople how they can send messages to -->
                    <asp:LinkButton ID="lnkReceived" CssClass="tab" runat="server" OnClick="lnkReceived_Click" AutoPostBack="true" >Received</asp:LinkButton>
                    <asp:LinkButton ID="lnkSend" CssClass="tab" runat="server" OnClick="lnkSend_Click" AutoPostBack="true" >Send</asp:LinkButton>
                </div>

                <!--list off all the ppl they can send essages to -->
                <asp:ListBox ID="lstMembers" runat="server" OnSelectedIndexChanged="lstMembers_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox> <!--receiver messageId-->

                <asp:ListBox ID="lstMessages" runat="server" OnSelectedIndexChanged="lstMessages_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox> <!--MemberId-->


            </div>

            <div class="right">

                <!-- Conversation -->
                <div class="conversation">
                    <asp:Label ID="lblMessageSent" runat="server"></asp:Label>
                </div>

                <div style="display: flex; flex-direction: column; background-color:lightgray; padding: 15px;"> 

                    <asp:TextBox ID="txtMessageBody" runat="server" placeholder="Type here..." TextMode="MultiLine"></asp:TextBox>

                    <div class="action-row">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                        <asp:ImageButton ID="btnDelete" ImageUrl="~/MyImages/trashCan.png" runat="server"  OnClick="btnDelete_Click"/>
                        <asp:Button ID="btnSend" runat="server" CssClass="send" Text="Send" Onclick="btnSend_Click" />

                    </div>
                </div>

            </div>

        </div>

    </form>
</body>
</html>
