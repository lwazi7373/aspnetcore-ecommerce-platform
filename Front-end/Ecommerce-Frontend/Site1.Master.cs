using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);


            bool checkMan = sr.isManager(id);


            if (id != 0)
            {
                var user = sr.GetUser(id);
                string dispNavBar = "";

                if (checkMan)
                {
                    dispNavBar += "<ul class='navbar-nav mr-auto'>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='index.aspx'>Home</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item active'>";
                    dispNavBar += "<a class='nav-link' href='manager.aspx'>Manage</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='product.aspx'>Products</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='feedback.aspx'>Customer feedback</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item d_none'>";
                    dispNavBar += "<li>|</li>";
                    dispNavBar += "<a class='nav-link' href='profile.aspx'>" + user.Name + "</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "</ul>";

                    navbar.InnerHtml = dispNavBar;
                }
                else
                {
                    dispNavBar += "<ul class='navbar-nav mr-auto'>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='index.aspx'>Home</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item active'>";
                    dispNavBar += "<a class='nav-link' href='about.aspx'>About</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='product.aspx'>Products</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='contact.aspx'>Contact Us</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item'>";
                    dispNavBar += "<a class='nav-link' href='cart.aspx'>Cart</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "<li class='nav-item d_none'>";
                    dispNavBar += "<li>|</li>";
                    dispNavBar += "<a class='nav-link' href='profile.aspx'>" + user.Name + "</a>";
                    dispNavBar += "</li>";
                    dispNavBar += "</ul>";

                    navbar.InnerHtml = dispNavBar;
                }

            }
            else
            {
                string dispNavBar = "";
                dispNavBar += "<ul class='navbar-nav mr-auto'>";
                dispNavBar += "<li class='nav-item'>";
                dispNavBar += "<a class='nav-link' href='index.aspx'>Home</a>";
                dispNavBar += "</li>";
                dispNavBar += "<li class='nav-item active'>";
                dispNavBar += "<a class='nav-link' href='about.aspx'>About</a>";
                dispNavBar += "</li>";
                dispNavBar += "<li class='nav-item'>";
                dispNavBar += "<a class='nav-link' href='product.aspx'>Products</a>";
                dispNavBar += "</li>";
                dispNavBar += "<li class='nav-item'>";
                dispNavBar += "<a class='nav-link' href='contact.aspx'>Contact Us</a>";
                dispNavBar += "</li>";
                dispNavBar += "<li class='nav-item d_none'>";
                dispNavBar += "<a class='nav-link' href='login.aspx'>Login / Register</a>";
                dispNavBar += "</li>";
                dispNavBar += "</ul>";

                navbar.InnerHtml = dispNavBar;
            }


        }
    }
}