<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="feedback.aspx.cs" Inherits="IFM2B_Group_Prac.feedback" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--  Feedback -->
      <div class="contact">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>Customer Feedback</h2>
                  </div>
               </div>
            </div>
            <div class="row" runat="server" id="feedbackField">
               
            </div>
         </div>
      </div>
      <!-- Feedback -->
</asp:Content>
