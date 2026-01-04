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
using HospitalAutomation.Services;

namespace HospitalAutomation
{
    public partial class YapayZekaForm : Form
    {
        private int _randevuId;
        private IAIService _aiService;
        public YapayZekaForm()
        {
            InitializeComponent();
            _aiService = new GeminiAIService();
        }

        private void YapayZekaForm_Load(object sender, EventArgs e)
        {
            HastaBilgileriniYukle();
        }
        

        public YapayZekaForm(int randevuId)
        {
            InitializeComponent();
            _randevuId = randevuId;
            _aiService = new GeminiAIService();
        }

        private void HastaBilgileriniYukle()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["HastaneDbConnection"]
                .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT
                h.Ad,
                h.Soyad,
                h.DogumTarihi,
                h.Cinsiyet
                FROM Randevular r
                INNER JOIN Hastalar h ON r.HastaId = h.HastaId
                WHERE r.RandevuId = @randevuId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@randevuId", _randevuId);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblHastaAdSoyad.Text =
                            dr["Ad"].ToString() + " " + dr["Soyad"].ToString();

                        lblHastaCinsiyet.Text =
                            dr["Cinsiyet"].ToString();

                        DateTime dogumTarihi =
                            Convert.ToDateTime(dr["DogumTarihi"]);

                        int yas =
                            DateTime.Now.Year - dogumTarihi.Year;

                        lblHastaYas.Text = yas.ToString();
                    }
                }
            }
        }

        private async void btnKlinikAnaliz_Click(object sender, EventArgs e)
        {
            btnKlinikAnaliz.Enabled = false;
            memoKlinikSonuc.Text = "🧠 Yapay zeka analiz yapıyor, lütfen bekleyin...";

            try
            {
                string prompt = $@"
                Bir doktor için geliştirilmiş klinik karar destek sistemisin.

                Aşağıda verilen hasta tahlil sonuçlarına göre
                GENEL ve KISA bir klinik değerlendirme yap.

                Kurallar:
                - Tanı koyma
                - Kesin yargı belirtme
                - En fazla 4-5 madde yaz
                - Tıbbi ama sade bir dil kullan
                - Sadece olası risklerden bahset
                

                Tahlil Sonuçları:
                - Glukoz: {txtGlukoz.Text}
                - Tansiyon: {txtTansiyon.Text}
                - BMI: {txtBMI.Text}
                - Kolesterol: {txtKolesterol.Text}
                - Sigara kullanımı: {(chkSigara.Checked ? "Evet" : "Hayır")}

                Cevap Formatı:
                - Genel durum:
                - Olası riskler:
                - Kısa öneri:

                Sonuna mutlaka şunu ekle:
                'Bu sonuçlar kesin tanı değildir, klinik karar destek amaçlıdır.'
                ";

                string sonuc = await _aiService.AnalyzeAsync(prompt);
                sonuc = sonuc
                .Replace("Genel durum:", "\nGenel durum:")
                .Replace("Olası riskler:", "\nOlası riskler:")
                .Replace("Kısa öneri:", "\nKısa öneri:")
                .Replace("Bu sonuçlar", "\n\nBu sonuçlar");

                memoKlinikSonuc.Text = sonuc;
            }
            finally
            {
                btnKlinikAnaliz.Enabled = true;
            }
        }

        private async void btnAlerjiAnaliz_Click(object sender, EventArgs e)
        {
            btnAlerjiAnaliz.Enabled = false;
            memoAlerjiSonuc.Text = "🧪 Alerji risk analizi yapılıyor...";

            try
            {
                string prompt = AlerjiPromptOlustur();
                string sonuc = await _aiService.AnalyzeAsync(prompt);
               // memoAlerjiSonuc.Text = sonuc.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                sonuc = sonuc
                .Replace("Lateks alerjisi riski:", "\nLateks alerjisi riski:")
                .Replace("İlaç alerjisi riski:", "\nİlaç alerjisi riski:")
                .Replace("Gıda alerjisi riski:", "\nGıda alerjisi riski:")
                .Replace("Bu sonuçlar", "\n\nBu sonuçlar");

                memoAlerjiSonuc.Text = sonuc;
            }
            finally
            {
                btnAlerjiAnaliz.Enabled = true;
            }
        }
        private string AlerjiPromptOlustur()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Aşağıda hastaya ait alerji ile ilişkili klinik bilgiler verilmiştir:");

            if (chkAlerjiOykusu.Checked)
                sb.AppendLine("- Daha önce alerjik reaksiyon öyküsü mevcut.");

            if (chkAtopi.Checked)
                sb.AppendLine("- Astım, egzama veya alerjik rinit öyküsü mevcut.");

            if (chkAileAlerji.Checked)
                sb.AppendLine("- Ailede alerji öyküsü mevcut.");

            if (chkIlacYanEtki.Checked)
                sb.AppendLine("- Daha önce ilaç kullanımına bağlı yan etki gelişmiş.");

            if (chkSemptom.Checked)
                sb.AppendLine("- Sık hapşırma, kaşıntı veya döküntü şikayetleri mevcut.");

            if (chkSigara.Checked)
                sb.AppendLine("- Sigara kullanımı mevcut.");

            if (chkEozinofilYuksek.Checked)
                sb.AppendLine("- Eozinofil değeri yüksek.");

            if (chkIgEYuksek.Checked)
                sb.AppendLine("- IgE değeri yüksek.");

            sb.AppendLine();
            sb.AppendLine("Yukarıdaki bilgilere göre alerjik yatkınlık için SADECE risk seviyeleri belirt.");
            sb.AppendLine("Kurallar:");
            sb.AppendLine("- Tanı koyma");
            sb.AppendLine("- Kesin yargı kullanma");
            sb.AppendLine("- Açıklama yapma");
            sb.AppendLine("- Sadece risk düzeyi belirt: Düşük / Orta / Yüksek");
            sb.AppendLine();
            sb.AppendLine("Cevap Formatı:");
            sb.AppendLine("- Lateks alerjisi riski:");
            sb.AppendLine("- İlaç alerjisi riski:");
            sb.AppendLine("- Gıda alerjisi riski:");
            sb.AppendLine();
            sb.AppendLine("Her risk satırını YENİ BİR SATIRDA yaz.");
            sb.AppendLine("Satırları yan yana yazma.");
            sb.AppendLine();
            sb.AppendLine("Sonuna mutlaka şunu ekle:");
            sb.AppendLine("'Bu sonuçlar kesin tanı değildir, karar destek amaçlıdır.'");


            return sb.ToString();
        }

    }
}
