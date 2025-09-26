using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace Proj_3
{
    public partial class Proj_3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Sub(object sender, EventArgs e)
        {
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();

                string query = "INSERT INTO entry2 (name) VALUES (@name)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", TextBox1.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            TextBox1.Text = "";

        }
        protected void disp(object sender, EventArgs e)
        {
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString;
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                string query = "SELECT * from entry2";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
        protected void Rwdel(object sender, GridViewDeleteEventArgs e)
        {
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString;
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();
                int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
                string query = "DELETE FROM entry2 WHERE sno = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

            }
            disp(null, null);
        }
        protected void Rwupdt(object sender, GridViewUpdateEventArgs e)
        {
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["Mydb"].ConnectionString;
            int sno = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridView1.Rows[e.RowIndex];
            TextBox txtName = (TextBox)row.FindControl("Txtnm");
            string name = txtName.Text;
            using (MySqlConnection conn = new MySqlConnection(con))
            {
                conn.Open();


                string query = "UPDATE entry2 SET name = @name  WHERE sno  = @sno";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@sno", sno);
                    cmd.ExecuteNonQuery();
                }
            }
            GridView1.EditIndex = -1;
            disp(null, null);
        }
        protected void Rwedt(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            disp(null, null);

        }
        protected void Cnledt(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            disp(null, null);
        }
    }
}

