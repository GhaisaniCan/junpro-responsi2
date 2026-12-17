using Npgsql;
using System.Data;

namespace junpro_responsi2
{
    public partial class Form1 : Form
    {
        private const string DefaultConnectionString = "Host=localhost;Username=postgres;Password=informatika;Database=junpro-responsi-grk";
        private readonly string connectionString = Environment.GetEnvironmentVariable("JUNPRO_CONNECTION_STRING") ?? DefaultConnectionString;
        private int? selectedDeveloperId;

        public Form1()
        {
            InitializeComponent();
        }

        private void txtNamaDev_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbStatusKontrak.Items.AddRange(new object[] { "freelance", "full time" });
            cbStatusKontrak.SelectedIndex = 0;

            try
            {
                LoadProjects();
                LoadDevelopers();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!TryReadForm(out var name, out var projectId, out var status, out var features, out var bugs))
            {
                return;
            }

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();
                using var command = new NpgsqlCommand(
                    "SELECT fn_insert_developer(@nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)",
                    connection);
                AddDeveloperParameters(command, name, projectId, status, features, bugs);

                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                {
                    MessageBox.Show("Developer tidak berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDeveloperId is null)
            {
                MessageBox.Show("Pilih developer yang akan diubah.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadForm(out var name, out var projectId, out var status, out var features, out var bugs))
            {
                return;
            }

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();
                using var command = new NpgsqlCommand(
                    "SELECT fn_update_developer(@id, @nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)",
                    connection);
                command.Parameters.AddWithValue("id", selectedDeveloperId.Value);
                AddDeveloperParameters(command, name, projectId, status, features, bugs);

                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                {
                    MessageBox.Show("Developer tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDeveloperId is null)
            {
                MessageBox.Show("Pilih developer yang akan dihapus.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Hapus developer yang dipilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();
                using var command = new NpgsqlCommand("SELECT fn_delete_developer(@id)", connection);
                command.Parameters.AddWithValue("id", selectedDeveloperId.Value);

                if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                {
                    MessageBox.Show("Developer tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void cbNamaProyek_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cbStatusKontrak_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvData.Rows[e.RowIndex].DataBoundItem is not DataRowView row)
            {
                return;
            }

            selectedDeveloperId = row.Row.Field<int>("id");
            txtNamaDev.Text = row.Row.Field<string>("nama") ?? string.Empty;
            cbNamaProyek.Text = row.Row.Field<string>("nama_proyek") ?? string.Empty;
            cbStatusKontrak.Text = row.Row.Field<string>("status_kontrak") ?? string.Empty;
            txtFiturSelesai.Text = row.Row.Field<int>("fitur_selesai").ToString();
            txtJumlahBug.Text = row.Row.Field<int>("jumlah_bug").ToString();
        }

        private void LoadProjects()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            using var adapter = new NpgsqlDataAdapter("SELECT * FROM fn_list_proyek()", connection);
            var projects = new DataTable();
            adapter.Fill(projects);
            cbNamaProyek.DataSource = projects;
            cbNamaProyek.DisplayMember = "nama_proyek";
            cbNamaProyek.ValueMember = "id";
        }

        private void LoadDevelopers()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            using var adapter = new NpgsqlDataAdapter("SELECT * FROM fn_list_developer()", connection);
            var developers = new DataTable();
            adapter.Fill(developers);
            dgvData.DataSource = developers;
            dgvData.Columns["id"].Visible = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.ReadOnly = true;
        }

        private bool TryReadForm(out string name, out int projectId, out string status, out int features, out int bugs)
        {
            name = txtNamaDev.Text.Trim();
            projectId = 0;
            status = cbStatusKontrak.Text;
            features = 0;
            bugs = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Nama developer wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cbNamaProyek.SelectedValue is not int selectedProjectId)
            {
                MessageBox.Show("Pilih proyek.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            projectId = selectedProjectId;
            if (status is not ("freelance" or "full time"))
            {
                MessageBox.Show("Pilih status kontrak yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtFiturSelesai.Text, out features) || features < 0 ||
                !int.TryParse(txtJumlahBug.Text, out bugs) || bugs < 0)
            {
                MessageBox.Show("Fitur selesai dan jumlah bug harus berupa angka 0 atau lebih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static void AddDeveloperParameters(NpgsqlCommand command, string name, int projectId, string status, int features, int bugs)
        {
            command.Parameters.AddWithValue("nama_dev", name);
            command.Parameters.AddWithValue("id_proyek", projectId);
            command.Parameters.AddWithValue("status_kontrak", status);
            command.Parameters.AddWithValue("fitur_selesai", features);
            command.Parameters.AddWithValue("jumlah_bug", bugs);
        }

        private void ClearForm()
        {
            selectedDeveloperId = null;
            txtNamaDev.Clear();
            txtFiturSelesai.Clear();
            txtJumlahBug.Clear();
            if (cbNamaProyek.Items.Count > 0)
            {
                cbNamaProyek.SelectedIndex = 0;
            }
            cbStatusKontrak.SelectedIndex = 0;
            dgvData.ClearSelection();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show($"Operasi database gagal: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
