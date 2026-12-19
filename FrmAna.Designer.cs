namespace StajTakipUygulama
{
    partial class FrmAna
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
            tabAna = new TabControl();
            tabPage1 = new TabPage();
            dvgStajlar = new DataGridView();
            btnTamamla = new Button();
            btnReddet = new Button();
            btnOnayla = new Button();
            btnListele = new Button();
            cmbDurumFiltre = new ComboBox();
            tabPage2 = new TabPage();
            dvgGecmis = new DataGridView();
            lblSonuc = new Label();
            button1 = new Button();
            cmbDanisman = new ComboBox();
            cmbFirma = new ComboBox();
            cmbOgrenci = new ComboBox();
            tabPage3 = new TabPage();
            stsMesaj = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            dgvAktif = new DataGridView();
            dgvBolumRapor = new DataGridView();
            dgvLog = new DataGridView();
            tabAna.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgStajlar).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgGecmis).BeginInit();
            tabPage3.SuspendLayout();
            stsMesaj.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // tabAna
            // 
            tabAna.Controls.Add(tabPage1);
            tabAna.Controls.Add(tabPage2);
            tabAna.Controls.Add(tabPage3);
            tabAna.Dock = DockStyle.Fill;
            tabAna.Location = new Point(0, 0);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(794, 570);
            tabAna.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dvgStajlar);
            tabPage1.Controls.Add(btnTamamla);
            tabPage1.Controls.Add(btnReddet);
            tabPage1.Controls.Add(btnOnayla);
            tabPage1.Controls.Add(btnListele);
            tabPage1.Controls.Add(cmbDurumFiltre);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(786, 542);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Stajlar";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += this.tabPage1_Click;
            // 
            // dvgStajlar
            // 
            dvgStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgStajlar.Location = new Point(8, 249);
            dvgStajlar.Name = "dvgStajlar";
            dvgStajlar.Size = new Size(772, 272);
            dvgStajlar.TabIndex = 6;
            // 
            // btnTamamla
            // 
            btnTamamla.Location = new Point(480, 151);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(109, 63);
            btnTamamla.TabIndex = 5;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            // 
            // btnReddet
            // 
            btnReddet.Location = new Point(480, 34);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(109, 63);
            btnReddet.TabIndex = 4;
            btnReddet.Text = "Reddet";
            btnReddet.UseVisualStyleBackColor = true;
            // 
            // btnOnayla
            // 
            btnOnayla.Location = new Point(333, 151);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(109, 63);
            btnOnayla.TabIndex = 3;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(333, 34);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(109, 63);
            btnListele.TabIndex = 2;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.Location = new Point(142, 108);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(121, 23);
            cmbDurumFiltre.TabIndex = 1;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dtpBitis);
            tabPage2.Controls.Add(dtpBaslangic);
            tabPage2.Controls.Add(dvgGecmis);
            tabPage2.Controls.Add(lblSonuc);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(cmbDanisman);
            tabPage2.Controls.Add(cmbFirma);
            tabPage2.Controls.Add(cmbOgrenci);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(786, 542);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Yeni Başvuru";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dvgGecmis
            // 
            dvgGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgGecmis.Location = new Point(8, 237);
            dvgGecmis.Name = "dvgGecmis";
            dvgGecmis.Size = new Size(772, 284);
            dvgGecmis.TabIndex = 5;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(348, 187);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(40, 15);
            lblSonuc.TabIndex = 4;
            lblSonuc.Text = "Sonuç";
            // 
            // button1
            // 
            button1.Location = new Point(543, 66);
            button1.Name = "button1";
            button1.Size = new Size(75, 62);
            button1.TabIndex = 3;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // cmbDanisman
            // 
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.FormattingEnabled = true;
            cmbDanisman.Location = new Point(146, 124);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(121, 23);
            cmbDanisman.TabIndex = 2;
            // 
            // cmbFirma
            // 
            cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFirma.FormattingEnabled = true;
            cmbFirma.Location = new Point(146, 80);
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Size = new Size(121, 23);
            cmbFirma.TabIndex = 1;
            // 
            // cmbOgrenci
            // 
            cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOgrenci.FormattingEnabled = true;
            cmbOgrenci.Location = new Point(146, 40);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(121, 23);
            cmbOgrenci.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvLog);
            tabPage3.Controls.Add(dgvBolumRapor);
            tabPage3.Controls.Add(dgvAktif);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(786, 542);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Rapor ve Log";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // stsMesaj
            // 
            stsMesaj.Items.AddRange(new ToolStripItem[] { lblDurum });
            stsMesaj.Location = new Point(0, 548);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(794, 22);
            stsMesaj.TabIndex = 1;
            stsMesaj.Text = "statusStrip1";
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(118, 17);
            lblDurum.Text = "toolStripStatusLabel1";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(298, 64);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 23);
            dtpBaslangic.TabIndex = 6;
            // 
            // dtpBitis
            // 
            dtpBitis.Location = new Point(298, 105);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 23);
            dtpBitis.TabIndex = 7;
            // 
            // dgvAktif
            // 
            dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAktif.Location = new Point(3, 13);
            dgvAktif.Name = "dgvAktif";
            dgvAktif.Size = new Size(775, 164);
            dgvAktif.TabIndex = 0;
            // 
            // dgvBolumRapor
            // 
            dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBolumRapor.Location = new Point(3, 183);
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.Size = new Size(775, 164);
            dgvBolumRapor.TabIndex = 1;
            // 
            // dgvLog
            // 
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(3, 353);
            dgvLog.Name = "dgvLog";
            dgvLog.Size = new Size(775, 164);
            dgvLog.TabIndex = 2;
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(794, 570);
            Controls.Add(stsMesaj);
            Controls.Add(tabAna);
            Name = "FrmAna";
            Text = "Form1";
            Load += FrmAna_Load;
            tabAna.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgStajlar).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgGecmis).EndInit();
            tabPage3.ResumeLayout(false);
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabAna;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private DataGridView dvgStajlar;
        private Button btnTamamla;
        private Button btnReddet;
        private Button btnOnayla;
        private Button btnListele;
        private ComboBox cmbDurumFiltre;
        private DataGridView dvgGecmis;
        private Label lblSonuc;
        private Button button1;
        private ComboBox cmbDanisman;
        private ComboBox cmbFirma;
        private ComboBox cmbOgrenci;
        private StatusStrip stsMesaj;
        private ToolStripStatusLabel lblDurum;
        private DateTimePicker dtpBitis;
        private DateTimePicker dtpBaslangic;
        private DataGridView dgvAktif;
        private DataGridView dgvLog;
        private DataGridView dgvBolumRapor;
    }
}
