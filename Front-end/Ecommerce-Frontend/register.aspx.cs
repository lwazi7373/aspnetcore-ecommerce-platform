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
    public partial class register : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            var userExists = sr.UserExist(sgnEmail.Text);
            if (userExists)
            {
                string successStatus = "";
                successStatus += "<div class='alert' style='background-color: red;'>";
                successStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                successStatus += "<strong>User already exits!</strong> Proceed to login page";
                successStatus += "</div>";

                status.InnerHtml = successStatus;
                status.Visible = true;
            }
            else
            {
                if (sgnPassword != sgnConfirmPassword)
                {
                    string successStatus = "";
                    successStatus += "<div class='alert' style='background-color: red;'>";
                    successStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                    successStatus += "<strong>Passwords do not match!</strong>";
                    successStatus += "</div>";

                    status.InnerHtml = successStatus;
                    status.Visible = true;
                }
                else
                {
                    string uType = "Customer";
                    bool signup = sr.UserRegister(sgnName.Text, sgnSurname.Text, sgnEmail.Text, sgnPhone.Text, sgnSAddress.Text, sgnSurburb.Text, sgnPCode.Text, Secrecy.HashPassword(sgnPassword.Text), uType);
                    if (signup)
                    {
                        Response.Redirect("login.aspx");
                    }
                    else
                    {
                        string successStatus = "";
                        successStatus += "<div class='alert' style='background-color: red;'>";
                        successStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                        successStatus += "<strong>User registration failed!</strong> Please try again later";
                        successStatus += "</div>";

                        status.InnerHtml = successStatus;
                        status.Visible = true;
                    }
                }

            }
        }
    }
}