<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="singleproduct.aspx.cs" Inherits="IFM2B_Group_Prac_Web.singleproduct" %>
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
        <!-- single product section -->
    <div class="about">
         <div class="container" id="singleProdDiv" runat="server">
            <div class="row d_flex">
                
            </div>
         </div>

        
         <div class='col-md-7'>
            <div class='titlepage'>
                <asp:Button runat="server" id="btnAddToCart" class='read_more' text="Add to Cart" OnClick="btnAddToCart_Click"/>
            </div>
         </div>
        <div class="col-md-12">
             <div  id="status" runat="server" visible="false">
                                 
             </div>
         </div>

      </div>

</asp:Content>
