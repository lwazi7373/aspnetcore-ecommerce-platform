<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="deleteproduct.aspx.cs" Inherits="IFM2B_Group_Prac.deleteproduct" %>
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
    <!--  delete product -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Delete a Product</h2>
                  </div>
               </div>
            </div>
            <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmDeleteProd" class="main_form" runat="server">
                     <div class="row">
                        <div class="col-md-12 ">
                           <asp:TextBox runat="server" class="contactus" placeholder="Product ID" type="text" id="prodID"/> 
                        </div>
                        <div class="col-md-12">
                           <asp:Button runat="server" class="send_btn" id="btnDeleteProd" text="Delete Product" OnClick="btnDeleteProd_Click"/>
                        </div>
                         <div class="col-md-12">
                             <div  id="deleteStatus" runat="server" visible="false">
                                 
                             </div>
                         </div>
                     </div>
                 </div>
               </div>
            </div>
          </div>
        </div>
    <!-- end delete product -->
</asp:Content>
