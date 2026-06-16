

using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textLibary = new System.Windows.Forms.TextBox();
            this.textbookname = new System.Windows.Forms.TextBox();
            this.textAuthour = new System.Windows.Forms.TextBox();
            this.textCost = new System.Windows.Forms.TextBox();
            this.textId = new System.Windows.Forms.TextBox();
            this.dtdate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.textSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.grpBook.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Library Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = "Book Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 30);
            this.label3.TabIndex = 2;
            this.label3.Text = "Author Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 344);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(162, 30);
            this.label4.TabIndex = 3;
            this.label4.Text = "Purchase Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 286);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 30);
            this.label5.TabIndex = 4;
            this.label5.Text = "Book Cost";
            // 
            // textLibary
            // 
            this.textLibary.Location = new System.Drawing.Point(217, 96);
            this.textLibary.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textLibary.Name = "textLibary";
            this.textLibary.Size = new System.Drawing.Size(250, 36);
            this.textLibary.TabIndex = 5;
            // 
            // textbookname
            // 
            this.textbookname.Location = new System.Drawing.Point(217, 158);
            this.textbookname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textbookname.Name = "textbookname";
            this.textbookname.Size = new System.Drawing.Size(250, 36);
            this.textbookname.TabIndex = 6;
            // 
            // textAuthour
            // 
            this.textAuthour.Location = new System.Drawing.Point(217, 224);
            this.textAuthour.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textAuthour.Name = "textAuthour";
            this.textAuthour.Size = new System.Drawing.Size(250, 36);
            this.textAuthour.TabIndex = 7;
            // 
            // textCost
            // 
            this.textCost.Location = new System.Drawing.Point(217, 286);
            this.textCost.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textCost.Name = "textCost";
            this.textCost.Size = new System.Drawing.Size(250, 36);
            this.textCost.TabIndex = 8;
            // 
            // textId
            // 
            this.textId.Location = new System.Drawing.Point(217, 36);
            this.textId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textId.Name = "textId";
            this.textId.Size = new System.Drawing.Size(250, 36);
            this.textId.TabIndex = 9;
            this.textId.Visible = false;
            // 
            // dtdate
            // 
            this.dtdate.Location = new System.Drawing.Point(217, 344);
            this.dtdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtdate.Name = "dtdate";
            this.dtdate.Size = new System.Drawing.Size(224, 36);
            this.dtdate.TabIndex = 10;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(26, 411);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(104, 48);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(27, 476);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(103, 42);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(27, 543);
            this.btndelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(103, 38);
            this.btndelete.TabIndex = 14;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(573, 234);
            this.dgvBooks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersWidth = 51;
            this.dgvBooks.RowTemplate.Height = 24;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(850, 550);
            this.dgvBooks.TabIndex = 15;
            this.dgvBooks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBooks_CellClick);
            // 
            // textSearch
            // 
            this.textSearch.Location = new System.Drawing.Point(52, 39);
            this.textSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textSearch.Name = "textSearch";
            this.textSearch.Size = new System.Drawing.Size(280, 32);
            this.textSearch.TabIndex = 16;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(353, 37);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(84, 33);
            this.btnSearch.TabIndex = 17;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(353, 78);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(84, 33);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(52, 88);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(84, 33);
            this.btnExcel.TabIndex = 19;
            this.btnExcel.Text = "Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(152, 88);
            this.btnDownload.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(84, 33);
            this.btnDownload.TabIndex = 20;
            this.btnDownload.Text = "Pdf";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Navy;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1423, 70);
            this.lblTitle.TabIndex = 21;
            this.lblTitle.Text = "LIBRARY MANAGEMENT SYSTEM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Navy;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1423, 70);
            this.panelHeader.TabIndex = 22;
            // 
            // grpBook
            // 
            this.grpBook.Controls.Add(this.label1);
            this.grpBook.Controls.Add(this.label2);
            this.grpBook.Controls.Add(this.label3);
            this.grpBook.Controls.Add(this.label5);
            this.grpBook.Controls.Add(this.label4);
            this.grpBook.Controls.Add(this.btnSave);
            this.grpBook.Controls.Add(this.btnUpdate);
            this.grpBook.Controls.Add(this.btndelete);
            this.grpBook.Controls.Add(this.dtdate);
            this.grpBook.Controls.Add(this.textId);
            this.grpBook.Controls.Add(this.textCost);
            this.grpBook.Controls.Add(this.textLibary);
            this.grpBook.Controls.Add(this.textAuthour);
            this.grpBook.Controls.Add(this.textbookname);
            this.grpBook.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.grpBook.Location = new System.Drawing.Point(52, 76);
            this.grpBook.Name = "grpBook";
            this.grpBook.Size = new System.Drawing.Size(500, 650);
            this.grpBook.TabIndex = 23;
            this.grpBook.TabStop = false;
            this.grpBook.Text = "Book Information";
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.textSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnClear);
            this.grpSearch.Controls.Add(this.btnDownload);
            this.grpSearch.Controls.Add(this.btnExcel);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSearch.Location = new System.Drawing.Point(593, 80);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(600, 128);
            this.grpSearch.TabIndex = 24;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search Books";
            this.grpSearch.Enter += new System.EventHandler(this.grpSearch_Enter);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1423, 766);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpBook);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.dgvBooks);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.grpBook.ResumeLayout(false);
            this.grpBook.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textLibary;
        private System.Windows.Forms.TextBox textbookname;
        private System.Windows.Forms.TextBox textAuthour;
        private System.Windows.Forms.TextBox textCost;
        private System.Windows.Forms.TextBox textId;
        private System.Windows.Forms.DateTimePicker dtdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.TextBox textSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Label lblTitle;
        private Panel panelHeader;
        private GroupBox grpBook;
        private GroupBox grpSearch;
    }
}

