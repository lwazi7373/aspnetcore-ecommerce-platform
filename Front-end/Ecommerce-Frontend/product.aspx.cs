using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class product : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            
            
                dynamic prod = sr.getProducts();

                string display = "";

                foreach (Product p in prod)
                {
                    //display += "<div class='row'>";
                    display += "<div class='col-6 col-sm-6 col-md-4 col-lg-4'> ";
                    display += "<div class='item'>";
                    display += "<div class='product-image'> ";
                    display += "<a href = '#' class='rounded-3 product-thumb'>";
                    display += "<a href='singleproduct.aspx?ID=" + p.P_Id + "'><img class='primary blur-up lazyload rounded-3' data-src=" + p.Image + " src =" + p.Image + "/>";
                    display += "<a href='singleproduct.aspx?ID=" + p.P_Id + "'><img class='hover blur-up lazyload rounded-3' data-src=" + p.Image + " src =" + p.Image + "/>";
                    display += "</a>";
                    if (p.DiscountedPrice != 0)
                    {
                        display += "<div class='product-labels'><span class='lbl on-sale rounded'>" + ((p.DiscountedPrice / p.Price) * 100) + "%</span></div>";
                    }
                    //display += "<div class='button - hover'>";
                   // display += "<a href = '#' class='btn btn-wishlist' title ='Wishlist' ><i class='cpr cp-heart' ></i></a>";
                   // display += "<a class='btn pro-addtocart - popup rounded btn-cart btn - primary' href ='#' title ='Add To Cart'><i class='cps cp-shopping-cart' ></i></a>";
                   // display += "</div>";
                    display += "</div>";
                    display += "<div class='product-details d-flex'>";
                    display += "<div class='product-details-in'>";
                    display += "<div class='h3'><a href='singleproduct.aspx?ID=" + p.P_Id + "'>" + p.Prod_Name + "</a></div>";
                    if (p.DiscountedPrice != 0)
                    {
                        display += "<div class='price-box'><span class='price'>R" + (p.Price - p.DiscountedPrice) + "</span></div>";

                    }
                    else
                    {
                        display += "<div class='price-box'><span class='price'>R" + p.Price + "</span></div>";
                    }
                    display += "</div>";
                    display += "</div>";
                    display += "</div>";
                    display += "</div>";
                    //display += "</div>";
                }
                prodItem.InnerHtml = display;
            
        }
    }
}