#nullable disable
using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

public partial class Form1 : Form
{
    private string connString = "Host=localhost;Port=5432;" +
        "Username=postgres;Password=akhnaf123;Database=responsi";
    private NpgsqlConnection conn;
    private NpgsqlCommand cmd;
    private string selectedId = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            conn = new NpgsqlConnection(connString); conn.Open();
            cmd = new NpgsqlCommand("SELECT * FROM project ORDER BY id_project", conn);
            DataTable t = new DataTable(); t.Load(cmd.ExecuteReader());
            conn.Close();
            comboBox1.DataSource = t;
            comboBox1.DisplayMember = "nama_project";
            comboBox1.ValueMember = "id_project";
            comboBox2.Items.AddRange(new string[] { "Fulltime", "Freelance" });
            dataGridView1.AllowUserToAddRows = false;
            LoadData();
            ClearForm();
        }
        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
    }

    private void LoadData()
    {
        conn = new NpgsqlConnection(connString); conn.Open();
        cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);
        DataTable dt = new DataTable(); dt.Load(cmd.ExecuteReader());
        dataGridView1.DataSource = dt;
        conn.Close();

        dataGridView1.Columns["_id_dev"].HeaderText = "ID";
        dataGridView1.Columns["_nama"].HeaderText = "Developer Name";
        dataGridView1.Columns["_id_project"].Visible = false;
        dataGridView1.Columns["_nama_project"].HeaderText = "Project";
        dataGridView1.Columns["_status"].HeaderText = "Status";
        dataGridView1.Columns["_features"].HeaderText = "Features";
        dataGridView1.Columns["_bugs"].HeaderText = "Bugs";
        dataGridView1.Columns["_score"].HeaderText = "Score";
        dataGridView1.Columns["_gaji"].HeaderText = "Total_Salary";
        dataGridView1.Columns["_gaji"].DefaultCellStyle.Format = "N0";
        dataGridView1.Columns["_sisa_budget"].HeaderText = "Sisa Budget";
        dataGridView1.Columns["_sisa_budget"].DefaultCellStyle.Format = "N0";
        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
    }

    private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = dataGridView1.Rows[e.RowIndex];
        selectedId = r.Cells["_id_dev"].Value.ToString();
        textBox1.Text = r.Cells["_nama"].Value.ToString();
        comboBox1.SelectedValue = r.Cells["_id_project"].Value.ToString();
        comboBox2.SelectedItem = r.Cells["_status"].Value.ToString();
        textBox2.Text = r.Cells["_features"].Value.ToString();
        textBox3.Text = r.Cells["_bugs"].Value.ToString();
    }

    private Developer BuatDeveloper()
    {
        Developer d;
        if (comboBox2.Text == "Fulltime") d = new FulltimeDeveloper();
        else if (comboBox2.Text == "Freelance") d = new FreelanceDeveloper();
        else throw new Exception("Pilih Contract Status!");
        if (comboBox1.SelectedValue == null) throw new Exception("Pilih Project!");
        d.Nama = textBox1.Text;
        d.IdProject = comboBox1.SelectedValue.ToString();
        d.Features = int.Parse(textBox2.Text);
        d.Bugs = int.Parse(textBox3.Text);
        return d;
    }

    private void IsiParameter(Developer d)
    {
        cmd.Parameters.AddWithValue("@nama", d.Nama);
        cmd.Parameters.AddWithValue("@id_project", d.IdProject);
        cmd.Parameters.AddWithValue("@status", d.Status);
        cmd.Parameters.AddWithValue("@features", d.Features);
        cmd.Parameters.AddWithValue("@bugs", d.Bugs);
    }

    private void TampilHasil(int hasil)
    {
        if (hasil == 1) MessageBox.Show("Berhasil!");
        else if (hasil == 2) MessageBox.Show("Gagal: melebihi budget project!");
        else MessageBox.Show("Gagal!");
    }

    private void ClearForm()
    {
        selectedId = "";
        textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
        comboBox1.SelectedIndex = -1; comboBox2.SelectedIndex = -1;
    }

    private void btn_Insert_Click(object sender, EventArgs e)
    {
        try
        {
            Developer d = BuatDeveloper();
            conn = new NpgsqlConnection(connString); conn.Open();
            cmd = new NpgsqlCommand(
                "SELECT dev_insert(@nama, @id_project, @status, @features, @bugs)", conn);
            IsiParameter(d);
            int hasil = (int)cmd.ExecuteScalar();
            conn.Close();
            TampilHasil(hasil);
            LoadData();
            if (hasil == 1) ClearForm();
        }
        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
    }

    private void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {
            if (selectedId == "") throw new Exception("Pilih data di tabel dulu!");
            Developer d = BuatDeveloper();
            conn = new NpgsqlConnection(connString); conn.Open();
            cmd = new NpgsqlCommand(
                "SELECT dev_update(@id_dev, @nama, @id_project, @status, @features, @bugs)", conn);
            cmd.Parameters.AddWithValue("@id_dev", selectedId);
            IsiParameter(d);
            int hasil = (int)cmd.ExecuteScalar();
            conn.Close();
            TampilHasil(hasil);
            LoadData();
            if (hasil == 1) ClearForm();
        }
        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
    }

    private void btn_Delete_Click(object sender, EventArgs e)
    {
        try
        {
            if (selectedId == "") throw new Exception("Pilih data di tabel dulu!");
            if (MessageBox.Show("Yakin hapus data ini?", "Konfirmasi",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            conn = new NpgsqlConnection(connString); conn.Open();
            cmd = new NpgsqlCommand("SELECT dev_delete(@id_dev)", conn);
            cmd.Parameters.AddWithValue("@id_dev", selectedId);
            int hasil = (int)cmd.ExecuteScalar();
            conn.Close();
            TampilHasil(hasil);
            LoadData();
            ClearForm();
        }
        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
    }
}