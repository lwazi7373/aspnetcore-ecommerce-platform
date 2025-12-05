using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFM2B_Group_Prac
{
    public partial class manager : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddMan_Click(object sender, EventArgs e)
        {
            Response.Redirect("addmanager.aspx");
        }

        protected void btnAddProd_Click(object sender, EventArgs e)
        {
            Response.Redirect("addproduct.aspx");
        }

        protected void btnEditProd_Click(object sender, EventArgs e)
        {
            Response.Redirect("editproduct.aspx");
        }

        protected void btnDeleteProd_Click(object sender, EventArgs e)
        {
            Response.Redirect("deleteproduct.aspx");
        }

        protected void btnReport_Click(object sender, EventArgs e)
        {
            Response.Redirect("reports.aspx");
        }
    }
}