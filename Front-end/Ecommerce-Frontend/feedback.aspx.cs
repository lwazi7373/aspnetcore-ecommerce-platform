using IFM2B_Group_Prac.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class feedback : System.Web.UI.Page
    {
        Service1Client sr = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            var theFeedbacks = sr.GetFeedback();
            string display = "";
            foreach (var feed in theFeedbacks)
            {
                display += "<div>";
                display += "Name: " + feed.Name; ;
                display += "<br/>";
                display += "Phone: " + feed.Phone;
                display += "<br/>";
                display += "Email: " + feed.Email;
                display += "<br/>";
                display += "Message: " + feed.Message;
                display += "<br/>";
                display += "<br/>";
            }
            feedbackField.InnerHtml = display;
        }
    }
}