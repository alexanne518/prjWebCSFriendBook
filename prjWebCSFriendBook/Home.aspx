<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="prjWebCSFriendBook.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>LavaLife</title>
    <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />
    <link rel="stylesheet" href="MyStyles/MyStyle.css" />

     <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, Helvetica, sans-serif;
            background-color: #fff;
            overflow-x: hidden;
        }

        
    </style>

</head>

<body>
    <form id="form1" runat="server">
        <div class="main-container">

            
            <div class="left-panel">
                <div class="left-content">

                    <img src="MyImages/page_icon_title.png" alt="Lavalife Logo" />

                    <h1>MEET FUN<br />SINGLES!</h1>
                    <p class="phone">CALL 1-866-546-5282</p>
                    <p style="font-size:15px;">CALL • CLICK • CONNECT<br /> TRY IT FREE!</p>

                    <asp:Button ID="btnStartNow" runat="server" Text="START NOW" CssClass="btn-start" />

                </div>
            </div>

            
            <div class="center-logo">
                <img src="MyImages/LL_seperator.png" alt="Lavalife Logo" />
            </div>

            
            <div class="right-panel">
                <div class="social-icons">
                    <a href="#"><img src="MyImages/ll_ic_facebook.png" alt="Facebook" /></a>
                    <a href="#"><img src="MyImages/ll_ic_twitter.png" alt="Twitter" /></a>
                    <a href="#"><img src="MyImages/ll_ic_pinterest.png" alt="Pinterest" /></a>
                    <a href="#"><img src="MyImages/ll_ic_youtube.png" alt="YouTube" /></a>
                    <a href="#"><img src="MyImages/ll_ic_instagram.png" alt="Instagram" /></a>
                </div>

                <h1>MAKE <span style="font-size:60px;">DATING FUN</span> AGAIN!</h1>
                <p>
                    Lavalife wants to put the excitement back in dating. We match your interests
                    to help you break the ice and give you online dating tips along the way to
                    make sure you have the best experience possible. Get started today.
                </p>

                <asp:Button ID="btnSignup" runat="server" Text="SIGN UP" CssClass="btn-signup" OnClick="btnSignup_Click" />
                <asp:Button ID="btnLogin" runat="server" Text="LOGIN" CssClass="btn-login" OnClick="btnLogin_Click" />
            </div>
        </div>
    </form>
</body>
</html>