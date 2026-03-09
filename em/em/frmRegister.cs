using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace em
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string firstname = txtFirstname.Text.Trim();
            string lastname = txtLastname.Text.Trim();
            string course = cmbCourse.Text.Trim();
            string password = txtPassword.Text.Trim();
            string section = cmbSection.Text.Trim();

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = " INSERT INTO student_account (username, firstname, lastname, course, password, section ) VALUES (@usernameValue, @firstnameValue, @lastnameValue, @courseValue, @passwordValue, @sectionValue)";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                
                cmd.Parameters.AddWithValue("@usernameValue", username);
                cmd.Parameters.AddWithValue("@firstnameValue", firstname);
                cmd.Parameters.AddWithValue("@lastnameValue", lastname);
                cmd.Parameters.AddWithValue("@courseValue", course);
                cmd.Parameters.AddWithValue("@passwordValue", password);
                cmd.Parameters.AddWithValue("@sectionValue", section);
                
                cmd.ExecuteNonQuery();
                MessageBox.Show("OMSIM");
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
