using MySql.Data.MySqlClient;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _049_Balberan_JhonRey_FACT1
{
    public partial class frmUpdate : Form
    {
        string connStr = "server=localhost; database=dbschool; uid=root; pwd=uslt; port=3306";
        string sex;
        public frmUpdate()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text)
                || string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtAddress.Text)
                || (radMale.Checked == false && radFemale.Checked == false))
            {
                MessageBox.Show("Fill in required fields!");
                return;
            }
            if (radMale.Checked)
            {
                sex = "Male";
            }
            else
            {
                sex = "Female";
            }
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = $"UPDATE `dbschool`.`students` SET `first_name` = '{txtFName.Text}', `last_name` = '{txtLName.Text}', `sex` = '{sex}', `address` = '{txtAddress.Text}', `age` = {int.Parse(txtAge.Text)} WHERE `student_id` = {int.Parse(txtId.Text)};";
            connection.Open();
            MySqlCommand cmd = new MySqlCommand(query, connection);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Successfully updated!");
            this.Close();
        }
    }
}
