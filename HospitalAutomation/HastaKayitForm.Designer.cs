namespace HospitalAutomation
{
    partial class HastaKayitForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtHastaKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaSifre = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaAd = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaSoyad = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.btnHastaKayitOl = new DevExpress.XtraEditors.SimpleButton();
            this.radioCinsiyet = new DevExpress.XtraEditors.RadioGroup();
            this.txtHastaTCNo = new DevExpress.XtraEditors.TextEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.dateDogumTarihi = new DevExpress.XtraEditors.DateEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioCinsiyet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaTCNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDogumTarihi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDogumTarihi.Properties.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtHastaKullaniciAdi
            // 
            this.txtHastaKullaniciAdi.Location = new System.Drawing.Point(523, 110);
            this.txtHastaKullaniciAdi.Name = "txtHastaKullaniciAdi";
            this.txtHastaKullaniciAdi.Size = new System.Drawing.Size(176, 22);
            this.txtHastaKullaniciAdi.TabIndex = 0;
            // 
            // txtHastaSifre
            // 
            this.txtHastaSifre.Location = new System.Drawing.Point(523, 163);
            this.txtHastaSifre.Name = "txtHastaSifre";
            this.txtHastaSifre.Properties.PasswordChar = '*';
            this.txtHastaSifre.Size = new System.Drawing.Size(176, 22);
            this.txtHastaSifre.TabIndex = 1;
            // 
            // txtHastaAd
            // 
            this.txtHastaAd.Location = new System.Drawing.Point(523, 217);
            this.txtHastaAd.Name = "txtHastaAd";
            this.txtHastaAd.Size = new System.Drawing.Size(176, 22);
            this.txtHastaAd.TabIndex = 2;
            // 
            // txtHastaSoyad
            // 
            this.txtHastaSoyad.Location = new System.Drawing.Point(523, 280);
            this.txtHastaSoyad.Name = "txtHastaSoyad";
            this.txtHastaSoyad.Size = new System.Drawing.Size(176, 22);
            this.txtHastaSoyad.TabIndex = 3;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(395, 113);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(73, 16);
            this.labelControl1.TabIndex = 4;
            this.labelControl1.Text = "Kullanıcı Adı:";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(436, 166);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(32, 16);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "Şifre:";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(453, 223);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(20, 16);
            this.labelControl3.TabIndex = 6;
            this.labelControl3.Text = "Ad:";
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(428, 283);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(40, 16);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "Soyad:";
            // 
            // btnHastaKayitOl
            // 
            this.btnHastaKayitOl.Location = new System.Drawing.Point(651, 344);
            this.btnHastaKayitOl.Name = "btnHastaKayitOl";
            this.btnHastaKayitOl.Size = new System.Drawing.Size(94, 29);
            this.btnHastaKayitOl.TabIndex = 8;
            this.btnHastaKayitOl.Text = "Kayıt Ol";
            this.btnHastaKayitOl.Click += new System.EventHandler(this.btnHastaKayitOl_Click);
            // 
            // radioCinsiyet
            // 
            this.radioCinsiyet.Location = new System.Drawing.Point(395, 339);
            this.radioCinsiyet.Name = "radioCinsiyet";
            this.radioCinsiyet.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Erkek", "Erkek"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Kadın", "Kadın")});
            this.radioCinsiyet.Size = new System.Drawing.Size(145, 34);
            this.radioCinsiyet.TabIndex = 9;
            // 
            // txtHastaTCNo
            // 
            this.txtHastaTCNo.Location = new System.Drawing.Point(523, 61);
            this.txtHastaTCNo.Name = "txtHastaTCNo";
            this.txtHastaTCNo.Properties.MaxLength = 11;
            this.txtHastaTCNo.Size = new System.Drawing.Size(176, 22);
            this.txtHastaTCNo.TabIndex = 10;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(429, 67);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(39, 16);
            this.labelControl5.TabIndex = 11;
            this.labelControl5.Text = "TC no:";
            // 
            // labelControl6
            // 
            this.labelControl6.Location = new System.Drawing.Point(187, 67);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(82, 16);
            this.labelControl6.TabIndex = 12;
            this.labelControl6.Text = "Doğum Tarihi:";
            // 
            // dateDogumTarihi
            // 
            this.dateDogumTarihi.EditValue = null;
            this.dateDogumTarihi.Location = new System.Drawing.Point(187, 107);
            this.dateDogumTarihi.Name = "dateDogumTarihi";
            this.dateDogumTarihi.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.dateDogumTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateDogumTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateDogumTarihi.Size = new System.Drawing.Size(171, 22);
            this.dateDogumTarihi.TabIndex = 13;
            // 
            // HastaKayitForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dateDogumTarihi);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.txtHastaTCNo);
            this.Controls.Add(this.radioCinsiyet);
            this.Controls.Add(this.btnHastaKayitOl);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.txtHastaSoyad);
            this.Controls.Add(this.txtHastaAd);
            this.Controls.Add(this.txtHastaSifre);
            this.Controls.Add(this.txtHastaKullaniciAdi);
            this.Name = "HastaKayitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Kayıt";
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioCinsiyet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaTCNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDogumTarihi.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDogumTarihi.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtHastaKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtHastaSifre;
        private DevExpress.XtraEditors.TextEdit txtHastaAd;
        private DevExpress.XtraEditors.TextEdit txtHastaSoyad;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.SimpleButton btnHastaKayitOl;
        private DevExpress.XtraEditors.RadioGroup radioCinsiyet;
        private DevExpress.XtraEditors.TextEdit txtHastaTCNo;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.DateEdit dateDogumTarihi;
    }
}