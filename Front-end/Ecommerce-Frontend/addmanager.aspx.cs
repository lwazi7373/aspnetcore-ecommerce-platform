using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class addmanager : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddMan_Click(object sender, EventArgs e)
        {
            bool addManager = sr.AddMan(manName.Text, manSurname.Text, manEmail.Text, manPhone.Text, manSAddress.Text, manSurburb.Text, manPCode.Text, manPassword.Text, "Manager");
            if (addManager)
            {
                string status = "";
                status += "<div class='alert' style='background-color: green;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Manager successfully added</strong>";
                status += "</div>";

                manstatus.InnerHtml = status;
                manstatus.Visible = true;
            }
            else
            {
                string status = "";
                status += "<div class='alert' style='background-color: red;'>";
                status += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                status += "<strong>Manager adding failed</strong>";
                status += "</div>";

                manstatus.InnerHtml = status;
                manstatus.Visible = true;
            }
        }
    }
}