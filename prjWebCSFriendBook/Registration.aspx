<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="prjWebCSFriendBook.Registration" %>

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
                        Create Your Profile <br />
                        <span style="font-size:10px; color:black;">AND RECEIVE A 7-DAY FREE TRIAL</span>
                    </h2>

                    <div style="display:flex; gap:20px !important;" class="form-group" >
                        <div >
                            <asp:Label ID="lblFirstName" runat="server" Text="First Name" class="grayText" ></asp:Label>
                            <asp:TextBox ID="txtFirstName" runat="server" ></asp:TextBox>

                            <asp:RequiredFieldValidator ID="recFirstName" runat="server" ErrorMessage="First name is requiered." ControlToValidate="txtFirstName"
                                    Text="First name is requiered."  ForeColor="Red" Display="Dynamic" ></asp:RequiredFieldValidator>
                        </div>
                        <br />
                        <div>
                            <asp:Label ID="lblLastName" runat="server" Text="Last Name" class="grayText"></asp:Label>
                            <asp:TextBox ID="txtLastName" runat="server" ></asp:TextBox>

                             <asp:RequiredFieldValidator ID="recLastName" runat="server" ErrorMessage="Last name is requiered." ControlToValidate="txtLastName"
                                Text="Last name is requiered."  ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>


                    <div class="form-group" >
                        <asp:Label ID="lblGenderPref" Text="I'm a" runat="server" class="grayText" />
                        <asp:DropDownList ID="cboGenderPref" runat="server"></asp:DropDownList>

                         <asp:Label ID="lblErrorGenderPref" ForeColor="Red" runat="server" ></asp:Label>

                    </div>

                    <div class="form-group" >
                        <asp:Label ID="lblDOB" Text="Birthday" runat="server" class="grayText" />

                        <asp:DropDownList ID="cboYear" runat="server"></asp:DropDownList>

                        <asp:DropDownList ID="cboMonth" runat="server"></asp:DropDownList>

                        <asp:DropDownList ID="cboDay" runat="server"></asp:DropDownList>

                        <asp:Label ID="lblErrorDOB" ForeColor="Red" runat="server" ></asp:Label>
                    </div>


                    <div class="form-group" >
                        <asp:Label ID="lblEmail" runat="server" Text="Email Address" class="grayText" ></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server"   ></asp:TextBox>

                        <asp:RequiredFieldValidator ID="recEmail" runat="server" ErrorMessage="Email address is requiered." ControlToValidate="txtEmail"
                                     Text="Email address is requiered."  ForeColor="Red" Display="Dynamic" ></asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator ID="rgxEmail" runat="server" ErrorMessage="Email Format incorrect" ControlToValidate="txtEmail" 
                            Text="Please enter a valid email address." ForeColor="Red" Display="Dynamic" ValidationExpression="^[a-zA-Z0-9]+([._-][0-9a-zA-Z]+)*@[a-zA-Z0-9]+([.-][0-9a-zA-Z]+)*\.[a-zA-Z]{2,}$"></asp:RegularExpressionValidator>

                    </div>

                    <div class="form-group" >
                        <asp:Label ID="lblPassword" runat="server" Text="Password" class="grayText" ></asp:Label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>

                        <!--password must be 6 characters long-->
                        <asp:RegularExpressionValidator ID="rgxPasswordLength" runat="server" ErrorMessage="Password must be at least 6 characters long." ControlToValidate="txtPassword"
                            Text="Password must be at least 6 characters long." ForeColor="Red" Display="Dynamic" ValidationExpression="^.{6,}$"></asp:RegularExpressionValidator>

                        <asp:RequiredFieldValidator ID="recPassword" runat="server" ErrorMessage="Password must not be blank." ControlToValidate="txtPassword"
                               Text="Password must not be blank." ForeColor="Red" Display="Dynamic" ></asp:RequiredFieldValidator>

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
