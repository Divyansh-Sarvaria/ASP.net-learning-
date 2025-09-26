using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Web.UI.WebControls;
namespace Proj_1
{
    public partial class Proj_1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Btn1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("INSERT INTO entrys(name, class) VALUES (@nmtext, @Clstext)", con))
                {
                    cmd.Parameters.AddWithValue("@nmtext", nmtext.Text);
                    cmd.Parameters.AddWithValue("@Clstext", Clstext.Text);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    Label2.Text = rows > 0 ? "Data Inserted Successfully" : "Data Not Inserted";
                }
            }
        }
        protected void Btn2_Click(object sender, EventArgs e)
        {
            bndGrd();
        }
        private void bndGrd()
        {
            using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM entrys", con))
                {
                    using (MySqlDataAdapter sda = new MySqlDataAdapter(cmd))
                    {
                        System.Data.DataTable dt = new System.Data.DataTable();
                        sda.Fill(dt);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
        }
        protected void Grdvw1_REdt(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            bndGrd();
        }
        protected void grdvwR1updtng(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            string name = ((TextBox)GridView1.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string cls = ((TextBox)GridView1.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("UPDATE ENTRYS SET NAME = @name , CLASS = @cls WHERE ID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@NAME", name);
                    cmd.Parameters.AddWithValue("@cls", cls);
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            GridView1.EditIndex = -1;
            bndGrd();
        }

        protected void grdvwR1CnclEdt(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            bndGrd();
        }
        protected void grdvwR1Delete(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value); // get the primary key of the row

            using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("DELETE FROM entrys WHERE id=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            bndGrd(); // refresh the GridView after deletion
        }



    }
}


