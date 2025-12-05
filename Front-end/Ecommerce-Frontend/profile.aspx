<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="IFM2B_Group_Prac.profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
.alert {
  padding: 20px;
  background-color: #f44336;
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
        <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Profile</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmProfile" class="main_form">
                     <div class="row">
                         <div class="col-md-12">
                             <div  id="status" runat="server" visible="false">
                                 
                             </div>
                         </div>

                          <div class="col-md-12">
                            <asp:Button runat="server" id="btnChangePass" text="Change Password" class="send_btn" OnClick="btnChangePass_Click"/>
                          </div>
                         <div class="row" visible="false" id="changePassField" runat="server">
                             <div class="col-md-12">
                                 <asp:Textbox runat="server" class="contactus" placeholder="Old Password" type="password" id="oldPass"/> 
                            </div>
						    <div class="col-md-12 ">
                                <asp:Textbox runat="server" class="contactus" placeholder="New Password" type="password" id="newPass"/> 
                            </div>

                            <div class="col-md-12">
                                 <asp:Button runat="server" id="btnUpdatePass" text="Save Changes" class="send_btn" OnClick="btnUpdatePass_Click"/>
                            </div>
                         </div>
                         
                         <div class="col-md-12">
                            <asp:Button runat="server" id="changeAdress" text="Update Adress" class="send_btn" OnClick="changeAdress_Click"/>
                          </div>
                         <div class="row" visible="false" id="changeAddressField" runat="server">
                             <div class="col-md-12">
                                 <asp:Textbox runat="server" class="contactus" placeholder="Street Address" type="text" id="newSAddress"/> 
                            </div>
						    <div class="col-md-12 ">
                                <asp:Textbox runat="server" class="contactus" placeholder="Suburb" type="text" id="newSuburb"/> 
                            </div>
                             <div class="col-md-12 ">
                                <asp:Textbox runat="server" class="contactus" placeholder="Postal Code" type="text" id="newPost"/> 
                            </div>

                            <div class="col-md-12">
                                 <asp:Button runat="server" id="btnUpdateAddress" text="Save Changes" class="send_btn" OnClick="btnUpdateAddress_Click"/>
                            </div>
                         </div>

                         <div class="col-md-12">
                            <asp:Button runat="server" id="changeContacts" text="Update Contacts" class="send_btn" OnClick="changeContacts_Click"/>
                          </div>
                         <div class="row" visible="false" id="changeContactsField" runat="server">
                             <div class="col-md-12">
                                 <asp:Textbox runat="server" class="contactus" placeholder="Email" type="text" id="newEmail"/> 
                            </div>
						    <div class="col-md-12 ">
                                <asp:Textbox runat="server" class="contactus" placeholder="Phone" type="text" id="newPhone"/> 
                            </div>
                            <div class="col-md-12">
                                 <asp:Button runat="server" id="Button2" text="Save Changes" class="send_btn" OnClick="Button2_Click"/>
                            </div>
                         </div>
                         
                         <div class="col-md-12">
                            <asp:Button runat="server" id="btnLogout" text="Log out" class="send_btn" OnClick="btnLogout_Click"/>
                         </div>
                         <div class="col-md-12">
                            <asp:Button runat="server" id="btnDeleteAccount" text="Delete Accout" class="send_btn" OnClick="btnDeleteAccount_Click"/>
                         </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
     </div>
</asp:Content>
