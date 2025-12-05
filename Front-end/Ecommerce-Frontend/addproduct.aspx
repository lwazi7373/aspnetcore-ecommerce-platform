<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="addproduct.aspx.cs" Inherits="IFM2B_Group_Prac.addproduct" %>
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
                     <h2>Add a Product</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmAddProd" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Brand" type="text" id="prodBrand"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Category" type="text" id="prodCategory"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product Type" type="text" id="prodType"/> 
                        </div>
                         <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product Name" type="text" id="prodName"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:TextBox runat="server" class="contactus" placeholder="Price" type="text" id="prodPrice"/>                          
                        </div>
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Discount" type="text" id="prodDiscount"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Image Address" type="text" id="prodImg"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="In stock" type="text" id="prodStock"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Description" type="text" id="prodDescription"/> 
                        </div>
						<div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Sold" type="text" id="prodSold"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnAddProd" text="Add Product" OnClick="btnAddProd_Click"/>
                        </div>
                         <div class="col-md-12">
                             <div  id="prodstatus" runat="server" visible="false">
                                 
                             </div>
                         </div>

                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
      <!-- end add product -->
</asp:Content>
