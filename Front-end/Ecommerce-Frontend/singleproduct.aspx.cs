using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac_Web
{
    public partial class singleproduct : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            if (id == 0)
            {
                Response.Redirect("login.aspx");
            }
            if (Request.QueryString["ID"] == null)
            {
                Response.Redirect("index.aspx");
            }
            else
            {
                //retrive the URL parameter.
                int Id = Convert.ToInt32(Request.QueryString["ID"]);
                String display = "";
                var singleProd = sr.GetProduct(Id);

                //Display all the information about the meal.
                display += "<div class='col-md-5'>";
                display += "<div class='about_img'>";
                display += "<figure><img src=" + singleProd.Image + " alt='#'></figure>";
                display += "</div>";
                display += "</div>";
                display += "<div class='col-md-7'>";
                display += "<div class='titlepage'>";
                display += "<h2>" + singleProd.Prod_Name + "</h2>";
                display += "<p>" + singleProd.Description + "</p>";
                display += "<p>" + "R" + String.Format("{0:0.00}", singleProd.Price) + "</p>";
                display += "</div>";
                display += "</div>";
                singleProdDiv.InnerHtml = display;
                //use example HTML to style the page.
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int iternum = Convert.ToInt32(Session["iternum"]);
            iternum++;
            Session["iternum"] = iternum;
            string theProd = "prod" + iternum;
            Session[theProd] = Convert.ToInt32(Request.QueryString["ID"]);

            string dispstatus = "";

            dispstatus += "<div class='alert' style='background-color: green;'>";
            dispstatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
            dispstatus += "<strong>Item successfully added! </strong><a href='product.aspx'>Continue shopping </a> or <a href='cart.aspx'>got to cart</a>";
            dispstatus += "</div>";

            status.InnerHtml = dispstatus;
            status.Visible = true;

        }
    }
}