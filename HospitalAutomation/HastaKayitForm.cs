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
    public partial class HastaKayitForm : Form
    {
        public HastaKayitForm()
        {
            InitializeComponent();
        }

        private void btnHastaKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHastaKullaniciAdi.Text) ||
               string.IsNullOrWhiteSpace(txtHastaSifre.Text) ||
               string.IsNullOrWhiteSpace(txtHastaAd.Text) ||
               string.IsNullOrWhiteSpace(txtHastaSoyad.Text))
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldurun.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHastaTCNo.Text))
            {
                MessageBox.Show("TC Kimlik No boş olamaz.");
                return;
            }

            if (dateDogumTarihi.EditValue == null)
            {
                MessageBox.Show("Doğum tarihi seçilmelidir.");
                return;
            }

            if (radioCinsiyet.EditValue == null)
            {
                MessageBox.Show(
                    "Lütfen cinsiyet seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string tcNo = txtHastaTCNo.Text.Trim();
            DateTime dogumTarihi = Convert.ToDateTime(dateDogumTarihi.EditValue);

            string cinsiyet = radioCinsiyet.EditValue.ToString();
            string kullaniciAdi = txtHastaKullaniciAdi.Text.Trim();
            string sifre = txtHastaSifre.Text.Trim();
            string ad = txtHastaAd.Text.Trim();
            string soyad = txtHastaSoyad.Text.Trim();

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
                    VALUES (@kullaniciAdi, @sifre, 'Hasta', 1);
                    SELECT SCOPE_IDENTITY();";

                    int kullaniciId;

                    using (SqlCommand cmd = new SqlCommand(insertUserQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);

                        kullaniciId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3️⃣ Hastalar INSERT
                    string insertHastaQuery = @"
                    INSERT INTO Hastalar (KullaniciId, TCNo, Ad, Soyad, DogumTarihi, Cinsiyet)
                    VALUES (@kullaniciId, @tcNo, @ad, @soyad, @dogumTarihi, @cinsiyet)";

                    using (SqlCommand cmd = new SqlCommand(insertHastaQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);
                        cmd.Parameters.AddWithValue("@tcNo", tcNo);
                        cmd.Parameters.AddWithValue("@dogumTarihi", dogumTarihi);
                        cmd.Parameters.AddWithValue("@cinsiyet", cinsiyet);

                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    MessageBox.Show(
                        "Hasta kaydı başarıyla oluşturuldu 🎉",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Close();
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
    }
}
