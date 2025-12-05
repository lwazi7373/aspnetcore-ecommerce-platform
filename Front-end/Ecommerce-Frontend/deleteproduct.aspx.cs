using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class deleteproduct : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnDeleteProd_Click(object sender, EventArgs e)
        {
            var prod = sr.GetProduct(Convert.ToInt32(prodID.Text));
            if (prod != null)
            {
                string status = "";
                bool delProd = sr.DeleteProd(Convert.ToInt32(prodID.Text));
                if (delProd)
                {
                    status += "<div class='alert' style='background-color: green;'>";
                    status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                    status += "<strong>Product successfully deleted</strong>";
                    status += "</div>";

                    deleteStatus.InnerHtml = status;
                    deleteStatus.Visible = true;
                }
                else
                {
                    status += "<div class='alert' style='background-color: red;'>";
                    status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                    status += "<strong>Product deletion failed</strong>";
                    status += "</div>";

                    deleteStatus.InnerHtml = status;
                    deleteStatus.Visible = true;
                }
            }
            else
            {
                string dispStatus = "";
                dispStatus = "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus = "<strong>Product does not exist in our databse</strong>";

                deleteStatus.InnerHtml = dispStatus;
                deleteStatus.Visible = true;
            }

        }
    }
}