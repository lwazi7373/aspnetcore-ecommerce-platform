using HashPass;
using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class login : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["iternum"] = 0;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string dispLogStatus = "";
            int logged = sr.UserLogin(lgnEmail.Text, Secrecy.HashPassword(lgnPassword.Text));
            if (logged != 0)
            {
                Session["logged"] = logged;
                bool man = sr.isManager(logged);
                if (man)
                {
                    Response.Redirect("manager.aspx");
                }
                else
                {
                    Response.Redirect("index.aspx");

                }

            }
            else
            {
                dispLogStatus += "<div class='alert' style='background-color: red;'>";
                dispLogStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispLogStatus += "<strong>Login failed!</strong> Check you email and password and try again";
                dispLogStatus += "</div>";

                logStatus.InnerHtml = dispLogStatus;
                logStatus.Visible = true;
            }
        }
    }
}