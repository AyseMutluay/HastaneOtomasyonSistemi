namespace HospitalAutomation
{
    partial class AdminForm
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
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage4 = new DevExpress.XtraTab.XtraTabPage();
            this.lueDoktorBrans = new DevExpress.XtraEditors.LookUpEdit();
            this.txtDoktorSifre = new DevExpress.XtraEditors.TextEdit();
            this.txtDoktorKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.gridDoktorlar = new DevExpress.XtraGrid.GridControl();
            this.gvDoktorlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnDoktorEkle = new DevExpress.XtraEditors.SimpleButton();
            this.txtDoktorSoyad = new DevExpress.XtraEditors.TextEdit();
            this.txtDoktorAd = new DevExpress.XtraEditors.TextEdit();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.gridKullanicilar = new DevExpress.XtraGrid.GridControl();
            this.gvKullanicilar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.btnKullaniciEkle = new DevExpress.XtraEditors.SimpleButton();
            this.cmbRol = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtYeniSifre = new DevExpress.XtraEditors.TextEdit();
            this.txtYeniKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.xtraTabPage3 = new DevExpress.XtraTab.XtraTabPage();
            this.btnBransEkle = new DevExpress.XtraEditors.SimpleButton();
            this.txtBransAdi = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.gridBranslar = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lueDoktorBrans.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDoktorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoktorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorAd.Properties)).BeginInit();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKullanicilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKullanicilar)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRol.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniKullaniciAdi.Properties)).BeginInit();
            this.xtraTabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBransAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBranslar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Location = new System.Drawing.Point(12, 24);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage4;
            this.xtraTabControl1.Size = new System.Drawing.Size(617, 368);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage3,
            this.xtraTabPage4});
            // 
            // xtraTabPage4
            // 
            this.xtraTabPage4.Controls.Add(this.lueDoktorBrans);
            this.xtraTabPage4.Controls.Add(this.txtDoktorSifre);
            this.xtraTabPage4.Controls.Add(this.txtDoktorKullaniciAdi);
            this.xtraTabPage4.Controls.Add(this.gridDoktorlar);
            this.xtraTabPage4.Controls.Add(this.btnDoktorEkle);
            this.xtraTabPage4.Controls.Add(this.txtDoktorSoyad);
            this.xtraTabPage4.Controls.Add(this.txtDoktorAd);
            this.xtraTabPage4.Name = "xtraTabPage4";
            this.xtraTabPage4.Size = new System.Drawing.Size(615, 338);
            this.xtraTabPage4.Text = "Doktorlar";
            // 
            // lueDoktorBrans
            // 
            this.lueDoktorBrans.Location = new System.Drawing.Point(333, 248);
            this.lueDoktorBrans.Name = "lueDoktorBrans";
            this.lueDoktorBrans.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueDoktorBrans.Properties.NullText = "Branş Seçiniz";
            this.lueDoktorBrans.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.lueDoktorBrans.Size = new System.Drawing.Size(125, 22);
            this.lueDoktorBrans.TabIndex = 8;
            // 
            // txtDoktorSifre
            // 
            this.txtDoktorSifre.Location = new System.Drawing.Point(163, 248);
            this.txtDoktorSifre.Name = "txtDoktorSifre";
            this.txtDoktorSifre.Properties.NullValuePrompt = "Şifre";
            this.txtDoktorSifre.Properties.PasswordChar = '*';
            this.txtDoktorSifre.Size = new System.Drawing.Size(125, 22);
            this.txtDoktorSifre.TabIndex = 7;
            // 
            // txtDoktorKullaniciAdi
            // 
            this.txtDoktorKullaniciAdi.Location = new System.Drawing.Point(18, 248);
            this.txtDoktorKullaniciAdi.Name = "txtDoktorKullaniciAdi";
            this.txtDoktorKullaniciAdi.Properties.NullValuePrompt = "Kullanıcı Adı";
            this.txtDoktorKullaniciAdi.Size = new System.Drawing.Size(125, 22);
            this.txtDoktorKullaniciAdi.TabIndex = 6;
            // 
            // gridDoktorlar
            // 
            this.gridDoktorlar.Location = new System.Drawing.Point(18, 15);
            this.gridDoktorlar.MainView = this.gvDoktorlar;
            this.gridDoktorlar.Name = "gridDoktorlar";
            this.gridDoktorlar.Size = new System.Drawing.Size(578, 218);
            this.gridDoktorlar.TabIndex = 5;
            this.gridDoktorlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDoktorlar});
            // 
            // gvDoktorlar
            // 
            this.gvDoktorlar.GridControl = this.gridDoktorlar;
            this.gvDoktorlar.Name = "gvDoktorlar";
            this.gvDoktorlar.OptionsBehavior.Editable = false;
            this.gvDoktorlar.OptionsView.ShowGroupPanel = false;
            // 
            // btnDoktorEkle
            // 
            this.btnDoktorEkle.Location = new System.Drawing.Point(333, 279);
            this.btnDoktorEkle.Name = "btnDoktorEkle";
            this.btnDoktorEkle.Size = new System.Drawing.Size(125, 26);
            this.btnDoktorEkle.TabIndex = 4;
            this.btnDoktorEkle.Text = "Doktor Ekle";
            this.btnDoktorEkle.Click += new System.EventHandler(this.btnDoktorEkle_Click);
            // 
            // txtDoktorSoyad
            // 
            this.txtDoktorSoyad.Location = new System.Drawing.Point(163, 283);
            this.txtDoktorSoyad.Name = "txtDoktorSoyad";
            this.txtDoktorSoyad.Properties.NullValuePrompt = "Doktor Soyadı";
            this.txtDoktorSoyad.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.txtDoktorSoyad.Size = new System.Drawing.Size(125, 22);
            this.txtDoktorSoyad.TabIndex = 1;
            // 
            // txtDoktorAd
            // 
            this.txtDoktorAd.Location = new System.Drawing.Point(18, 283);
            this.txtDoktorAd.Name = "txtDoktorAd";
            this.txtDoktorAd.Properties.NullValuePrompt = "Doktor Adı";
            this.txtDoktorAd.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.txtDoktorAd.Size = new System.Drawing.Size(125, 22);
            this.txtDoktorAd.TabIndex = 0;
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.gridKullanicilar);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(615, 338);
            this.xtraTabPage1.Text = "Kullanıcılar";
            // 
            // gridKullanicilar
            // 
            this.gridKullanicilar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridKullanicilar.Location = new System.Drawing.Point(0, 0);
            this.gridKullanicilar.MainView = this.gvKullanicilar;
            this.gridKullanicilar.Name = "gridKullanicilar";
            this.gridKullanicilar.Size = new System.Drawing.Size(615, 338);
            this.gridKullanicilar.TabIndex = 1;
            this.gridKullanicilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvKullanicilar});
            // 
            // gvKullanicilar
            // 
            this.gvKullanicilar.GridControl = this.gridKullanicilar;
            this.gvKullanicilar.Name = "gvKullanicilar";
            this.gvKullanicilar.OptionsView.ShowGroupPanel = false;
            this.gvKullanicilar.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gvKullanicilar_CellValueChanged);
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.btnKullaniciEkle);
            this.xtraTabPage2.Controls.Add(this.cmbRol);
            this.xtraTabPage2.Controls.Add(this.labelControl3);
            this.xtraTabPage2.Controls.Add(this.txtYeniSifre);
            this.xtraTabPage2.Controls.Add(this.txtYeniKullaniciAdi);
            this.xtraTabPage2.Controls.Add(this.labelControl2);
            this.xtraTabPage2.Controls.Add(this.labelControl1);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(615, 338);
            this.xtraTabPage2.Text = "Yeni Kullanıcı";
            // 
            // btnKullaniciEkle
            // 
            this.btnKullaniciEkle.Location = new System.Drawing.Point(132, 167);
            this.btnKullaniciEkle.Name = "btnKullaniciEkle";
            this.btnKullaniciEkle.Size = new System.Drawing.Size(107, 25);
            this.btnKullaniciEkle.TabIndex = 6;
            this.btnKullaniciEkle.Text = "Kullanıcı Ekle";
            this.btnKullaniciEkle.Click += new System.EventHandler(this.btnKullaniciEkle_Click);
            // 
            // cmbRol
            // 
            this.cmbRol.Location = new System.Drawing.Point(109, 108);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbRol.Properties.Items.AddRange(new object[] {
            "Admin",
            "Doktor",
            "Hasta"});
            this.cmbRol.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbRol.Size = new System.Drawing.Size(154, 22);
            this.cmbRol.TabIndex = 5;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(18, 99);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(23, 16);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Rol:";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(109, 60);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Properties.PasswordChar = '*';
            this.txtYeniSifre.Size = new System.Drawing.Size(154, 22);
            this.txtYeniSifre.TabIndex = 3;
            // 
            // txtYeniKullaniciAdi
            // 
            this.txtYeniKullaniciAdi.Location = new System.Drawing.Point(109, 23);
            this.txtYeniKullaniciAdi.Name = "txtYeniKullaniciAdi";
            this.txtYeniKullaniciAdi.Size = new System.Drawing.Size(154, 22);
            this.txtYeniKullaniciAdi.TabIndex = 2;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(16, 63);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(32, 16);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Şifre:";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(16, 26);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(73, 16);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Kullanıcı Adı:";
            // 
            // xtraTabPage3
            // 
            this.xtraTabPage3.Controls.Add(this.btnBransEkle);
            this.xtraTabPage3.Controls.Add(this.txtBransAdi);
            this.xtraTabPage3.Controls.Add(this.labelControl4);
            this.xtraTabPage3.Controls.Add(this.gridBranslar);
            this.xtraTabPage3.Name = "xtraTabPage3";
            this.xtraTabPage3.Size = new System.Drawing.Size(615, 338);
            this.xtraTabPage3.Text = "Branşlar";
            // 
            // btnBransEkle
            // 
            this.btnBransEkle.Location = new System.Drawing.Point(390, 174);
            this.btnBransEkle.Name = "btnBransEkle";
            this.btnBransEkle.Size = new System.Drawing.Size(155, 24);
            this.btnBransEkle.TabIndex = 3;
            this.btnBransEkle.Text = "Branş Ekle";
            this.btnBransEkle.Click += new System.EventHandler(this.btnBransEkle_Click);
            // 
            // txtBransAdi
            // 
            this.txtBransAdi.Location = new System.Drawing.Point(453, 133);
            this.txtBransAdi.Name = "txtBransAdi";
            this.txtBransAdi.Properties.NullValuePrompt = "Branş adı giriniz";
            this.txtBransAdi.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.txtBransAdi.Size = new System.Drawing.Size(137, 22);
            this.txtBransAdi.TabIndex = 2;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(365, 136);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(59, 16);
            this.labelControl4.TabIndex = 1;
            this.labelControl4.Text = "Branş Adı:";
            // 
            // gridBranslar
            // 
            this.gridBranslar.Location = new System.Drawing.Point(13, 14);
            this.gridBranslar.MainView = this.gridView1;
            this.gridBranslar.Name = "gridBranslar";
            this.gridBranslar.Size = new System.Drawing.Size(310, 311);
            this.gridBranslar.TabIndex = 0;
            this.gridBranslar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridBranslar;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 432);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lueDoktorBrans.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDoktorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoktorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDoktorAd.Properties)).EndInit();
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridKullanicilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKullanicilar)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            this.xtraTabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRol.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniKullaniciAdi.Properties)).EndInit();
            this.xtraTabPage3.ResumeLayout(false);
            this.xtraTabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBransAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBranslar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraGrid.GridControl gridKullanicilar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvKullanicilar;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtYeniSifre;
        private DevExpress.XtraEditors.TextEdit txtYeniKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.ComboBoxEdit cmbRol;
        private DevExpress.XtraEditors.SimpleButton btnKullaniciEkle;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage3;
        private DevExpress.XtraGrid.GridControl gridBranslar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.TextEdit txtBransAdi;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.SimpleButton btnBransEkle;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage4;
        private DevExpress.XtraEditors.TextEdit txtDoktorAd;
        private DevExpress.XtraEditors.TextEdit txtDoktorSoyad;
        private DevExpress.XtraEditors.SimpleButton btnDoktorEkle;
        private DevExpress.XtraGrid.GridControl gridDoktorlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDoktorlar;
        private DevExpress.XtraEditors.TextEdit txtDoktorSifre;
        private DevExpress.XtraEditors.TextEdit txtDoktorKullaniciAdi;
        private DevExpress.XtraEditors.LookUpEdit lueDoktorBrans;
    }
}