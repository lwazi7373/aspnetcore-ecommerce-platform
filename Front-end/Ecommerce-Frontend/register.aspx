<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="IFM2B_Group_Prac.register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Sign up - Maintaincycle</title>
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
    <!--  register -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Sign Up</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmRegister" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Name" type="text" id="sgnName"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Surname" type="text" id="sgnSurname"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Email" type="text" id="sgnEmail"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Phone Number" type="text" id="sgnPhone"/>                          
                        </div>
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Street Address" type="text" id="sgnSAddress"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Surburb" type="text" id="sgnSurburb"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Postal Code" type="text" id="sgnPCode"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Password" type="password" id="sgnPassword"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Confirm Password" type="password" id="sgnConfirmPassword"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnRegister" text="Register" OnClick="btnRegister_Click" />
                        </div>
                         <div class="col-md-12">
                             <div  id="status" runat="server" visible="false">
                                 
                             </div>
                         </div>

						<div class="col-md-12 ">
                           Already have an account? <a href="login.aspx" style="color:#daa520"> Login </a>
                        </div>

                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end register -->
</asp:Content>
