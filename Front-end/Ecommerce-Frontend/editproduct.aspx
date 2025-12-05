<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="editproduct.aspx.cs" Inherits="IFM2B_Group_Prac.editproduct" %>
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
      <!--  add product -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Edit a Product</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmGetProd" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product ID" type="text" id="prodID"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnGetProd" text="Check Product" OnClick="btnGetProd_Click"/>
                        </div>
                          <div class="col-md-12">
                             <div class="alert" id="checkstatus" runat="server" visible="false">

                             </div>
                         </div>
                     </div>
                 </div>
               </div>
            </div>

            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmEditProd" class="main_form" runat="server" visible="false">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Brand" type="text" id="editBrand"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Category" type="text" id="editCategory"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product Type" type="text" id="editType"/> 
                        </div>
                         <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product Name" type="text" id="editName"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Price" type="text" id="editPrice"/>                          
                        </div>
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Discount" type="text" id="editDiscount"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Image Address" type="text" id="editImg"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="In stock" type="text" id="editStock"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Description" type="text" id="editDescription"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Sold" type="text" id="editSold"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnEditProd" text="Edit Product" OnClick="btnEditProd_Click"/>
                        </div>
                         <div class="col-md-12">
                             <div  id="editstatus" runat="server" visible="false">
                                 
                             </div>
                         </div>

                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end edit product -->
</asp:Content>
