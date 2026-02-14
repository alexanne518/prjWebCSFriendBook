<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="prjWebCSFriendBook.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Lavalife</title>
    <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />

    <link rel="stylesheet" href="MyStyles/MyStyle.css" />

    <style>
        body {
            margin: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(to bottom, #f4f4f8, #b5dcef);
        }

        
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <div class="login-box">

                <div class="left-panel-login">
                    <img src="MyImages/login_bg.png"class="left-img-login" />
                </div>

                <div class="right-panel-login">
                    <div class="logo">
                    <a href="Home.aspx" > <img src="MyImages/icon.png" alt="Lavalife Logo" /> </a>
                    </div>

                    <h2>Log in<br /><span style="color:black; font-size:15px;">Welcome back to Lavalife!</span></h2>


                    <asp:Label ID="lblErrorLogin" runat="server" ></asp:Label>

                     <div class="form-group">
                         <asp:Label ID="lblEmail" runat="server"  Text="Email Address" class="grayText"></asp:Label>
                         <br/>
                         <asp:TextBox ID="txtEmail" runat="server" CssClass="input" ></asp:TextBox>
                         <asp:RequiredFieldValidator ID="recEmail" ControlToValidate="txtEmail"  runat="server" ErrorMessage="Email Recquired" Text="*"></asp:RequiredFieldValidator>


                         <br />

                         <asp:Label ID="lblPassword" runat="server"  Text="Password" class="grayText" ></asp:Label>
                         <br />
                         <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="input" />
                         <asp:RequiredFieldValidator ID="recPassword" ControlToValidate="txtPassword"  runat="server" ErrorMessage="Password Recquired" Text="*"></asp:RequiredFieldValidator>
                    </div>

                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />


                    <asp:Button ID="btnLogin" runat="server" Text="LOGIN" CssClass="login-btn" OnClick="btnLogin_Click" />

                    <hr />

                    <div class="footer-text">
                        <asp:LinkButton ID="lnkBtnRegistration" runat="server" Font-Bold="True" OnClick="lnkBtnRegistration_Click" CausesValidation="false" >Not a member yet? Sign Up.</asp:LinkButton>

                    </div>
                     
                </div>


            </div>

        </div>
    </form>
</body>
</html>
