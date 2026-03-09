using MySql.Data.MySqlClient;

namespace em
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }



        private void button1_Click_1(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "SELECT COUNT(*) FROM student_account where username=@UsernameValue AND password=@PasswordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@UsernameValue", username);
                cmd.Parameters.AddWithValue("@PasswordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong username or Password");

                }

                else
                {
                    MessageBox.Show("Login Successfully!");

                    new frmDashboard().Show();
                    this.Hide();

                }
            }
            catch
            {

            }

            finally
            {
                db.Close();
            }
        }
    }
}
