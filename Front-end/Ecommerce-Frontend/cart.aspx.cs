using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class cart : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            int numItems = Convert.ToInt32(Session["iternum"]);
            string display = "";
            decimal totalPrice = 0;
            for (int i = 1; i <= numItems; i++)
            {
                string prod = "prod" + i;
                var item = sr.GetProduct(Convert.ToInt32(Session[prod]));

                display += "<div class='col-md-5'>";
                display += "<div class='about_img'>";
                display += "<figure><img src=" + item.Image + " alt='#' witdh='150' height='100'></figure>";
                display += "</div>";
                display += "</div>";
                display += "<div class='col-md-7'>";
                display += "<div class='titlepage'>";
                display += "<h2>" + item.Prod_Name + "</h2>";
                display += "<p>" + "R" + String.Format("{0:0.00}", item.Price) + "</p>";
                display += "</div>";
                display += "</div>";
                totalPrice += item.Price;

            }
            display += "<h2> Total Amount: " + Math.Round(totalPrice, 2) + "</h2>";
            Session["totalPrice"] = totalPrice;
            cartField.InnerHtml = display;
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("payment.aspx");
        }
    }
}