namespace HospitalAutomation
{
    partial class HastaForm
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
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtCinsiyet = new DevExpress.XtraEditors.TextEdit();
            this.txtSoyad = new DevExpress.XtraEditors.TextEdit();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.dtDogumTarihi = new DevExpress.XtraEditors.DateEdit();
            this.txtTCNo = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.btnRandevuAl = new DevExpress.XtraEditors.SimpleButton();
            this.cmbSaat = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.dtRandevuTarihi = new DevExpress.XtraEditors.DateEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.lueDoktor = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.lueBrans = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.xtraTabPage3 = new DevExpress.XtraTab.XtraTabPage();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.btnRandevuIptal = new DevExpress.XtraEditors.SimpleButton();
            this.gridRandevular = new DevExpress.XtraGrid.GridControl();
            this.gvRandevular = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCinsiyet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDogumTarihi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDogumTarihi.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTCNo.Properties)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSaat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtRandevuTarihi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtRandevuTarihi.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueDoktor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueBrans.Properties)).BeginInit();
            this.xtraTabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRandevular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvRandevular)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Location = new System.Drawing.Point(14, 26);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(746, 391);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage3});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.labelControl4);
            this.xtraTabPage1.Controls.Add(this.txtCinsiyet);
            this.xtraTabPage1.Controls.Add(this.txtSoyad);
            this.xtraTabPage1.Controls.Add(this.txtAd);
            this.xtraTabPage1.Controls.Add(this.labelControl3);
            this.xtraTabPage1.Controls.Add(this.labelControl2);
            this.xtraTabPage1.Controls.Add(this.dtDogumTarihi);
            this.xtraTabPage1.Controls.Add(this.txtTCNo);
            this.xtraTabPage1.Controls.Add(this.labelControl1);
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(744, 361);
            this.xtraTabPage1.Text = "Bilgilerim";
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(172, 276);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(49, 16);
            this.labelControl4.TabIndex = 8;
            this.labelControl4.Text = "Cinsiyet:";
            // 
            // txtCinsiyet
            // 
            this.txtCinsiyet.Enabled = false;
            this.txtCinsiyet.Location = new System.Drawing.Point(256, 272);
            this.txtCinsiyet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCinsiyet.Name = "txtCinsiyet";
            this.txtCinsiyet.Properties.ReadOnly = true;
            this.txtCinsiyet.Size = new System.Drawing.Size(152, 22);
            this.txtCinsiyet.TabIndex = 7;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Enabled = false;
            this.txtSoyad.Location = new System.Drawing.Point(256, 166);
            this.txtSoyad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Properties.ReadOnly = true;
            this.txtSoyad.Size = new System.Drawing.Size(152, 22);
            this.txtSoyad.TabIndex = 6;
            // 
            // txtAd
            // 
            this.txtAd.Enabled = false;
            this.txtAd.Location = new System.Drawing.Point(256, 115);
            this.txtAd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.ReadOnly = true;
            this.txtAd.Size = new System.Drawing.Size(152, 22);
            this.txtAd.TabIndex = 5;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(184, 170);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(40, 16);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Soyad:";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(209, 119);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(20, 16);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Ad:";
            // 
            // dtDogumTarihi
            // 
            this.dtDogumTarihi.EditValue = null;
            this.dtDogumTarihi.Enabled = false;
            this.dtDogumTarihi.Location = new System.Drawing.Point(256, 218);
            this.dtDogumTarihi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtDogumTarihi.Name = "dtDogumTarihi";
            this.dtDogumTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtDogumTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtDogumTarihi.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Classic;
            this.dtDogumTarihi.Properties.NullValuePrompt = "Doğum Tarihi";
            this.dtDogumTarihi.Properties.ReadOnly = true;
            this.dtDogumTarihi.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.dtDogumTarihi.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.False;
            this.dtDogumTarihi.Size = new System.Drawing.Size(152, 22);
            this.dtDogumTarihi.TabIndex = 2;
            // 
            // txtTCNo
            // 
            this.txtTCNo.Enabled = false;
            this.txtTCNo.Location = new System.Drawing.Point(256, 59);
            this.txtTCNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTCNo.Name = "txtTCNo";
            this.txtTCNo.Properties.NullValuePrompt = "TC Kimlik No";
            this.txtTCNo.Properties.ReadOnly = true;
            this.txtTCNo.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.txtTCNo.Size = new System.Drawing.Size(152, 22);
            this.txtTCNo.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(138, 62);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(77, 16);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "TC Kimlik No:";
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.btnRandevuAl);
            this.xtraTabPage2.Controls.Add(this.cmbSaat);
            this.xtraTabPage2.Controls.Add(this.labelControl8);
            this.xtraTabPage2.Controls.Add(this.dtRandevuTarihi);
            this.xtraTabPage2.Controls.Add(this.labelControl7);
            this.xtraTabPage2.Controls.Add(this.lueDoktor);
            this.xtraTabPage2.Controls.Add(this.labelControl6);
            this.xtraTabPage2.Controls.Add(this.lueBrans);
            this.xtraTabPage2.Controls.Add(this.labelControl5);
            this.xtraTabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(947, 466);
            this.xtraTabPage2.Text = "Randevu Al";
            // 
            // btnRandevuAl
            // 
            this.btnRandevuAl.Location = new System.Drawing.Point(165, 255);
            this.btnRandevuAl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRandevuAl.Name = "btnRandevuAl";
            this.btnRandevuAl.Size = new System.Drawing.Size(194, 35);
            this.btnRandevuAl.TabIndex = 8;
            this.btnRandevuAl.Text = "Randevu Al";
            this.btnRandevuAl.Click += new System.EventHandler(this.btnRandevuAl_Click);
            // 
            // cmbSaat
            // 
            this.cmbSaat.Location = new System.Drawing.Point(229, 204);
            this.cmbSaat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSaat.Name = "cmbSaat";
            this.cmbSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSaat.Properties.Items.AddRange(new object[] {
            "09:00",
            "09:30",
            "10:00",
            "10:30",
            "11:00",
            "11:30",
            "13:00",
            "13:30",
            "14:00",
            "14:30",
            "15:00",
            "15:30",
            "16:00",
            "16:30"});
            this.cmbSaat.Properties.NullText = "Saat seçiniz";
            this.cmbSaat.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbSaat.Size = new System.Drawing.Size(150, 22);
            this.cmbSaat.TabIndex = 7;
            // 
            // labelControl8
            // 
            this.labelControl8.Location = new System.Drawing.Point(151, 208);
            this.labelControl8.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(31, 16);
            this.labelControl8.TabIndex = 6;
            this.labelControl8.Text = "Saat:";
            // 
            // dtRandevuTarihi
            // 
            this.dtRandevuTarihi.EditValue = null;
            this.dtRandevuTarihi.Location = new System.Drawing.Point(229, 162);
            this.dtRandevuTarihi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtRandevuTarihi.Name = "dtRandevuTarihi";
            this.dtRandevuTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtRandevuTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtRandevuTarihi.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Classic;
            this.dtRandevuTarihi.Properties.NullValuePrompt = "Tarih seçiniz";
            this.dtRandevuTarihi.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.dtRandevuTarihi.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.False;
            this.dtRandevuTarihi.Size = new System.Drawing.Size(150, 22);
            this.dtRandevuTarihi.TabIndex = 5;
            // 
            // labelControl7
            // 
            this.labelControl7.Location = new System.Drawing.Point(151, 154);
            this.labelControl7.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(35, 16);
            this.labelControl7.TabIndex = 4;
            this.labelControl7.Text = "Tarih:";
            // 
            // lueDoktor
            // 
            this.lueDoktor.Location = new System.Drawing.Point(229, 108);
            this.lueDoktor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lueDoktor.Name = "lueDoktor";
            this.lueDoktor.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueDoktor.Properties.NullText = "Doktor seçiniz";
            this.lueDoktor.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.lueDoktor.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lueDoktor.Size = new System.Drawing.Size(150, 22);
            this.lueDoktor.TabIndex = 3;
            // 
            // labelControl6
            // 
            this.labelControl6.Location = new System.Drawing.Point(145, 111);
            this.labelControl6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(42, 16);
            this.labelControl6.TabIndex = 2;
            this.labelControl6.Text = "Doktor:";
            // 
            // lueBrans
            // 
            this.lueBrans.Location = new System.Drawing.Point(229, 66);
            this.lueBrans.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lueBrans.Name = "lueBrans";
            this.lueBrans.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueBrans.Properties.NullText = "Branş seçiniz";
            this.lueBrans.Properties.ShowNullValuePrompt = DevExpress.XtraEditors.ShowNullValuePromptOptions.EmptyValue;
            this.lueBrans.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lueBrans.Size = new System.Drawing.Size(150, 22);
            this.lueBrans.TabIndex = 1;
            this.lueBrans.EditValueChanged += new System.EventHandler(this.lueBrans_EditValueChanged);
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(151, 70);
            this.labelControl5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(37, 16);
            this.labelControl5.TabIndex = 0;
            this.labelControl5.Text = "Branş:";
            // 
            // xtraTabPage3
            // 
            this.xtraTabPage3.Controls.Add(this.labelControl10);
            this.xtraTabPage3.Controls.Add(this.labelControl9);
            this.xtraTabPage3.Controls.Add(this.btnRandevuIptal);
            this.xtraTabPage3.Controls.Add(this.gridRandevular);
            this.xtraTabPage3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.xtraTabPage3.Name = "xtraTabPage3";
            this.xtraTabPage3.Size = new System.Drawing.Size(947, 466);
            this.xtraTabPage3.Text = "Randevularım";
            // 
            // labelControl10
            // 
            this.labelControl10.Location = new System.Drawing.Point(696, 196);
            this.labelControl10.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(155, 16);
            this.labelControl10.TabIndex = 3;
            this.labelControl10.Text = "randevunun satırını seçiniz.";
            // 
            // labelControl9
            // 
            this.labelControl9.Location = new System.Drawing.Point(712, 169);
            this.labelControl9.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(124, 16);
            this.labelControl9.TabIndex = 2;
            this.labelControl9.Text = "İptal etmek istediğiniz";
            // 
            // btnRandevuIptal
            // 
            this.btnRandevuIptal.Location = new System.Drawing.Point(696, 258);
            this.btnRandevuIptal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRandevuIptal.Name = "btnRandevuIptal";
            this.btnRandevuIptal.Size = new System.Drawing.Size(221, 38);
            this.btnRandevuIptal.TabIndex = 1;
            this.btnRandevuIptal.Text = "Randevuyu İptal Et";
            this.btnRandevuIptal.Click += new System.EventHandler(this.btnRandevuIptal_Click);
            // 
            // gridRandevular
            // 
            this.gridRandevular.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridRandevular.Location = new System.Drawing.Point(16, 29);
            this.gridRandevular.MainView = this.gvRandevular;
            this.gridRandevular.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridRandevular.Name = "gridRandevular";
            this.gridRandevular.Size = new System.Drawing.Size(651, 388);
            this.gridRandevular.TabIndex = 0;
            this.gridRandevular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvRandevular});
            // 
            // gvRandevular
            // 
            this.gvRandevular.DetailHeight = 437;
            this.gvRandevular.GridControl = this.gridRandevular;
            this.gvRandevular.Name = "gvRandevular";
            this.gvRandevular.OptionsBehavior.Editable = false;
            this.gvRandevular.OptionsEditForm.PopupEditFormWidth = 1000;
            this.gvRandevular.OptionsView.ShowGroupPanel = false;
            // 
            // HastaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 448);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "HastaForm";
            this.Text = "HastaForm";
            this.Load += new System.EventHandler(this.HastaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCinsiyet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDogumTarihi.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtDogumTarihi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTCNo.Properties)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            this.xtraTabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSaat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtRandevuTarihi.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtRandevuTarihi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueDoktor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueBrans.Properties)).EndInit();
            this.xtraTabPage3.ResumeLayout(false);
            this.xtraTabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRandevular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvRandevular)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraEditors.TextEdit txtTCNo;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.DateEdit dtDogumTarihi;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txtCinsiyet;
        private DevExpress.XtraEditors.LookUpEdit lueBrans;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LookUpEdit lueDoktor;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.DateEdit dtRandevuTarihi;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSaat;
        private DevExpress.XtraEditors.SimpleButton btnRandevuAl;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage3;
        private DevExpress.XtraGrid.GridControl gridRandevular;
        private DevExpress.XtraGrid.Views.Grid.GridView gvRandevular;
        private DevExpress.XtraEditors.SimpleButton btnRandevuIptal;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl labelControl10;
    }
}