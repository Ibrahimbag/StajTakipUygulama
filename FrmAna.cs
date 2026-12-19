using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;

namespace StajTakipUygulama
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            GridAyarla(dgvStajlar);
            GridAyarla(dgvGecmis);
            GridAyarla(dgvAktif);
            GridAyarla(dgvBolumRapor);
            GridAyarla(dgvLog);

            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Items.Clear();
            cmbDurumFiltre.Items.AddRange(new object[]
            {
                "Tümü", "Baþvuruldu", "Onaylandý", "Reddedildi", "Tamamlandý"
            });
            cmbDurumFiltre.SelectedIndex = 0;

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(30);

            cmbOgrenci.SelectedIndexChanged += cmbOgrenci_SelectedIndexChanged;
            btnListele.Click += btnListele_Click;
            btnOnayla.Click += (s, ev) => DurumDegistir("Onaylandý");
            btnReddet.Click += (s, ev) => DurumDegistir("Reddedildi");
            btnTamamla.Click += (s, ev) => DurumDegistir("Tamamlandý");
            btnBasvuruYap.Click += btnBasvuruYap_Click;

            TumVerileriYukle();
        }

        private static void GridAyarla(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DurumYaz(string mesaj)
        {
            if (stsMesaj.Items.Count > 0)
                stsMesaj.Items[0].Text = mesaj;
        }

        private void HataGoster(Exception ex, string islem)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number >= 50000)
                {
                    MessageBox.Show(sqlEx.Message, "Ýþ Kuralý Uyarýsý",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DurumYaz($"{islem} baþarýsýz: {sqlEx.Message}");
                }
                else
                {
                    MessageBox.Show($"Beklenmeyen bir veritabaný hatasý oluþtu.\n(Kod: {sqlEx.Number}) {sqlEx.Message}",
                        "Veritabaný Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DurumYaz($"{islem} sýrasýnda veritabaný hatasý oluþtu (Kod: {sqlEx.Number}).");
                }
            }
            else
            {
                MessageBox.Show($"Beklenmeyen hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz($"{islem} sýrasýnda hata oluþtu.");
            }
        }

        private void TumVerileriYukle()
        {
            try
            {
                StajlariListele();
                BasvuruListeleriniYukle();
                RaporlariYukle();
                DurumYaz("Veriler yüklendi.");
            }
            catch (Exception ex)
            {
                HataGoster(ex, "Ýlk yükleme");
            }
        }

        private void StajlariListele()
        {
            string seciliDurum = cmbDurumFiltre.SelectedItem?.ToString() ?? "Tümü";
            dgvStajlar.DataSource = Db.StajListele(seciliDurum);
            DurumYaz($"Stajlar listelendi ({dgvStajlar.Rows.Count} kayýt).");
        }

        private void BasvuruListeleriniYukle()
        {
            object? seciliOgrenci = cmbOgrenci.SelectedValue;
            object? seciliDanisman = cmbDanisman.SelectedValue;

            cmbOgrenci.DisplayMember = "GorunenAd";
            cmbOgrenci.ValueMember = "OgrenciID";
            cmbOgrenci.DataSource = Db.OgrencileriGetir();

            cmbFirma.DisplayMember = "GorunenAd";
            cmbFirma.ValueMember = "FirmaID";
            cmbFirma.DataSource = Db.AktifFirmalariGetir();

            cmbDanisman.DisplayMember = "GorunenAd";
            cmbDanisman.ValueMember = "DanismanID";
            cmbDanisman.DataSource = Db.DanismanlariGetir();

            if (seciliOgrenci != null) cmbOgrenci.SelectedValue = seciliOgrenci;
            if (seciliDanisman != null) cmbDanisman.SelectedValue = seciliDanisman;

            OgrenciGecmisiniYukle();
        }

        private void OgrenciGecmisiniYukle()
        {
            if (cmbOgrenci.SelectedValue is int ogrenciId)
            {
                dgvGecmis.DataSource = Db.OgrenciStajGecmisiGetir(ogrenciId);
            }
        }

        private void RaporlariYukle()
        {
            dgvAktif.DataSource = Db.AktifStajlarViewGetir();
            dgvBolumRapor.DataSource = Db.BolumRaporuGetir();
            dgvLog.DataSource = Db.Son50LogGetir();
        }

        // --- Olay Yöneticileri ---

        private void btnListele_Click(object? sender, EventArgs e)
        {
            try
            {
                StajlariListele();
            }
            catch (Exception ex)
            {
                HataGoster(ex, "Listeleme");
            }
        }

        private void DurumDegistir(string yeniDurum)
        {
            if (dgvStajlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir staj kaydý seçiniz.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DurumYaz("Ýþlem iptal: Satýr seçilmedi.");
                return;
            }

            try
            {
                int stajId = Convert.ToInt32(dgvStajlar.SelectedRows[0].Cells["StajID"].Value);
                Db.StajDurumGuncelle(stajId, yeniDurum);

                MessageBox.Show($"Staj durumu '{yeniDurum}' olarak güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                StajlariListele();
                BasvuruListeleriniYukle(); // Kontenjan deðiþimini yeniler
                RaporlariYukle();
                DurumYaz($"StajID={stajId} durumu '{yeniDurum}' yapýldý.");
            }
            catch (Exception ex)
            {
                HataGoster(ex, "Durum güncelleme");
            }
        }

        private void cmbOgrenci_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                OgrenciGecmisiniYukle();
            }
            catch (Exception ex)
            {
                HataGoster(ex, "Öðrenci geçmiþi");
            }
        }

        private void btnBasvuruYap_Click(object? sender, EventArgs e)
        {
            if (cmbOgrenci.SelectedValue is not int ogrenciId ||
                cmbFirma.SelectedValue is not int firmaId ||
                cmbDanisman.SelectedValue is not int danismanId)
            {
                MessageBox.Show("Lütfen öðrenci, firma ve danýþman seçiniz.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int yeniStajId = Db.StajBasvurusuOlustur(
                    ogrenciId,
                    firmaId,
                    danismanId,
                    dtpBaslangic.Value,
                    dtpBitis.Value);

                lblSonuc.Text = $"Baþvuru oluþturuldu. Yeni Staj No: {yeniStajId}";
                MessageBox.Show($"Staj baþvurusu baþarýyla oluþturuldu. StajID: {yeniStajId}",
                    "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);

                BasvuruListeleriniYukle(); // Kalan kontenjan güncellenir
                StajlariListele();
                RaporlariYukle();
                DurumYaz($"Yeni baþvuru oluþturuldu (StajID: {yeniStajId}).");
            }
            catch (Exception ex)
            {
                HataGoster(ex, "Baþvuru oluþturma");
            }
        }
    }
}