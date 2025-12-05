<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="IFM2B_Group_Prac.login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Login - Maintaincycle</title>
    <style>
.alert {
  padding: 20px;
  color: white;
}

.closebtn {
  margin-left: 15px;
  color: white;
  font-weight: bold;
  float: right;
  font-size: 22px;
  line-height: 20px;
  cursor: pointer;
  transition: 0.3s;
}

.closebtn:hover {
  color: black;
}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--  login -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Login</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmLogin" class="main_form">
                     <div class="row">
                        
                        <div class="col-md-12">
                           <asp:Textbox runat="server" class="contactus" placeholder="Email" type="email" id="lgnEmail"/> 
                        </div>
                       
						<div class="col-md-12 ">
                           <asp:Textbox runat="server" class="contactus" placeholder="Password" type="password" id="lgnPassword"/> 
                        </div>
						
                        <div class="col-md-12">
                           <asp:Button runat="server" id="btnLogin" text="Login" class="send_btn" OnClick="btnLogin_Click"/>
                        </div>

                         <div class="col-md-12">
                             <div  id="logStatus" runat="server" visible="false">
                                 
                             </div>
                         </div>

						<div class="col-md-12 ">
                           Don't have an account? <a href="register.aspx" style="color:#daa520"> Sign up </a>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end login -->
</asp:Content>
