using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StajTakipUygulama.Data
{
    public static class Db
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["StajTakipDB"]?.ConnectionString
            ?? throw new InvalidOperationException("App.config içinde 'StajTakipDB' bağlantı dizesi bulunamadı.");

        private static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        // --- SEKME 1: Stajlar ---

        public static DataTable StajListele(string? durum)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand("sp_StajListele", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (string.IsNullOrWhiteSpace(durum) || durum == "Tümü")
                cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20).Value = DBNull.Value;
            else
                cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20).Value = durum;

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static void StajDurumGuncelle(int stajId, string yeniDurum)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand("sp_StajDurumGuncelle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
            cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // --- SEKME 2: Yeni Başvuru ---

        public static DataTable OgrencileriGetir()
        {
            const string sql = @"
                SELECT OgrenciID,
                       OgrenciNo + ' - ' + Ad + ' ' + Soyad AS GorunenAd
                FROM Ogrenciler
                ORDER BY Ad, Soyad;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static DataTable AktifFirmalariGetir()
        {
            const string sql = @"
                SELECT FirmaID,
                       FirmaAdi + ' (' + Sehir + ') - Kalan: ' + CAST(Kontenjan AS NVARCHAR(10)) AS GorunenAd
                FROM Firmalar
                WHERE AktifMi = 1
                ORDER BY FirmaAdi;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static DataTable DanismanlariGetir()
        {
            const string sql = @"
                SELECT d.DanismanID,
                       d.Ad + ' ' + d.Soyad + ' (' + b.BolumAdi + ')' AS GorunenAd
                FROM Danismanlar d
                INNER JOIN Bolumler b ON d.BolumID = b.BolumID
                ORDER BY d.Ad, d.Soyad;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static int StajBasvurusuOlustur(
            int ogrenciId,
            int firmaId,
            int danismanId,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand("sp_StajBasvurusuOlustur", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
            cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
            cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
            cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangicTarihi.Date;
            cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitisTarihi.Date;

            var pYeniId = cmd.Parameters.Add("@YeniStajID", SqlDbType.Int);
            pYeniId.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();

            return pYeniId.Value != DBNull.Value ? Convert.ToInt32(pYeniId.Value) : 0;
        }

        public static DataTable OgrenciStajGecmisiGetir(int ogrenciId)
        {
            const string sql = @"
                SELECT StajID, FirmaAdi, BaslangicTarihi, BitisTarihi, Durum
                FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID)
                ORDER BY BaslangicTarihi DESC;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        // --- SEKME 3: Rapor ve Log ---

        public static DataTable AktifStajlarViewGetir()
        {
            const string sql = "SELECT * FROM vw_AktifStajlar ORDER BY BaslangicTarihi;";
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static DataTable BolumRaporuGetir()
        {
            // Sorgu 3.2
            const string sql = @"
                SELECT b.BolumAdi,
                       COUNT(s.StajID) AS ToplamStaj,
                       SUM(CASE WHEN s.Durum = N'Onaylandı' THEN 1 ELSE 0 END) AS OnayliStaj
                FROM Bolumler b
                LEFT JOIN Ogrenciler o ON b.BolumID = o.BolumID
                LEFT JOIN Stajlar s ON o.OgrenciID = s.OgrenciID
                GROUP BY b.BolumAdi
                ORDER BY b.BolumAdi;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }

        public static DataTable Son50LogGetir()
        {
            const string sql = @"
                SELECT TOP 50 LogID, StajID, EskiDurum, YeniDurum, DegisimZamani, Kullanici
                FROM StajLog
                ORDER BY LogID DESC;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            conn.Open();
            da.Fill(dt);
            return dt;
        }
    }
}