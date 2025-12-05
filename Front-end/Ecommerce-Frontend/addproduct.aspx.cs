using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class addproduct : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddProd_Click(object sender, EventArgs e)
        {
            bool addProduct = sr.AddProd(prodBrand.Text, prodCategory.Text, prodType.Text, prodName.Text, Convert.ToDecimal(prodPrice.Text), Convert.ToDecimal(prodDiscount.Text), prodImg.Text, Convert.ToInt32(prodStock.Text), prodDescription.Text, Convert.ToInt32(prodSold.Text));
            if (addProduct)
            {
                string status = "";
                status += "<div class='alert' style='background-color: green;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Product sucessfully added</strong>";
                status += "</div>";

                prodstatus.InnerHtml = status;
                prodstatus.Visible = true;
            }
            else
            {
                string status = "";
                status += "<div class='alert' style='background-color: red;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Failed!</strong>Could not add product";
                status += "</div>";

                prodstatus.InnerHtml = status;
                prodstatus.Visible = true;
            }
        }
    }
}