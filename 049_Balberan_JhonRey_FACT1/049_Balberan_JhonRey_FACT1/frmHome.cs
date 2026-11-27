using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data;

namespace _049_Balberan_JhonRey_FACT1
{
    public partial class frmHome : Form
    {
        string connStr = "server=localhost; database=dbschool; uid=root; pwd=uslt; port=3306";
        string sex;
        public frmHome()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text)
                || string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtAddress.Text)
                || (radMale.Checked == false && radFemale.Checked == false))
            {
                MessageBox.Show("Fill in required fields!");
            }
            else
            {
                if (radMale.Checked)
                {
                    sex = "Male";
                }
                else
                {
                    sex = "Female";
                }
                MySqlConnection connection = new MySqlConnection(connStr);
                string query = $"INSERT INTO `dbschool`.`students` (`first_name`, `last_name`, `sex`, `address`, `age`) VALUES ('{txtFName.Text}', '{txtLName.Text}', '{sex}', '{txtAddress.Text}', '{int.Parse(txtAge.Text)}');";
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();

                LoadRecords();
                MessageBox.Show("Record successfully saved!");
                txtFName.Clear();
                txtLName.Clear();
                txtAge.Clear();
                txtAddress.Clear();
                radMale.Checked = false;
                radFemale.Checked = false;
            }
        }

        private void btnViewUpdate_Click(object sender, EventArgs e)
        {
            frmUpdate frmUpdate = new frmUpdate();
            frmUpdate.txtId.Text = dgvStudents.SelectedRows[0].Cells[0].Value.ToString();
            frmUpdate.txtFName.Text = dgvStudents.SelectedRows[0].Cells[1].Value.ToString();
            frmUpdate.txtLName.Text = dgvStudents.SelectedRows[0].Cells[2].Value.ToString();
            if (dgvStudents.SelectedRows[0].Cells[3].Value.ToString() == "Male")
            {
                frmUpdate.radMale.Checked = true;
            }
            else
            {
                frmUpdate.radFemale.Checked = true;
            }
            frmUpdate.txtAddress.Text = dgvStudents.SelectedRows[0].Cells[4].Value.ToString();
            frmUpdate.txtAge.Text = dgvStudents.SelectedRows[0].Cells[5].Value.ToString();
            frmUpdate.ShowDialog();
            LoadRecords();
        }

        void LoadRecords()
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT student_id, first_name AS 'FIRST NAME', last_name AS 'LAST NAME', sex AS 'SEX', address AS 'ADDRESS', age FROM students;";
            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dtStudents = new DataTable();
            adapter.Fill(dtStudents);
            dgvStudents.DataSource = dtStudents;
            dgvStudents.Columns["student_id"].Visible = false;
            dgvStudents.Columns["age"].Visible = false;
            connection.Close();
        }
    }
}
