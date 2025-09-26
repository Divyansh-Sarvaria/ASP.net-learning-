using MySql.Data.MySqlClient;
using System;
using System.Configuration;
namespace Proj2
{
    public partial class Proj2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            label2.Text = "Name = " + " " + TextBox1.Text;
            string connectionString = ConfigurationManager.ConnectionStrings["MyMySQLConnection"].ConnectionString;
            string query = "INSERT INTO users (first_name, last_name) VALUES (@firstName, @lastName)";
            // Create and open a connection in a using block (ensures proper disposal)
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                // Create a command object with the query and connection
                MySqlCommand command = new MySqlCommand(query, connection);

                // Add parameters to the command to safely pass values
                command.Parameters.AddWithValue("@firstName", TextBox1.Text);
                command.Parameters.AddWithValue("@lastName", TextBox2.Text);

                try
                {
                    // Open the connection and execute the query
                    connection.Open();
                    command.ExecuteNonQuery(); // Runs the INSERT command

                    // Display a success message to the user
                    label2.Text = "Name '" + TextBox1.Text + " " + TextBox2.Text + "' stored successfully!";
                }
                catch (Exception ex)
                {
                    // Display an error message if something goes wrong
                    label2.Text = "Error: " + ex.Message;
                }
            }
            // The connection is automatically closed here by the 'using' block
        }
    }
}
