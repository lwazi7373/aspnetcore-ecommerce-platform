using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class the_invoice : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            int numItems = Convert.ToInt32(Session["iternum"]);
            string display = "";

            for (int i = 1; i <= numItems; i++)
            {
                string prod = "prod" + i;
                var item = sr.GetProduct(Convert.ToInt32(Session[prod]));

                display += "<tbody>";
                display += "<td><span>" + item.Brand + "</span></td>";
                display += "<td><span>" + item.Description + "</span></td>";
                display += "<td><span data - prefix> R </span><span>" + item.Price + "</span></td>";
                display += "</tbody>";
            }
            itemsField.InnerHtml = display;

            decimal totPrice = Convert.ToDecimal(Session["totalPrice"]);
            decimal pointsEarned = sr.CalcPointsEarned(totPrice);
            int userID = Convert.ToInt32(Session["logged"]);
            var makeInv = sr.makeInvoice(userID, totPrice, DateTime.Now, pointsEarned);
            
            if (makeInv != 0)
            {
                string dispStatus = "";

                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Purchase successful!</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                invNum.Value = Convert.ToString(makeInv);
                var inv = sr.GetInvoice(makeInv);
                invDate.Value = Convert.ToString(inv.Date_);
                amountDue.Value = Convert.ToString(Math.Round(totPrice, 2));
                total.Value = Convert.ToString(Math.Round(totPrice, 2)); ;
                amountPaid.Value = Convert.ToString(Math.Round(totPrice, 2)); ;
                points.Value = Convert.ToString(Math.Round(pointsEarned, 2)); ;
            }
            else
            {
                string dispStatus = "";

                dispStatus += "<div class='alert' style='background-color: red;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Failed!</strong> Could not generate your invoice";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
            }
            

        }
    }
}