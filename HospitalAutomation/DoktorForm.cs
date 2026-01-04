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
    public partial class DoktorForm : Form
    {
        private int _kullaniciId;
        private int _seciliRandevuId = -1;

        public DoktorForm(int kullaniciId)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
        }

        private void DoktorForm_Load(object sender, EventArgs e)
        {
            DoktorRandevulariniYukle();
        }

        private void DoktorRandevulariniYukle()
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
                h.Ad + ' ' + h.Soyad AS HastaAdi,
                r.Durum
                FROM Randevular r
                INNER JOIN Doktorlar d ON r.DoktorId = d.DoktorId
                INNER JOIN Hastalar h ON r.HastaId = h.HastaId
                WHERE d.KullaniciId = @kullaniciId
                ORDER BY r.RandevuTarihi, r.RandevuSaati";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kullaniciId", _kullaniciId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridDoktorRandevular.DataSource = dt;
            }
        }

        private void RandevuDurumGuncelle(string yeniDurum)
        {
            if (gvDoktorRandevular.FocusedRowHandle < 0)
            {
                MessageBox.Show(
                    "Lütfen bir randevu seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int randevuId = Convert.ToInt32(
                gvDoktorRandevular.GetRowCellValue(
                    gvDoktorRandevular.FocusedRowHandle,
                    "RandevuId"
                )
            );

            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            string query = @"
            UPDATE Randevular
            SET Durum = @durum
            WHERE RandevuId = @randevuId";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@durum", yeniDurum);
                    cmd.Parameters.AddWithValue("@randevuId", randevuId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            DoktorRandevulariniYukle();
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            RandevuDurumGuncelle("Onaylandı");
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            RandevuDurumGuncelle("İptal");
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            RandevuDurumGuncelle("Tamamlandı");
        }

        private void gvDoktorRandevular_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0)
                return;

            int randevuId = Convert.ToInt32(
                gvDoktorRandevular.GetRowCellValue(e.FocusedRowHandle, "RandevuId")
            );

            _seciliRandevuId = randevuId;

            HastaBilgileriniYukle(randevuId);
        }

        private void HastaBilgileriniYukle(int randevuId)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT
                h.TCNo,
                h.Ad,
                h.Soyad,
                h.DogumTarihi,
                h.Cinsiyet
                FROM Randevular r
                INNER JOIN Hastalar h ON r.HastaId = h.HastaId
                WHERE r.RandevuId = @randevuId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@randevuId", randevuId);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtHastaTC.Text = dr["TCNo"].ToString();
                        txtHastaAd.Text = dr["Ad"].ToString();
                        txtHastaSoyad.Text = dr["Soyad"].ToString();
                        txtHastaDogum.Text =
                            Convert.ToDateTime(dr["DogumTarihi"]).ToShortDateString();
                        txtHastaCinsiyet.Text = dr["Cinsiyet"].ToString();
                    }
                }
            }
        }

        private void btnYapayZekayaDanis_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuId <= 0)
            {
                MessageBox.Show("Lütfen önce bir randevu seçiniz.");
                return;
            }

            YapayZekaForm frm = new YapayZekaForm(_seciliRandevuId);
            frm.ShowDialog();
        }
    }
}
