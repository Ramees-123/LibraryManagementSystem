using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        string conStr =
@"Server=CR;
Database=LibraryDB;
Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

            this.Text = "Library Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;

            dgvBooks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBooks.RowTemplate.Height = 30;

            dgvBooks.EnableHeadersVisualStyles = false;

            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Navy;

            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvBooks.ColumnHeadersDefaultCellStyle.Font =
    new System.Drawing.Font(
        "Segoe UI",
        10,
        System.Drawing.FontStyle.Bold);

            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;

            btnSave.BackColor = Color.Green;
            btnSave.ForeColor = Color.White;

            btnUpdate.BackColor = Color.DodgerBlue;
            btnUpdate.ForeColor = Color.White;

            btndelete.BackColor = Color.Red;
            btndelete.ForeColor = Color.White;

            btnSearch.BackColor = Color.Orange;
            btnSearch.ForeColor = Color.White;

            btnClear.BackColor = Color.Gray;
            btnClear.ForeColor = Color.White;

            btnExcel.BackColor = Color.ForestGreen;
            btnExcel.ForeColor = Color.White;

            btnDownload.BackColor = Color.Firebrick;
            btnDownload.ForeColor = Color.White;

            btnSave.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btndelete.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnDownload.FlatStyle = FlatStyle.Flat;


            btnSave.Text = "💾 Save";
            btnUpdate.Text = "✏ Update";
            btndelete.Text = "🗑 Delete";
            btnSearch.Text = "🔍 Search";
            btnExcel.Text = "📊 Excel";
            btnDownload.Text = "📄 PDF";
            btnClear.Text = "🔄 Clear";
        }

        private void LoadData()
        {
            SqlConnection con =
                new SqlConnection(conStr);

            string query =
                "SELECT * FROM Books";

            SqlDataAdapter da =
                new SqlDataAdapter(query, con);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            dgvBooks.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con =
                new SqlConnection(conStr);

            string query =
            @"INSERT INTO Books
            (
                LibraryName,
                BookName,
                AuthorName,
                Cost,
                PurchaseDate
            )
            VALUES
            (
                @Library,
                @Book,
                @Author,
                @Cost,
                @Date
            )";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Library",
                textLibary.Text);

            cmd.Parameters.AddWithValue(
                "@Book",
                textbookname.Text);

            cmd.Parameters.AddWithValue(
                "@Author",
                textAuthour.Text);

            cmd.Parameters.AddWithValue(
                "@Cost",
                textCost.Text);

            cmd.Parameters.AddWithValue(
                "@Date",
                dtdate.Value);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Saved");

            LoadData();
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

                textId.Text = row.Cells[0].Value.ToString();
                textLibary.Text = row.Cells[1].Value.ToString();
                textbookname.Text = row.Cells[2].Value.ToString();
                textAuthour.Text = row.Cells[3].Value.ToString();
                textCost.Text = row.Cells[4].Value.ToString();
                dtdate.Value = Convert.ToDateTime(row.Cells[5].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conStr);

            string query =
            @"UPDATE Books
      SET LibraryName=@Library,
          BookName=@Book,
          AuthorName=@Author,
          Cost=@Cost,
          PurchaseDate=@Date
      WHERE Id=@Id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", textId.Text);
            cmd.Parameters.AddWithValue("@Library", textLibary.Text);
            cmd.Parameters.AddWithValue("@Book", textbookname.Text);
            cmd.Parameters.AddWithValue("@Author", textAuthour.Text);
            cmd.Parameters.AddWithValue("@Cost", textCost.Text);
            cmd.Parameters.AddWithValue("@Date", dtdate.Value);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully");

            LoadData();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (textId.Text == "")
            {
                MessageBox.Show("Please select a record first");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);

            string query = "DELETE FROM Books WHERE Id=@Id";
            DialogResult result = MessageBox.Show(
    "Are you sure to delete?",
    "Confirm",
    MessageBoxButtons.YesNo);

            if (result == DialogResult.No)
                return;

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", textId.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Successfully");

            LoadData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conStr);

            string query =
            @"SELECT * FROM Books
      WHERE BookName LIKE @search
      OR AuthorName LIKE @search
      OR LibraryName LIKE @search";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            da.SelectCommand.Parameters.AddWithValue(
                "@search",
                "%" + textSearch.Text + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvBooks.DataSource = dt;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textId.Text = "";
            textLibary.Text = "";
            textbookname.Text = "";
            textAuthour.Text = "";
            textCost.Text = "";
            dtdate.Value = DateTime.Now;

            textSearch.Text = "";

            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Excel.Application excel = new Excel.Application();
            Excel.Workbook wb = excel.Workbooks.Add();
            Excel.Worksheet ws = wb.ActiveSheet;

            for (int i = 0; i < dgvBooks.Columns.Count; i++)
            {
                ws.Cells[1, i + 1] = dgvBooks.Columns[i].HeaderText;
            }

            for (int i = 0; i < dgvBooks.Rows.Count; i++)
            {
                for (int j = 0; j < dgvBooks.Columns.Count; j++)
                {
                    ws.Cells[i + 2, j + 1] =
                    dgvBooks.Rows[i].Cells[j].Value;
                }
            }

            excel.Visible = true;
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                // Save location (Desktop)
                string filePath =
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                    + "\\Books.pdf";

                Document doc = new Document();
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));

                doc.Open();

                PdfPTable table = new PdfPTable(dgvBooks.Columns.Count);

                // Header
                for (int i = 0; i < dgvBooks.Columns.Count; i++)
                {
                    table.AddCell(dgvBooks.Columns[i].HeaderText);
                }

                // Rows
                for (int i = 0; i < dgvBooks.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvBooks.Columns.Count; j++)
                    {
                        var value = dgvBooks.Rows[i].Cells[j].Value;
                        table.AddCell(value != null ? value.ToString() : "");
                    }
                }

                doc.Add(table);
                doc.Close();

                MessageBox.Show("PDF Downloaded on Desktop");

                // Auto open PDF
                Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelHeader_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void grpSearch_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}