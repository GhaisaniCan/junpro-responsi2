namespace junpro_responsi2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNamaDev = new TextBox();
            cbNamaProyek = new ComboBox();
            cbStatusKontrak = new ComboBox();
            txtFiturSelesai = new TextBox();
            txtJumlahBug = new TextBox();
            label4 = new Label();
            label5 = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 76);
            label1.Name = "label1";
            label1.Size = new Size(114, 17);
            label1.TabIndex = 0;
            label1.Text = "Nama Developer: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 107);
            label2.Name = "label2";
            label2.Size = new Size(81, 17);
            label2.TabIndex = 1;
            label2.Text = "Pilih Proyek: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(64, 139);
            label3.Name = "label3";
            label3.Size = new Size(99, 17);
            label3.TabIndex = 2;
            label3.Text = "Status Kontrak: ";
            // 
            // txtNamaDev
            // 
            txtNamaDev.Location = new Point(200, 73);
            txtNamaDev.Name = "txtNamaDev";
            txtNamaDev.Size = new Size(296, 25);
            txtNamaDev.TabIndex = 3;
            txtNamaDev.TextChanged += txtNamaDev_TextChanged;
            // 
            // cbNamaProyek
            // 
            cbNamaProyek.FormattingEnabled = true;
            cbNamaProyek.Location = new Point(200, 104);
            cbNamaProyek.Name = "cbNamaProyek";
            cbNamaProyek.Size = new Size(296, 25);
            cbNamaProyek.TabIndex = 4;
            cbNamaProyek.SelectedIndexChanged += cbNamaProyek_SelectedIndexChanged;
            // 
            // cbStatusKontrak
            // 
            cbStatusKontrak.FormattingEnabled = true;
            cbStatusKontrak.Location = new Point(200, 139);
            cbStatusKontrak.Name = "cbStatusKontrak";
            cbStatusKontrak.Size = new Size(296, 25);
            cbStatusKontrak.TabIndex = 5;
            cbStatusKontrak.SelectedIndexChanged += cbStatusKontrak_SelectedIndexChanged;
            // 
            // txtFiturSelesai
            // 
            txtFiturSelesai.Location = new Point(200, 224);
            txtFiturSelesai.Name = "txtFiturSelesai";
            txtFiturSelesai.Size = new Size(296, 25);
            txtFiturSelesai.TabIndex = 6;
            // 
            // txtJumlahBug
            // 
            txtJumlahBug.Location = new Point(200, 255);
            txtJumlahBug.Name = "txtJumlahBug";
            txtJumlahBug.Size = new Size(296, 25);
            txtJumlahBug.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 227);
            label4.Name = "label4";
            label4.Size = new Size(84, 17);
            label4.TabIndex = 8;
            label4.Text = "Fitur Selesai: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(64, 258);
            label5.Name = "label5";
            label5.Size = new Size(77, 17);
            label5.TabIndex = 9;
            label5.Text = "Jumlah Bug:";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(67, 286);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(139, 23);
            btnInsert.TabIndex = 10;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(212, 286);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(139, 23);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(357, 286);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(139, 23);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(67, 341);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(429, 178);
            dgvData.TabIndex = 13;
            dgvData.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 585);
            Controls.Add(dgvData);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtJumlahBug);
            Controls.Add(txtFiturSelesai);
            Controls.Add(cbStatusKontrak);
            Controls.Add(cbNamaProyek);
            Controls.Add(txtNamaDev);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNamaDev;
        private ComboBox cbNamaProyek;
        private ComboBox cbStatusKontrak;
        private TextBox txtFiturSelesai;
        private TextBox txtJumlahBug;
        private Label label4;
        private Label label5;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvData;
    }
}
