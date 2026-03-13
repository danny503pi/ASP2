using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ejercicio1_6925768
{
    public partial class ProductsEnterCookies : System.Web.UI.Page
    {

       
       
        protected void btnConfirm_Click(object sender, EventArgs e)
        { // 01 Guardar las cookies
            Response.Cookies["ddlCategory"].Value = ddlCategory.SelectedValue;
            Response.Cookies["ddlSupplier"].Value = ddlSupplier.SelectedValue;
            Response.Cookies["strProduct"].Value = txtProduct.Text;
            Response.Cookies["strDescription"].Value = txtDescription.Text;
            Response.Cookies["strImage"].Value = txtImage.Text;
            Response.Cookies["decPrice"].Value = txtPrice.Text;
            Response.Cookies["bytNumberInStock"].Value = txtNumberInStock.Text;
            Response.Cookies["bytNumberOnOrder"].Value = txtNumberOnOrder.Text;
            Response.Cookies["bytReorderLevel"].Value = txtReorderLevel.Text;

            // 02 Redirigir a la página de confirmación
            Response.Redirect("ProductConfirmCookies.aspx");    
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cookies["Cookie Name"].Expires = DateTime.Now.AddMonths(6);

        }
    }
}