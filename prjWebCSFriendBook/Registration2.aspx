<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration2.aspx.cs" Inherits="prjWebCSFriendBook.Registration2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Lavalife</title>
     <link rel="icon" type="image/x-icon" href="MyImages/icon.png" />
     <link href="MyStyles/MyStyle.css" rel="stylesheet" />

    <style>

        body {
            margin: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(to bottom, #f4f4f8, #b5dcef);
        }

        input[type="text"],
        input[type="password"]{
            padding: 6px 10px !important;
            height: 15px !important;
            font-size: 12px;
        }


        select {
            padding: 6px 10px !important;
            height:30px !important;
            font-size: 12px;
        }

        
    
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <div class="login-box">


                <div class="left-panel-login">
                    <img src="MyImages/ll_step1_img.jpg" class="left-img-login" />
                </div>

                <div class="right-panel-login" >
                    <div class="logo">
                        <a href="Home.aspx" > <img src="MyImages/icon.png" alt="Lavalife Logo" /> </a>
                    </div>

                    <h2 style="color:red; font-size:25px; margin:0;">
                        You're Almost There <br />
                    </h2>


                    <div class="form-group" >
                        <asp:Label ID="lblSeeking" Text="Seeking" runat="server" class="grayText" />
                        <asp:DropDownList ID="cboRelationshipTypes" OnSelectedIndexChanged="cboRelationshipTypes_SelectedIndexChanged" runat="server"></asp:DropDownList>

                         <asp:Label ID="lblErrorRelationshipTypes" ForeColor="Red" runat="server" ></asp:Label>

                    </div>

                    <div >
                        <asp:Label ID="lblCity" runat="server" Text="City" class="grayText" ></asp:Label>
                        <asp:TextBox ID="txtCity" runat="server" ></asp:TextBox>

                        <asp:RequiredFieldValidator ID="recCity" runat="server" ErrorMessage="city is requiered." ControlToValidate="txtCity"
                                Text="City is requiered."  ForeColor="Red" Display="Dynamic" ></asp:RequiredFieldValidator>
                    </div>


                    <div class="form-group" >
                        <asp:Label ID="lblBio" runat="server" Text="About me" class="grayText" ></asp:Label>
                        <asp:TextBox ID="txtBio" runat="server"   ></asp:TextBox>

                        <asp:Label ID="lblError" runat="server" ></asp:Label>

                    </div>


                    <div>
                        <asp:Button ID="btnRegister" runat="server" OnClick="btnRegister_Click" CssClass="login-btn" Text="Join Now" />
                    </div>

                    <div>
                        <!--<asp:ValidationSummary ID="ValidationSummary1" Font-Bold="true" ForeColor="Red" runat="server" /> dont want htem at the bottom-->
                        <hr />
                    </div>

                    <div class="footer-text">
                        <!--had to put the causes validation to false becuase it want checking the validation criteria even when i waanted to go hoeme-->
                        <asp:LinkButton ID="lnkBtnLogin" runat="server" Font-Bold="True" OnClick="lnkBtnLogin_Click" CausesValidation="false" >Already have an account? Log In</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>
