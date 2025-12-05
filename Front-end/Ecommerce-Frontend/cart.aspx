<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="cart.aspx.cs" Inherits="IFM2B_Group_Prac.cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="about">
         <div class="container" id="cartField" runat="server">
            <div class="row d_flex">
                
            </div>
         </div>

        
         <div class='col-md-7'>
            <div class='titlepage'>
                <asp:Button runat="server" id="btnCheckout" class='read_more' text="Checkout" OnClick="btnCheckout_Click"/>
            </div>
         </div>

      </div>
</asp:Content>
