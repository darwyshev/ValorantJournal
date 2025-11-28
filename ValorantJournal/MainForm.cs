using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ValorantJournal
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadData();
        }

        Database db = new Database();

        private void LoadData()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM stats", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStats.DataSource = dt;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (dgvStats.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvStats.SelectedRows[0].Cells["id"].Value);

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE stats SET agent=@a, score=@s, kills=@k, play_date=@d WHERE id=@id",
                    conn
                );

                cmd.Parameters.AddWithValue("@a", txtAgent.Text);
                cmd.Parameters.AddWithValue("@s", (int)numScore.Value);
                cmd.Parameters.AddWithValue("@k", (int)numKills.Value);
                cmd.Parameters.AddWithValue("@d", dtDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                LoadData();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO stats (agent, score, kills, play_date) VALUES (@a, @s, @k, @d)",
                    conn
                );

                cmd.Parameters.AddWithValue("@a", txtAgent.Text);
                cmd.Parameters.AddWithValue("@s", (int)numScore.Value);
                cmd.Parameters.AddWithValue("@k", (int)numKills.Value);
                cmd.Parameters.AddWithValue("@d", dtDate.Value.ToString("yyyy-MM-dd"));

                cmd.ExecuteNonQuery();
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStats.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvStats.SelectedRows[0].Cells["id"].Value);

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM stats WHERE id=@id",
                    conn
                );

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                LoadData();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }

}
