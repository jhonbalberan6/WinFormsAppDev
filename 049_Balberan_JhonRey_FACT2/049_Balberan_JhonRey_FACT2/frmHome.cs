using MySql.Data.MySqlClient;
using Org.BouncyCastle.Utilities.Encoders;
using System.Data;

namespace _049_Balberan_JhonRey_FACT2
{
    public partial class frmHome : Form
    {
        string connStr = "server=localhost; database=dbFurniture; uid=root; pwd=uslt; port=3306";

        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            LoadRecords();
        }

        void LoadRecords()
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT furniture_id, name AS 'Furniture', net_weight AS 'Net Weight', wood_type AS 'Wood Type' FROM furniture;";
            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dtStudents = new DataTable();
            adapter.Fill(dtStudents);
            dgvFurniture.DataSource = dtStudents;
            dgvFurniture.Columns["furniture_id"].Visible = false;
            connection.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtNetWeight.Text) || cmbWoodTypes.SelectedIndex == -1)
            {
                MessageBox.Show("Fill in required fields!");
            }
            else
            {
                MySqlConnection connection = new MySqlConnection(connStr);
                string query = $"INSERT INTO dbFurniture.furniture (name, net_weight, wood_type) VALUES ('{txtName.Text}', {double.Parse(txtNetWeight.Text)}, '{cmbWoodTypes.Text}');";
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();

                LoadRecords();
                MessageBox.Show("Record successfully saved!");
                txtName.Clear();
                txtNetWeight.Clear();
                cmbWoodTypes.SelectedIndex = -1;
            }
        }

        private void dgvFurniture_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvFurniture.ClearSelection();
                dgvFurniture.Rows[e.RowIndex].Selected = true;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadRecords();
                return;
            }

            MySqlConnection connection = new MySqlConnection(connStr);
            string query = $"SELECT furniture_id, name AS 'Furniture', net_weight AS 'Net Weight', wood_type AS 'Wood Type' FROM furniture WHERE name = '{txtSearch.Text}';";
            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dtStudents = new DataTable();
            adapter.Fill(dtStudents);
            dgvFurniture.DataSource = dtStudents;
            dgvFurniture.Columns["furniture_id"].Visible = false;
            connection.Close();
        }
    }
}
