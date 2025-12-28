using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace HospitalAutomation
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            KullanicilariYukle();
            BranslariYukle();
            BranslariDoktorComboYukle();
            DoktorlariYukle();

            cmbRol.EditValue = null;
        }

        private void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYeniKullaniciAdi.Text) ||
             string.IsNullOrWhiteSpace(txtYeniSifre.Text) ||
             cmbRol.EditValue == null)
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldurun.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string kullaniciAdi = txtYeniKullaniciAdi.Text.Trim();
            string sifre = txtYeniSifre.Text.Trim();
            string rol = cmbRol.EditValue.ToString();

            string connStr = ConfigurationManager
            .ConnectionStrings["HastaneDbConnection"]
            .ConnectionString;

            string kontrolQuery = @"
            SELECT COUNT(*) 
            FROM Kullanicilar 
            WHERE KullaniciAdi = @kullaniciAdi
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(kontrolQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);

                    conn.Open();

                    int kayitSayisi = (int)cmd.ExecuteScalar();

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu kullanıcı adı zaten mevcut.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                }
            }

            string insertQuery = @"
            INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, AktifMi)
            VALUES (@kullaniciAdi, @sifre, @rol, 1)
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);
                    cmd.Parameters.AddWithValue("@rol", rol);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(
            "Kullanıcı başarıyla eklendi 🎉",
            "Başarılı",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
            KullanicilariYukle();
            txtYeniKullaniciAdi.Text = "";
            txtYeniSifre.Text = "";
            cmbRol.EditValue = null;

        }
        private void KullanicilariYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT 
                KullaniciId,
                KullaniciAdi,
                Rol,
                AktifMi
                FROM Kullanicilar
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridKullanicilar.DataSource = dt;
            }
        }

        private void btnBransEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBransAdi.Text))
            {
                MessageBox.Show(
                    "Branş adı boş olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            string bransAdi = txtBransAdi.Text.Trim();

            string connStr = ConfigurationManager
            .ConnectionStrings["HastaneDbConnection"]
            .ConnectionString;

            string kontrolQuery = @"
            SELECT COUNT(*) 
            FROM Branslar
            WHERE BransAdi = @bransAdi
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(kontrolQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@bransAdi", bransAdi);

                    conn.Open();
                    int kayitSayisi = (int)cmd.ExecuteScalar();

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu branş zaten mevcut.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                }
            }

            string insertQuery = @"
            INSERT INTO Branslar (BransAdi)
            VALUES (@bransAdi)
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@bransAdi", bransAdi);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(
                "Branş başarıyla eklendi 🎉",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            txtBransAdi.Text = "";

            BranslariYukle();

        }

        private void BranslariYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT 
                BransId,
                BransAdi
                FROM Branslar
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridBranslar.DataSource = dt;
            }
        }

        private void BranslariDoktorComboYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT BransId, BransAdi FROM Branslar";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lueDoktorBrans.Properties.DataSource = dt;
                lueDoktorBrans.Properties.DisplayMember = "BransAdi";
                lueDoktorBrans.Properties.ValueMember = "BransId";
                lueDoktorBrans.EditValue = null;

            }
        }

        private void btnDoktorEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoktorKullaniciAdi.Text) ||
        string.IsNullOrWhiteSpace(txtDoktorSifre.Text) ||
        string.IsNullOrWhiteSpace(txtDoktorAd.Text) ||
        string.IsNullOrWhiteSpace(txtDoktorSoyad.Text) ||
        lueDoktorBrans.EditValue == null)
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldurun.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string kullaniciAdi = txtDoktorKullaniciAdi.Text.Trim();
            string sifre = txtDoktorSifre.Text.Trim();
            string ad = txtDoktorAd.Text.Trim();
            string soyad = txtDoktorSoyad.Text.Trim();
            int bransId = Convert.ToInt32(lueDoktorBrans.EditValue);

            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Kullanıcı adı var mı?
                    string kontrolQuery = @"
                    SELECT COUNT(*) 
                    FROM Kullanicilar 
                    WHERE KullaniciAdi = @kullaniciAdi";

                    using (SqlCommand cmd = new SqlCommand(kontrolQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);

                        int sayi = (int)cmd.ExecuteScalar();
                        if (sayi > 0)
                        {
                            MessageBox.Show(
                                "Bu kullanıcı adı zaten mevcut.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            tran.Rollback();
                            return;
                        }
                    }

                    // 2️⃣ Kullanicilar INSERT
                    string insertUserQuery = @"
                    INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, AktifMi)
                    VALUES (@kullaniciAdi, @sifre, 'Doktor', 1);
                    SELECT SCOPE_IDENTITY();";

                    int kullaniciId;

                    using (SqlCommand cmd = new SqlCommand(insertUserQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);

                        kullaniciId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3️⃣ Doktorlar INSERT
                    string insertDoctorQuery = @"
                    INSERT INTO Doktorlar (KullaniciId, BransId, Ad, Soyad)
                    VALUES (@kullaniciId, @bransId, @ad, @soyad)";

                    using (SqlCommand cmd = new SqlCommand(insertDoctorQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                        cmd.Parameters.AddWithValue("@bransId", bransId);
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);

                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    MessageBox.Show(
                        "Doktor başarıyla eklendi 🎉",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    DoktorlariYukle();
                    KullanicilariYukle();

                    // Temizle
                    txtDoktorKullaniciAdi.Text = "";
                    txtDoktorSifre.Text = "";
                    txtDoktorAd.Text = "";
                    txtDoktorSoyad.Text = "";
                    lueDoktorBrans.EditValue = null;

                }
                catch (Exception ex)
                {
                    tran.Rollback();

                    MessageBox.Show(
                        "Bir hata oluştu:\n" + ex.Message,
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void DoktorlariYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT
                d.DoktorId,
                k.KullaniciAdi,
                d.Ad AS DoktorAdi,
                d.Soyad AS DoktorSoyadi,
                b.BransAdi
                FROM Doktorlar d
                INNER JOIN Kullanicilar k ON d.KullaniciId = k.KullaniciId
                INNER JOIN Branslar b ON d.BransId = b.BransId
                ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridDoktorlar.DataSource = dt;
            }
        }

        private void gvKullanicilar_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            
                // Sadece AktifMi kolonu değiştiyse çalışsın
                if (e.Column.FieldName != "AktifMi")
                    return;

                int kullaniciId = Convert.ToInt32(
                    gvKullanicilar.GetRowCellValue(e.RowHandle, "KullaniciId")
                );

                bool aktifMi = Convert.ToBoolean(e.Value);

                string connStr = ConfigurationManager
                    .ConnectionStrings["HastaneDbConnection"]
                    .ConnectionString;

                string query = @"
                UPDATE Kullanicilar
                SET AktifMi = @aktifMi
                WHERE KullaniciId = @kullaniciId
                ";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aktifMi", aktifMi ? 1 : 0);
                        cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        
    }
}
