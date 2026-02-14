<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Welcome.aspx.cs" Inherits="prjWebCSFriendBook.Welcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>LavaLife</title>
    <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />

    <style>
    body {
        font-family: Arial, sans-serif;
        margin: 0;
        background: #fafafa;
    }

    nav {
        background: #f2f2f2;
        padding: 12px 40px;
        display: flex;
        align-items: center;
        gap: 20px;
    }

    nav a {
        text-decoration: none;
        color: #333;
        font-weight: bold;
    }

    .header {
        background: #ededed;
        padding: 15px 40px;
        font-size: 22px;
        font-weight: bold;
        border-bottom: 1px solid #ddd;
    }

    nav input[type=submit] { /*logoput btn*/
        background: #ff5a5f;
        color: white;
        border: none;
        padding: 6px 14px;
        border-radius: 20px;
    }

    .filters {
        padding: 20px 40px;
        background: white;
        border-bottom: 1px solid #ddd;
        display: flex;
        align-items: center;
        gap: 15px;
        flex-wrap: wrap;
    }

    .filters label {
        font-weight: bold;
        margin-right: 5px;
    }

    .filters input,
    .filters select {
        padding: 6px;
        border: 1px solid #ccc;
        border-radius: 4px;
    }

    .filters input[type=submit] {
        background: #ff5a5f;
        color: white;
        border: none;
        padding: 8px 18px;
        border-radius: 20px;
        cursor: pointer;
        font-weight: bold;
    }

    .filters input[type=submit]:hover {
        background: #e14b4f;
    }

    .results {
        padding: 30px 40px;
        display: flex;
        gap: 20px;
        flex-wrap: wrap;
    }

    .resultsTable {
        width: 100%;
        border-collapse: collapse;
        margin-top: 20px;
    }

    .resultsTable td {
        border: 1px solid #ccc;
        padding: 10px;
    }

     .resultsTable tr:first-child td {
         background-color: gray;
         font-weight: bold;
         color: white;
     }

     .resultsTable td:nth-child(1) { width: 18%; }
     .resultsTable td:nth-child(2) { width: 18%; }
     .resultsTable td:nth-child(3) { width: 18%; }
     .resultsTable td:nth-child(4) { width: 46%; } /*so the bio take tak more space*/

     a {
         color: #ff5a5f;         /* Nice accent color */
         text-decoration: none;  /* Remove underline */
         font-weight: bold;       /* Make it stand out */
     }

     a:hover {
         text-decoration: underline; /* Show underline on hover */
         color: #e14b4f;             /* Slightly darker on hover */
         cursor: pointer;
     }

</style>

</head>

<body>
<form id="form1" runat="server">

    <nav>
        <asp:Image ImageUrl="~/MyImages/page_icon_title.png" runat="server" />
        <a href="#">Home</a>
        <a href="Messages.aspx">Messages</a>
        <asp:Label ID="lblWelcome" runat="server"></asp:Label>
        <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click1" />
    </nav>


    <div class="filters">
        <label>City:</label>
        <asp:TextBox ID="txtCity" runat="server" />

        <label>Relationship:</label>
        <asp:DropDownList ID="cboRelationshipTypes" runat="server"/>

        <label>Looking for:</label>
        <asp:DropDownList ID="cboGenderPref" runat="server" />

        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
    </div>

    <div class="results">
        
        <asp:Label ID="lblError" runat="server" ></asp:Label>
        <asp:Table ID="tabResults" runat="server" CssClass="resultsTable"></asp:Table>

    </div>

</form>
</body>
</html>