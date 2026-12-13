using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AVMYonetim
{
    public class DbHelper
    {
        // Kendi PostgreSQL veritabanı adını ve şifreni buradan ayarla
        private string baglanti = "Host=localhost;Port=5432;Database=AVM_DB;Username=postgres;Password=12345678;";

        public DataTable VeriGetir(string sorgu, params NpgsqlParameter[] parametreler)
        {
            DataTable tablo = new DataTable();
            try
            {
                using (var conn = new NpgsqlConnection(baglanti))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(sorgu, conn))
                    {
                        if (parametreler != null)
                            cmd.Parameters.AddRange(parametreler);

                        new NpgsqlDataAdapter(cmd).Fill(tablo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri okuma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return tablo;
        }

        public bool KomutCalistir(string sorgu, params NpgsqlParameter[] parametreler)
        {
            try
            {
                using (var conn = new NpgsqlConnection(baglanti))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(sorgu, conn))
                    {
                        if (parametreler != null)
                            cmd.Parameters.AddRange(parametreler);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (PostgresException ex)
            {
                MessageBox.Show("Veritabanı uyarısı: " + ex.MessageText, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}