<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="manager.aspx.cs" Inherits="IFM2B_Group_Prac.manager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="contact">
         <div class="container">
              <div class="row">
               <div class="col-md-10 offset-md-1">
                  <div id="frmLogin" class="main_form">
                     <div class="row">
                         <div class="col-md-12">
                            <asp:Button runat="server" id="btnReport" text="Report" class="send_btn" OnClick="btnReport_Click"/>
                        </div>
                        <div class="col-md-12">
                            <asp:Button runat="server" id="btnAddMan" text="Add a manager" class="send_btn" OnClick="btnAddMan_Click"/>
                        </div>
                        <div class="col-md-12">
                            <asp:Button runat="server" id="btnAddProd" text="Add a product" class="send_btn" OnClick="btnAddProd_Click" />
                        </div>
                        <div class="col-md-12">
                            <asp:Button runat="server" id="btnEditProd" text="Edit a product" class="send_btn" OnClick="btnEditProd_Click"/>
                        </div>
                        <div class="col-md-12">
                            <asp:Button runat="server" id="btnDeleteProd" text="Delete a product" class="send_btn" OnClick="btnDeleteProd_Click"/>
                        </div>
                      </div>
                    </div>
                  </div>
              </div>
           </div>
        </div>
    
</asp:Content>
