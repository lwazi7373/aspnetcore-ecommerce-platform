<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="addmanager.aspx.cs" Inherits="IFM2B_Group_Prac.addmanager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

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
     <!--  add manager -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Add a Manager</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmRegister" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Name" type="text" id="manName"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Surname" type="text" id="manSurname"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Email" type="text" id="manEmail"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Phone Number" type="text" id="manPhone"/>                          
                        </div>
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Street Address" type="text" id="manSAddress"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Surburb" type="text" id="manSurburb"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Postal Code" type="text" id="manPCode"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Password" type="password" id="manPassword"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Confirm Password" type="password" id="manConfirmPassword"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnAddMan" text="Add Manager" OnClick="btnAddMan_Click"/>
                        </div>
                         <div class="col-md-12">
                             <div  id="manstatus" runat="server" visible="false">
                                 
                             </div>
                         </div>

                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- manager -->
</asp:Content>
