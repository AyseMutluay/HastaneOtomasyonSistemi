using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;


namespace HospitalAutomation
{
    public partial class HastaForm : Form
    {
        private int _kullaniciId;
        public HastaForm(int kullaniciId)
        {
            
            InitializeComponent();
            _kullaniciId = kullaniciId;
        }

        private void HastaForm_Load(object sender, EventArgs e)
        {
            HastaBilgileriniYukle();
            BranslariYukle();
            RandevularimiYukle();
        }

        private void HastaBilgileriniYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            string query = @"
            SELECT 
            h.TCNo,
            h.Ad,
            h.Soyad,
            h.Cinsiyet,
            h.DogumTarihi
            FROM Hastalar h
            WHERE h.KullaniciId = @kullaniciId
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@kullaniciId", _kullaniciId);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtTCNo.Text = dr["TCNo"].ToString();
                        txtAd.Text = dr["Ad"].ToString();
                        txtSoyad.Text = dr["Soyad"].ToString();
                        dtDogumTarihi.EditValue = dr["DogumTarihi"];

                        txtCinsiyet.EditValue = dr["Cinsiyet"].ToString();
                    }
                }
            }
        }

        private void BranslariYukle()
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

                lueBrans.Properties.DataSource = dt;
                lueBrans.Properties.DisplayMember = "BransAdi";
                lueBrans.Properties.ValueMember = "BransId";
                lueBrans.EditValue = null;
            }
        }

        private void lueBrans_EditValueChanged(object sender, EventArgs e)
        {
            if (lueBrans.EditValue == null)
                return;

            int bransId = Convert.ToInt32(lueBrans.EditValue);
            DoktorlariYukle(bransId);
        }

        private void DoktorlariYukle(int bransId)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT 
                d.DoktorId,
                d.Ad + ' ' + d.Soyad AS DoktorAdi
                FROM Doktorlar d
                WHERE d.BransId = @bransId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bransId", bransId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lueDoktor.Properties.DataSource = dt;
                lueDoktor.Properties.DisplayMember = "DoktorAdi";
                lueDoktor.Properties.ValueMember = "DoktorId";
                lueDoktor.EditValue = null;
            }
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            if (lueBrans.EditValue == null ||
            lueDoktor.EditValue == null ||
            dtRandevuTarihi.EditValue == null ||
            cmbSaat.EditValue == null)
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldurun.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DateTime randevuTarihi = Convert.ToDateTime(dtRandevuTarihi.EditValue);
            TimeSpan randevuSaati = TimeSpan.Parse(cmbSaat.EditValue.ToString());
            int doktorId = Convert.ToInt32(lueDoktor.EditValue);

            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1️⃣ Aynı doktor + tarih + saat var mı?
                string kontrolQuery = @"
                SELECT COUNT(*) 
                FROM Randevular
                WHERE DoktorId = @doktorId
                AND RandevuTarihi = @tarih
                AND RandevuSaati = @saat";

                using (SqlCommand cmd = new SqlCommand(kontrolQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@doktorId", doktorId);
                    cmd.Parameters.AddWithValue("@tarih", randevuTarihi.Date);
                    cmd.Parameters.AddWithValue("@saat", randevuSaati);

                    int sayi = (int)cmd.ExecuteScalar();
                    if (sayi > 0)
                    {
                        MessageBox.Show(
                            "Bu saat dolu, lütfen başka bir saat seçiniz.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                }

                // 2️⃣ Hastanın Id’sini bul
                int hastaId;

                string hastaQuery = @"
                SELECT HastaId
                FROM Hastalar
                WHERE KullaniciId = @kullaniciId";

                using (SqlCommand cmd = new SqlCommand(hastaQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciId", _kullaniciId);
                    hastaId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 3️⃣ Randevu INSERT
                string insertQuery = @"
                INSERT INTO Randevular 
                (HastaId, DoktorId, RandevuTarihi, RandevuSaati, Durum)
                VALUES
                (@hastaId, @doktorId, @tarih, @saat, 'Beklemede')";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@hastaId", hastaId);
                    cmd.Parameters.AddWithValue("@doktorId", doktorId);
                    cmd.Parameters.AddWithValue("@tarih", randevuTarihi.Date);
                    cmd.Parameters.AddWithValue("@saat", randevuSaati);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(
                "Randevu başarıyla alındı 🎉",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            RandevularimiYukle();
        }

        private void RandevularimiYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT
                r.RandevuId,
                r.RandevuTarihi,
                r.RandevuSaati,
                b.BransAdi,
                d.Ad + ' ' + d.Soyad AS DoktorAdi,
                r.Durum
                FROM Randevular r
                INNER JOIN Doktorlar d ON r.DoktorId = d.DoktorId
                INNER JOIN Branslar b ON d.BransId = b.BransId
                INNER JOIN Hastalar h ON r.HastaId = h.HastaId
                WHERE h.KullaniciId = @kullaniciId
                ORDER BY r.RandevuTarihi DESC, r.RandevuSaati DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kullaniciId", _kullaniciId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridRandevular.DataSource = dt;
            }
            gvRandevular.Columns["RandevuId"].Visible = false;
            
        }

        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
            if (gvRandevular.FocusedRowHandle < 0)
            {
                MessageBox.Show(
                    "Lütfen iptal etmek istediğiniz randevuyu seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string durum = gvRandevular.GetRowCellValue(
                gvRandevular.FocusedRowHandle,
                "Durum"
            ).ToString();

            if (durum == "İptal")
            {
                MessageBox.Show(
                    "Bu randevu zaten iptal edilmiş.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            int randevuId = Convert.ToInt32(
                gvRandevular.GetRowCellValue(
                    gvRandevular.FocusedRowHandle,
                    "RandevuId"
                )
            );

            DialogResult dr = MessageBox.Show(
                "Bu randevuyu iptal etmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dr != DialogResult.Yes)
                return;

            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            string query = @"
            UPDATE Randevular
            SET Durum = 'İptal'
            WHERE RandevuId = @randevuId";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@randevuId", randevuId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(
                "Randevu başarıyla iptal edildi.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Grid’i yenile
            RandevularimiYukle();
        }
    }
}
