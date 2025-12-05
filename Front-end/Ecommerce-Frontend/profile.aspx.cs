using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class profile : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            if (id == 0)
            {
                Response.Redirect("login.aspx");
            }
        }

        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            changePassField.Visible = true;
            changeAddressField.Visible = false;
            changeContactsField.Visible = false;
        }

        protected void changeAdress_Click(object sender, EventArgs e)
        {
            changeAddressField.Visible = true;
            changePassField.Visible = false;
            changeContactsField.Visible = false;
        }

        protected void changeContacts_Click(object sender, EventArgs e)
        {
            changeContactsField.Visible = true;
            changePassField.Visible = false;
            changeAddressField.Visible = false;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["logged"] = 0;
            Response.Redirect("index.aspx");
        }

        protected void btnUpdatePass_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            var editPass = sr.ChangePassword(id, oldPass.Text, newPass.Text);

            if (editPass)
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Password successfully updated</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }
            else
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: red;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Password update failed</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }
        }

        protected void btnUpdateAddress_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            var editAddress = sr.ChangeAdress(id, newSAddress.Text, newSuburb.Text, newPost.Text);
            if (editAddress)
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Address succesfully updated</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }
            else
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: red;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Address update failed</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            bool editContacts = sr.ChangeContacts(id, newEmail.Text, newPhone.Text);
            if (editContacts)
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Contacts succesfully updated</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }
            else
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color:red;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Contacts update failed</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
                changeAddressField.Visible = false;
                changePassField.Visible = false;
                changeContactsField.Visible = false;
            }
        }

        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Session["logged"]);
            bool delAcc = sr.DeleteAccount(id);
            if (delAcc)
            {
                var theUser = sr.GetUser(id);
                if (theUser != null)
                {
                    theUser.Active = 0;
                    Session["logged"] = 0;
                    Response.Redirect("index.aspx");
                }
                else
                {
                    string dispStatus = "";
                    dispStatus += "<div class='alert' style='background-color: red;'>";
                    dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                    dispStatus += "<strong>User does not exist</strong>";
                    dispStatus += "</div>";

                    status.InnerHtml = dispStatus;
                    status.Visible = true;
                }
            }
            else
            {
                string dispStatus = "";
                dispStatus += "<div class='alert' style='background-color: green;'>";
                dispStatus += "<span class='closebtn' onclick='this.parentElement.style.display='none';'>&times;</span>";
                dispStatus += "<strong>Account deletion failed. Try again later</strong>";
                dispStatus += "</div>";

                status.InnerHtml = dispStatus;
                status.Visible = true;
            }
        }
    }
}