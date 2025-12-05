using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class editproduct : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGetProd_Click(object sender, EventArgs e)
        {
            var prod = sr.GetProduct(Convert.ToInt32(prodID.Text));
            if (prod != null)
            {
                editBrand.Text = prod.Brand;
                editCategory.Text = prod.Category;
                editType.Text = prod.Item_Type;
                editName.Text = prod.Prod_Name;
                editPrice.Text = Convert.ToString(prod.Price);
                editDiscount.Text = Convert.ToString(prod.DiscountedPrice);
                editImg.Text = prod.Image;
                editStock.Text = Convert.ToString(prod.Stock);
                editDescription.Text = prod.Description;
                editSold.Text = Convert.ToString(prod.Sold);

                frmEditProd.Visible = true;

            }
            else
            {
                string successStatus = "";
                successStatus = "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                successStatus = "<strong>Product does not exist in our database</strong>";

                checkstatus.InnerHtml = successStatus;
                checkstatus.Visible = true;
            }
        }

        protected void btnEditProd_Click(object sender, EventArgs e)
        {
            var editProd = sr.EditProd(Convert.ToInt32(prodID.Text), editBrand.Text, editCategory.Text, editType.Text, editName.Text, Convert.ToDecimal(editPrice.Text), Convert.ToDecimal(editDiscount.Text), editImg.Text, Convert.ToInt32(editStock.Text), editDescription.Text, Convert.ToInt32(editSold.Text));
            string status = "";
            if (editProd)
            {
                status += "<div class='alert' style='background-color: green;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Product successfully edited!</strong>";
                status += "</div>";

                editstatus.InnerHtml = status;
                editstatus.Visible = true;
            }
            else
            {
                status += "<div class='alert' style='background-color: red;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Failed!</strong> Could not edit product";
                status += "</div>";

                editstatus.InnerHtml = status;
                editstatus.Visible = true;
            }
        }
    }
}