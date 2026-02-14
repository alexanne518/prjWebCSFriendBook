<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProfileView.aspx.cs" Inherits="prjWebCSFriendBook.ProfileView" %>

<!DOCTYPE html>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Profile View</title>
    <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: lightgray;
            margin: 0;
            padding: 20px;
        }

        .profile-container {
            max-width: 600px;
            margin: 0 auto;
            background: #fff;
            padding: 25px;
        }

        .profile-container h2 {
            color: #ff5a5f;
            margin-bottom: 15px;
        }

        .profile-row {
            display: flex;
            justify-content: space-between;
            padding: 8px 0;
            border-bottom: 1px solid #eee;
        }

        .profile-row:last-child {
            border-bottom: none;
        }

        .label {
            font-weight: bold;
            color: #555;
        }

        .value {
            color: #333;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="profile-container" >

            <div style="padding: 5px; padding-left: 10px; display:flex; align-items:center; gap:21px;" >
                <asp:ImageButton ID="btnReturn" ImageUrl="~/backBtnBlack.png" height="20px" padding-right="20px" OnClick="btnReturn_Click"  runat="server" />
                <h2>Profile Details</h2>
            </div>

            <div class="profile-row">
                <div class="label">Full Name:</div>
                <div class="value" id="lblFullName" runat="server"></div>
            </div>
            <div class="profile-row">
                <div class="label">Sex Preference:</div>
                <div class="value" id="lblSexPref" runat="server"></div>
            </div>
            <div class="profile-row">
                <div class="label">Birthday:</div>
                <div class="value" id="lblBirthday" runat="server"></div>
            </div>
            <div class="profile-row">
                <div class="label">Seeking:</div>
                <div class="value" id="lblSeeking" runat="server"></div>
            </div>
            <div class="profile-row">
                <div class="label">Bio:</div>
                <div class="value" id="lblBio" runat="server"></div>
            </div>
            <div class="profile-row">
                <div class="label">City:</div>
                <div class="value" id="lblCity" runat="server"></div>
            </div>
        </div>
    </form>
</body>
</html>