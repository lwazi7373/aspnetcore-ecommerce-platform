<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="contact.aspx.cs" Inherits="IFM2B_Group_Prac.contact" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Contact Maintaincycle</title>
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
     <!--  contact -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Contact Us</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div runat="server" id="frmContact" class="main_form">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:Textbox class="contactus" placeholder="Name" type="text" id="contactName" runat="server"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Textbox runat="server" class="contactus" placeholder="Email" type="text" id="contactEmail"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Textbox runat="server" class="contactus" placeholder="Phone Number" type="text" id="contactPhone"/>                          
                        </div>
                        <div class="col-md-12">
                           <asp:Textbox runat="server" class="textarea" placeholder="Message" textmode="multiline" type="text" id="contactMessege"/>
                        </div>
                        <div class="col-md-12">
                           <asp:Button class="send_btn" id="btnContact" text="Send" runat="server" OnClick="btnContact_Click"/>
                        </div>
                         <div class="col-md-12">
                             <div  id="status" runat="server" visible="false">  
                             </div>
                         </div>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end contact -->
</asp:Content>
