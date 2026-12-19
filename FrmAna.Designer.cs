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
            dgvStajlar = new DataGridView();
            btnTamamla = new Button();
            btnReddet = new Button();
            btnOnayla = new Button();
            btnListele = new Button();
            cmbDurumFiltre = new ComboBox();
            tabPage2 = new TabPage();
            dtpBitis = new DateTimePicker();
            dtpBaslangic = new DateTimePicker();
            dgvGecmis = new DataGridView();
            lblSonuc = new Label();
            btnBasvuruYap = new Button();
            cmbDanisman = new ComboBox();
            cmbFirma = new ComboBox();
            cmbOgrenci = new ComboBox();
            tabPage3 = new TabPage();
            dgvLog = new DataGridView();
            dgvBolumRapor = new DataGridView();
            dgvAktif = new DataGridView();
            stsMesaj = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            tabAna.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            stsMesaj.SuspendLayout();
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
            tabPage1.Controls.Add(dgvStajlar);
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
            // 
            // dgvStajlar
            // 
            dgvStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStajlar.Location = new Point(8, 249);
            dgvStajlar.Name = "dgvStajlar";
            dgvStajlar.Size = new Size(772, 272);
            dgvStajlar.TabIndex = 6;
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
            tabPage2.Controls.Add(dgvGecmis);
            tabPage2.Controls.Add(lblSonuc);
            tabPage2.Controls.Add(btnBasvuruYap);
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
            // dtpBitis
            // 
            dtpBitis.Location = new Point(298, 105);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 23);
            dtpBitis.TabIndex = 7;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(298, 64);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 23);
            dtpBaslangic.TabIndex = 6;
            // 
            // dgvGecmis
            // 
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(8, 237);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.Size = new Size(772, 284);
            dgvGecmis.TabIndex = 5;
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
            // btnBasvuruYap
            // 
            btnBasvuruYap.Location = new Point(543, 66);
            btnBasvuruYap.Name = "btnBasvuruYap";
            btnBasvuruYap.Size = new Size(75, 62);
            btnBasvuruYap.TabIndex = 3;
            btnBasvuruYap.Text = "Başvuru yap";
            btnBasvuruYap.UseVisualStyleBackColor = true;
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
            // dgvLog
            // 
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(3, 353);
            dgvLog.Name = "dgvLog";
            dgvLog.Size = new Size(775, 164);
            dgvLog.TabIndex = 2;
            // 
            // dgvBolumRapor
            // 
            dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBolumRapor.Location = new Point(3, 183);
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.Size = new Size(775, 164);
            dgvBolumRapor.TabIndex = 1;
            // 
            // dgvAktif
            // 
            dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAktif.Location = new Point(3, 13);
            dgvAktif.Name = "dgvAktif";
            dgvAktif.Size = new Size(775, 164);
            dgvAktif.TabIndex = 0;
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
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabAna;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private DataGridView dgvStajlar;
        private Button btnTamamla;
        private Button btnReddet;
        private Button btnOnayla;
        private Button btnListele;
        private ComboBox cmbDurumFiltre;
        private DataGridView dgvGecmis;
        private Label lblSonuc;
        private Button btnBasvuruYap;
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
