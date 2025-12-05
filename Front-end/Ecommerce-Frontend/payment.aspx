<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="payment.aspx.cs" Inherits="IFM2B_Group_Prac.payment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--  register -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Payment</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmRegister" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Name" type="text" id="payName"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Card Number" type="text" id="payCardNum"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Expiry date" type="text" id="payExpDate"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="CVV" type="text" id="payCVV"/>                          
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnPay" text="Confirm and Pay" OnClick="btnPay_Click" />
                        </div>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end register -->
</asp:Content>
