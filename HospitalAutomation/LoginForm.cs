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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
            string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show(
                    "Kullanıcı adı ve şifre boş olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            /* string query = @"
             SELECT Rol
             FROM Kullanicilar
             WHERE KullaniciAdi = @kullaniciAdi
             AND Sifre = @sifre
             AND AktifMi = 1
             ";
             string connStr = ConfigurationManager
             .ConnectionStrings["HastaneDbConnection"]
             .ConnectionString;

             using (SqlConnection conn = new SqlConnection(connStr))
             {
                 using (SqlCommand cmd = new SqlCommand(query, conn))
                 {
                     cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                     cmd.Parameters.AddWithValue("@sifre", sifre);

                     conn.Open();

                     object result = cmd.ExecuteScalar();

                     if (result == null)
                     {
                         MessageBox.Show(
                             "Kullanıcı adı veya şifre hatalı.",
                             "Giriş Başarısız",
                             MessageBoxButtons.OK,
                             MessageBoxIcon.Error
                         );
                         return;
                     }

                     string rol = result.ToString();

                     MessageBox.Show(
                         $"Giriş başarılı 🎉\nRol: {rol}",
                         "Başarılı",
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information
                     );

                     this.Hide();

                     if (rol == "Admin")
                     {
                         AdminForm adminForm = new AdminForm();
                         adminForm.Show();
                     }
                     else if (rol == "Doktor")
                     {
                         DoktorForm doktorForm = new DoktorForm();
                         doktorForm.Show();
                     }
                     else if (rol == "Hasta")
                     {
                         HastaForm hastaForm = new HastaForm();
                         hastaForm.Show();
                     }
                     else
                     {
                         MessageBox.Show("Tanımsız rol!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                         this.Show();
                     }


                 }
             }
             */

            string query = @"
            SELECT KullaniciId, Rol
            FROM Kullanicilar
            WHERE KullaniciAdi = @kullaniciAdi
            AND Sifre = @sifre
            AND AktifMi = 1
            ";

            string connStr = ConfigurationManager
             .ConnectionStrings["HastaneDbConnection"]
             .ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show(
                                "Kullanıcı adı veya şifre hatalı.",
                                "Giriş Başarısız",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            return;
                        }

                        int kullaniciId = Convert.ToInt32(dr["KullaniciId"]);
                        string rol = dr["Rol"].ToString();

                        this.Hide();

                        if (rol == "Admin")
                        {
                            AdminForm adminForm = new AdminForm();
                            adminForm.FormClosed += (s, args) => this.Show();
                            adminForm.Show();
                        }
                        else if (rol == "Doktor")
                        {
                            DoktorForm doktorForm = new DoktorForm(kullaniciId);
                            doktorForm.FormClosed += (s, args) => this.Show();
                            doktorForm.Show();
                        }
                        else if (rol == "Hasta")
                        {
                            HastaForm hastaForm = new HastaForm(kullaniciId);
                            hastaForm.FormClosed += (s, args) => this.Show();
                            hastaForm.Show();
                        }

                    }
                }
            }


        }

        private void btnHastaKayit_Click(object sender, EventArgs e)
        {
            HastaKayitForm form = new HastaKayitForm();
            form.ShowDialog();
        }
        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

    }
}
