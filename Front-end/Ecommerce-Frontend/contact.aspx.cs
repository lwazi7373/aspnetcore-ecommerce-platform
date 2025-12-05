using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class contact : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnContact_Click(object sender, EventArgs e)
        {
            var createFeedBack = sr.CreateFeedback(contactName.Text, contactEmail.Text, contactPhone.Text, contactMessege.Text);
            if (createFeedBack)
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Message succesfully submitted</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
            }
            else
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: red;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Failed</strong> Couldn't submit your message this time";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
            }
        }
    }
}