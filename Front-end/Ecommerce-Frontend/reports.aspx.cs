using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class reports : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            int userCount = sr.countUsers();
            int prodCount = sr.countActiveProducts();
            decimal totalRev = sr.totRevenue();
            int totSold = sr.totItemsSold();

            String display = "";

            display += "<div class='count'>";
            display += "<p><i class='fa-solid fa-users'></i>Number of Users</p>";
            display += "<span class='num' num='" + userCount + "'>" + userCount + "</span>";
            display += "</div>";
            display += "<div class='count'>";
            display += "<p><i class='fa-solid fa-shop'></i>Number of Active Items</p>";
            display += "<span class='num' num='" + prodCount + "'>" + prodCount + "</span>";
            display += "</div>";
            display += "<div class='count'>";
            display += "<p><i class='fa-solid fa-money-bills-simple'></i>Total Revenue</p>";
            display += "<span class='num' num='" + totalRev + "'>R" + totalRev + "</span>";
            display += "</div>";
            display += "<div class='count'>";
            display += "<p><i class='fa-solid fa-check'></i>Total Product Sold</p>";
            display += "<span class='num' num='" + totSold + "'>" + totSold + "</span>";
            display += "</div>";

            reportDiv.InnerHtml = display;

        }
    }
}