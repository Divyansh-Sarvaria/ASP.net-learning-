using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proj1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void BtnClk(object sender, EventArgs e)
        {
            label1.Text = " Hellow  " + text_box.Text;
        }
        protected void BtnChk(object sender, EventArgs e)
        {
            if (check_box.Checked)
            {
                label2.Text = "Checked";
            }
            else
            {
                label2.Text = "Unchecked";
            }
        }
        protected void BtnGender_Click(object sender, EventArgs e)
        {
            if (rdbtnMale.Checked)
            {
                lblGenderResult.Text = "Male Chosen";
            }
            else if (rdBtnfeMale.Checked)
            {
                lblGenderResult.Text = "Female Chosen";
            }
        }
        protected void BtnCountry_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(dropdown.SelectedValue))
                lblCountryResult.Text = "You have selected: " + dropdown.SelectedValue;
            else
                lblCountryResult.Text = "Please select a country!";
        }
    }
}