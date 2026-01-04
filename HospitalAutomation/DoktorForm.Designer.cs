namespace HospitalAutomation
{
    partial class DoktorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DoktorForm));
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.gridDoktorRandevular = new DevExpress.XtraGrid.GridControl();
            this.gvDoktorRandevular = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnTamamla = new DevExpress.XtraEditors.SimpleButton();
            this.btnOnayla = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnYapayZekayaDanis = new DevExpress.XtraEditors.SimpleButton();
            this.txtHastaTC = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaCinsiyet = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.txtHastaDogum = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaAd = new DevExpress.XtraEditors.TextEdit();
            this.txtHastaSoyad = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.pictureEdit1 = new DevExpress.XtraEditors.PictureEdit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDoktorRandevular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoktorRandevular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaTC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaCinsiyet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaDogum.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Appearance.BackColor = System.Drawing.Color.MidnightBlue;
            this.xtraTabControl1.Appearance.Options.UseBackColor = true;
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1389, 625);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Appearance.Header.BackColor = System.Drawing.Color.MidnightBlue;
            this.xtraTabPage1.Appearance.Header.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.xtraTabPage1.Appearance.Header.Options.UseBackColor = true;
            this.xtraTabPage1.Appearance.Header.Options.UseFont = true;
            this.xtraTabPage1.Controls.Add(this.gridDoktorRandevular);
            this.xtraTabPage1.Controls.Add(this.panelControl1);
            this.xtraTabPage1.Controls.Add(this.pictureBox1);
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1387, 595);
            this.xtraTabPage1.Text = "Randevularım";
            // 
            // gridDoktorRandevular
            // 
            this.gridDoktorRandevular.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.gridDoktorRandevular.Location = new System.Drawing.Point(407, 39);
            this.gridDoktorRandevular.MainView = this.gvDoktorRandevular;
            this.gridDoktorRandevular.Margin = new System.Windows.Forms.Padding(4);
            this.gridDoktorRandevular.Name = "gridDoktorRandevular";
            this.gridDoktorRandevular.Size = new System.Drawing.Size(944, 532);
            this.gridDoktorRandevular.TabIndex = 0;
            this.gridDoktorRandevular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDoktorRandevular});
            // 
            // gvDoktorRandevular
            // 
            this.gvDoktorRandevular.DetailHeight = 437;
            this.gvDoktorRandevular.GridControl = this.gridDoktorRandevular;
            this.gvDoktorRandevular.Name = "gvDoktorRandevular";
            this.gvDoktorRandevular.OptionsBehavior.Editable = false;
            this.gvDoktorRandevular.OptionsEditForm.PopupEditFormWidth = 1000;
            this.gvDoktorRandevular.OptionsView.ShowGroupPanel = false;
            this.gvDoktorRandevular.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvDoktorRandevular_FocusedRowChanged);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.btnTamamla);
            this.panelControl1.Controls.Add(this.btnOnayla);
            this.panelControl1.Controls.Add(this.btnIptal);
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(353, 595);
            this.panelControl1.TabIndex = 4;
            // 
            // btnTamamla
            // 
            this.btnTamamla.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTamamla.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnTamamla.Appearance.Options.UseFont = true;
            this.btnTamamla.Appearance.Options.UseForeColor = true;
            this.btnTamamla.Location = new System.Drawing.Point(41, 371);
            this.btnTamamla.Margin = new System.Windows.Forms.Padding(4);
            this.btnTamamla.Name = "btnTamamla";
            this.btnTamamla.Size = new System.Drawing.Size(256, 47);
            this.btnTamamla.TabIndex = 3;
            this.btnTamamla.Text = "Muayene Tamamlandı";
            this.btnTamamla.Click += new System.EventHandler(this.btnTamamla_Click);
            // 
            // btnOnayla
            // 
            this.btnOnayla.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOnayla.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnOnayla.Appearance.Options.UseFont = true;
            this.btnOnayla.Appearance.Options.UseForeColor = true;
            this.btnOnayla.Location = new System.Drawing.Point(41, 183);
            this.btnOnayla.Margin = new System.Windows.Forms.Padding(4);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(256, 47);
            this.btnOnayla.TabIndex = 1;
            this.btnOnayla.Text = "Randevuyu Onayla";
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIptal.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnIptal.Appearance.Options.UseFont = true;
            this.btnIptal.Appearance.Options.UseForeColor = true;
            this.btnIptal.Location = new System.Drawing.Point(41, 279);
            this.btnIptal.Margin = new System.Windows.Forms.Padding(4);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(256, 46);
            this.btnIptal.TabIndex = 2;
            this.btnIptal.Text = "Randevuyu İptal Et";
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(166)))), ((int)(((byte)(210)))));
            this.pictureBox1.Location = new System.Drawing.Point(350, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1059, 599);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Appearance.Header.BackColor = System.Drawing.Color.MidnightBlue;
            this.xtraTabPage2.Appearance.Header.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.xtraTabPage2.Appearance.Header.Options.UseBackColor = true;
            this.xtraTabPage2.Appearance.Header.Options.UseFont = true;
            this.xtraTabPage2.Controls.Add(this.panelControl2);
            this.xtraTabPage2.Controls.Add(this.pictureEdit1);
            this.xtraTabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1387, 595);
            this.xtraTabPage2.Text = "Hasta Bilgileri";
            // 
            // panelControl2
            // 
            this.panelControl2.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.panelControl2.Appearance.Options.UseBackColor = true;
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl2.Controls.Add(this.labelControl1);
            this.panelControl2.Controls.Add(this.btnYapayZekayaDanis);
            this.panelControl2.Controls.Add(this.txtHastaTC);
            this.panelControl2.Controls.Add(this.txtHastaCinsiyet);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Controls.Add(this.labelControl5);
            this.panelControl2.Controls.Add(this.txtHastaDogum);
            this.panelControl2.Controls.Add(this.txtHastaAd);
            this.panelControl2.Controls.Add(this.txtHastaSoyad);
            this.panelControl2.Controls.Add(this.labelControl4);
            this.panelControl2.Controls.Add(this.labelControl3);
            this.panelControl2.Location = new System.Drawing.Point(0, 0);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(388, 595);
            this.panelControl2.TabIndex = 12;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(77, 115);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(123, 20);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Hasta TC No:";
            // 
            // btnYapayZekayaDanis
            // 
            this.btnYapayZekayaDanis.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYapayZekayaDanis.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnYapayZekayaDanis.Appearance.Options.UseFont = true;
            this.btnYapayZekayaDanis.Appearance.Options.UseForeColor = true;
            this.btnYapayZekayaDanis.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnYapayZekayaDanis.ImageOptions.SvgImage")));
            this.btnYapayZekayaDanis.Location = new System.Drawing.Point(69, 426);
            this.btnYapayZekayaDanis.Margin = new System.Windows.Forms.Padding(4);
            this.btnYapayZekayaDanis.Name = "btnYapayZekayaDanis";
            this.btnYapayZekayaDanis.Size = new System.Drawing.Size(271, 66);
            this.btnYapayZekayaDanis.TabIndex = 10;
            this.btnYapayZekayaDanis.Text = "Yapay Zekaya Danış";
            this.btnYapayZekayaDanis.Click += new System.EventHandler(this.btnYapayZekayaDanis_Click);
            // 
            // txtHastaTC
            // 
            this.txtHastaTC.Location = new System.Drawing.Point(219, 116);
            this.txtHastaTC.Margin = new System.Windows.Forms.Padding(4);
            this.txtHastaTC.Name = "txtHastaTC";
            this.txtHastaTC.Properties.ReadOnly = true;
            this.txtHastaTC.Size = new System.Drawing.Size(145, 22);
            this.txtHastaTC.TabIndex = 5;
            // 
            // txtHastaCinsiyet
            // 
            this.txtHastaCinsiyet.Location = new System.Drawing.Point(219, 343);
            this.txtHastaCinsiyet.Margin = new System.Windows.Forms.Padding(4);
            this.txtHastaCinsiyet.Name = "txtHastaCinsiyet";
            this.txtHastaCinsiyet.Properties.ReadOnly = true;
            this.txtHastaCinsiyet.Size = new System.Drawing.Size(145, 22);
            this.txtHastaCinsiyet.TabIndex = 9;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelControl2.Appearance.Options.UseBackColor = true;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(102, 172);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(98, 20);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Hasta Adı:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelControl5.Appearance.Options.UseBackColor = true;
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Appearance.Options.UseForeColor = true;
            this.labelControl5.Location = new System.Drawing.Point(57, 346);
            this.labelControl5.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(143, 20);
            this.labelControl5.TabIndex = 4;
            this.labelControl5.Text = "Hasta Cinsiyet:";
            // 
            // txtHastaDogum
            // 
            this.txtHastaDogum.Location = new System.Drawing.Point(219, 287);
            this.txtHastaDogum.Margin = new System.Windows.Forms.Padding(4);
            this.txtHastaDogum.Name = "txtHastaDogum";
            this.txtHastaDogum.Properties.ReadOnly = true;
            this.txtHastaDogum.Size = new System.Drawing.Size(145, 22);
            this.txtHastaDogum.TabIndex = 8;
            // 
            // txtHastaAd
            // 
            this.txtHastaAd.Location = new System.Drawing.Point(219, 173);
            this.txtHastaAd.Margin = new System.Windows.Forms.Padding(4);
            this.txtHastaAd.Name = "txtHastaAd";
            this.txtHastaAd.Properties.ReadOnly = true;
            this.txtHastaAd.Size = new System.Drawing.Size(145, 22);
            this.txtHastaAd.TabIndex = 6;
            // 
            // txtHastaSoyad
            // 
            this.txtHastaSoyad.Location = new System.Drawing.Point(219, 229);
            this.txtHastaSoyad.Margin = new System.Windows.Forms.Padding(4);
            this.txtHastaSoyad.Name = "txtHastaSoyad";
            this.txtHastaSoyad.Properties.ReadOnly = true;
            this.txtHastaSoyad.Size = new System.Drawing.Size(145, 22);
            this.txtHastaSoyad.TabIndex = 7;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelControl4.Appearance.Options.UseBackColor = true;
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.Location = new System.Drawing.Point(4, 286);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(196, 20);
            this.labelControl4.TabIndex = 3;
            this.labelControl4.Text = "Hasta Doğum Tarihi:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(74)))), ((int)(((byte)(141)))));
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelControl3.Appearance.Options.UseBackColor = true;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(69, 228);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(131, 20);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Hasta Soyadı:";
            // 
            // pictureEdit1
            // 
            this.pictureEdit1.EditValue = ((object)(resources.GetObject("pictureEdit1.EditValue")));
            this.pictureEdit1.Location = new System.Drawing.Point(385, -11);
            this.pictureEdit1.Name = "pictureEdit1";
            this.pictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEdit1.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.pictureEdit1.Size = new System.Drawing.Size(1002, 607);
            this.pictureEdit1.TabIndex = 13;
            // 
            // DoktorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1389, 625);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "DoktorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DoktorForm";
            this.Load += new System.EventHandler(this.DoktorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDoktorRandevular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoktorRandevular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaTC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaCinsiyet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaDogum.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHastaSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraEditors.SimpleButton btnTamamla;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.SimpleButton btnOnayla;
        private DevExpress.XtraGrid.GridControl gridDoktorRandevular;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDoktorRandevular;
        private DevExpress.XtraEditors.TextEdit txtHastaAd;
        private DevExpress.XtraEditors.TextEdit txtHastaTC;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtHastaCinsiyet;
        private DevExpress.XtraEditors.TextEdit txtHastaDogum;
        private DevExpress.XtraEditors.TextEdit txtHastaSoyad;
        private DevExpress.XtraEditors.SimpleButton btnYapayZekayaDanis;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PictureEdit pictureEdit1;
    }
}