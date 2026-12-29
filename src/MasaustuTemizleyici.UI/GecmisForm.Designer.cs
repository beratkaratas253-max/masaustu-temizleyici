namespace MasaustuTemizleyici.UI;

partial class GecmisForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblIlk = new Label();
        dtpIlk = new DateTimePicker();
        lblSon = new Label();
        dtpSon = new DateTimePicker();
        lblDurum = new Label();
        cmbDurum = new ComboBox();
        lblUzanti = new Label();
        txtUzanti = new TextBox();
        btnFiltrele = new Button();
        btnTemizle = new Button();
        dgvTaramalar = new DataGridView();
        lblDosyalar = new Label();
        dgvDosyalar = new DataGridView();
        lblSayi = new Label();
        btnGeriAl = new Button();
        colTarih = new DataGridViewTextBoxColumn();
        colKlasor = new DataGridViewTextBoxColumn();
        colAdet = new DataGridViewTextBoxColumn();
        colTaramaDurumu = new DataGridViewTextBoxColumn();
        colDosya = new DataGridViewTextBoxColumn();
        colBoyut = new DataGridViewTextBoxColumn();
        colKural = new DataGridViewTextBoxColumn();
        colHedef = new DataGridViewTextBoxColumn();
        colIslemDurumu = new DataGridViewTextBoxColumn();
        colNot = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvTaramalar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDosyalar).BeginInit();
        SuspendLayout();
        // 
        // lblIlk
        // 
        lblIlk.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblIlk.AutoSize = true;
        lblIlk.Location = new Point(16, 20);
        lblIlk.Name = "lblIlk";
        lblIlk.Text = "Başlangıç:";
        // 
        // dtpIlk
        // 
        dtpIlk.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpIlk.Format = DateTimePickerFormat.Short;
        dtpIlk.Location = new Point(86, 16);
        dtpIlk.Name = "dtpIlk";
        dtpIlk.ShowCheckBox = true;
        dtpIlk.Size = new Size(126, 23);
        dtpIlk.TabIndex = 0;
        // 
        // lblSon
        // 
        lblSon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSon.AutoSize = true;
        lblSon.Location = new Point(224, 20);
        lblSon.Name = "lblSon";
        lblSon.Text = "Bitiş:";
        // 
        // dtpSon
        // 
        dtpSon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpSon.Format = DateTimePickerFormat.Short;
        dtpSon.Location = new Point(266, 16);
        dtpSon.Name = "dtpSon";
        dtpSon.ShowCheckBox = true;
        dtpSon.Size = new Size(126, 23);
        dtpSon.TabIndex = 1;
        // 
        // lblDurum
        // 
        lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDurum.AutoSize = true;
        lblDurum.Location = new Point(404, 20);
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Durum:";
        // 
        // cmbDurum
        // 
        cmbDurum.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Location = new Point(454, 16);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(140, 23);
        cmbDurum.TabIndex = 2;
        // 
        // lblUzanti
        // 
        lblUzanti.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUzanti.AutoSize = true;
        lblUzanti.Location = new Point(606, 20);
        lblUzanti.Name = "lblUzanti";
        lblUzanti.Text = "Uzantı:";
        // 
        // txtUzanti
        // 
        txtUzanti.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtUzanti.Location = new Point(656, 16);
        txtUzanti.Name = "txtUzanti";
        txtUzanti.PlaceholderText = ".jpg";
        txtUzanti.Size = new Size(80, 23);
        txtUzanti.TabIndex = 3;
        // 
        // btnFiltrele
        // 
        btnFiltrele.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnFiltrele.Location = new Point(750, 12);
        btnFiltrele.Name = "btnFiltrele";
        btnFiltrele.Size = new Size(92, 30);
        btnFiltrele.TabIndex = 4;
        btnFiltrele.Text = "Filtrele";
        btnFiltrele.UseVisualStyleBackColor = true;
        btnFiltrele.Click += btnFiltrele_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnTemizle.Location = new Point(852, 12);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(92, 30);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        // 
        // dgvTaramalar
        // 
        dgvTaramalar.AllowUserToAddRows = false;
        dgvTaramalar.AllowUserToDeleteRows = false;
        dgvTaramalar.AllowUserToResizeRows = false;
        dgvTaramalar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvTaramalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTaramalar.BackgroundColor = SystemColors.Window;
        dgvTaramalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTaramalar.Location = new Point(16, 56);
        dgvTaramalar.MultiSelect = false;
        dgvTaramalar.Name = "dgvTaramalar";
        dgvTaramalar.ReadOnly = true;
        dgvTaramalar.RowHeadersVisible = false;
        dgvTaramalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTaramalar.Size = new Size(928, 220);
        dgvTaramalar.TabIndex = 6;
        dgvTaramalar.Columns.AddRange(new DataGridViewColumn[] { colTarih, colKlasor, colAdet, colTaramaDurumu });
        dgvTaramalar.SelectionChanged += dgvTaramalar_SelectionChanged;
        // 
        // lblDosyalar
        // 
        lblDosyalar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDosyalar.AutoSize = true;
        lblDosyalar.Location = new Point(16, 290);
        lblDosyalar.Name = "lblDosyalar";
        lblDosyalar.Text = "Seçilen işlemdeki dosyalar:";
        // 
        // dgvDosyalar
        // 
        dgvDosyalar.AllowUserToAddRows = false;
        dgvDosyalar.AllowUserToDeleteRows = false;
        dgvDosyalar.AllowUserToResizeRows = false;
        dgvDosyalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDosyalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDosyalar.BackgroundColor = SystemColors.Window;
        dgvDosyalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDosyalar.Location = new Point(16, 314);
        dgvDosyalar.MultiSelect = false;
        dgvDosyalar.Name = "dgvDosyalar";
        dgvDosyalar.ReadOnly = true;
        dgvDosyalar.RowHeadersVisible = false;
        dgvDosyalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDosyalar.Size = new Size(928, 236);
        dgvDosyalar.TabIndex = 7;
        dgvDosyalar.Columns.AddRange(new DataGridViewColumn[] { colDosya, colBoyut, colKural, colHedef, colIslemDurumu, colNot });
        // 
        // lblSayi
        // 
        lblSayi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSayi.AutoSize = true;
        lblSayi.Location = new Point(16, 576);
        lblSayi.Name = "lblSayi";
        lblSayi.Text = "";
        // 
        // btnGeriAl
        // 
        btnGeriAl.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGeriAl.Location = new Point(788, 568);
        btnGeriAl.Name = "btnGeriAl";
        btnGeriAl.Size = new Size(156, 32);
        btnGeriAl.TabIndex = 8;
        btnGeriAl.Text = "Seçileni geri al";
        btnGeriAl.UseVisualStyleBackColor = true;
        btnGeriAl.Click += btnGeriAl_Click;
        // 
        // colTarih
        // 
        colTarih.FillWeight = 70F;
        colTarih.HeaderText = "Tarih";
        colTarih.Name = "colTarih";
        colTarih.ReadOnly = true;
        // 
        // colKlasor
        // 
        colKlasor.FillWeight = 200F;
        colKlasor.HeaderText = "Klasör";
        colKlasor.Name = "colKlasor";
        colKlasor.ReadOnly = true;
        // 
        // colAdet
        // 
        colAdet.FillWeight = 55F;
        colAdet.HeaderText = "Dosya sayısı";
        colAdet.Name = "colAdet";
        colAdet.ReadOnly = true;
        // 
        // colTaramaDurumu
        // 
        colTaramaDurumu.FillWeight = 80F;
        colTaramaDurumu.HeaderText = "Durum";
        colTaramaDurumu.Name = "colTaramaDurumu";
        colTaramaDurumu.ReadOnly = true;
        // 
        // colDosya
        // 
        colDosya.FillWeight = 110F;
        colDosya.HeaderText = "Dosya";
        colDosya.Name = "colDosya";
        colDosya.ReadOnly = true;
        // 
        // colBoyut
        // 
        colBoyut.FillWeight = 50F;
        colBoyut.HeaderText = "Boyut";
        colBoyut.Name = "colBoyut";
        colBoyut.ReadOnly = true;
        // 
        // colKural
        // 
        colKural.FillWeight = 100F;
        colKural.HeaderText = "Kural";
        colKural.Name = "colKural";
        colKural.ReadOnly = true;
        // 
        // colHedef
        // 
        colHedef.FillWeight = 190F;
        colHedef.HeaderText = "Hedef";
        colHedef.Name = "colHedef";
        colHedef.ReadOnly = true;
        // 
        // colIslemDurumu
        // 
        colIslemDurumu.FillWeight = 90F;
        colIslemDurumu.HeaderText = "Durum";
        colIslemDurumu.Name = "colIslemDurumu";
        colIslemDurumu.ReadOnly = true;
        // 
        // colNot
        // 
        colNot.FillWeight = 110F;
        colNot.HeaderText = "Not";
        colNot.Name = "colNot";
        colNot.ReadOnly = true;
        // 
        // GecmisForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 620);
        Controls.Add(lblIlk);
        Controls.Add(dtpIlk);
        Controls.Add(lblSon);
        Controls.Add(dtpSon);
        Controls.Add(lblDurum);
        Controls.Add(cmbDurum);
        Controls.Add(lblUzanti);
        Controls.Add(txtUzanti);
        Controls.Add(btnFiltrele);
        Controls.Add(btnTemizle);
        Controls.Add(dgvTaramalar);
        Controls.Add(lblDosyalar);
        Controls.Add(dgvDosyalar);
        Controls.Add(lblSayi);
        Controls.Add(btnGeriAl);
        MinimumSize = new Size(960, 620);
        Name = "GecmisForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "İşlem geçmişi";
        ((System.ComponentModel.ISupportInitialize)dgvTaramalar).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDosyalar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblIlk;
    private DateTimePicker dtpIlk;
    private Label lblSon;
    private DateTimePicker dtpSon;
    private Label lblDurum;
    private ComboBox cmbDurum;
    private Label lblUzanti;
    private TextBox txtUzanti;
    private Button btnFiltrele;
    private Button btnTemizle;
    private DataGridView dgvTaramalar;
    private Label lblDosyalar;
    private DataGridView dgvDosyalar;
    private Label lblSayi;
    private Button btnGeriAl;
    private DataGridViewTextBoxColumn colTarih;
    private DataGridViewTextBoxColumn colKlasor;
    private DataGridViewTextBoxColumn colAdet;
    private DataGridViewTextBoxColumn colTaramaDurumu;
    private DataGridViewTextBoxColumn colDosya;
    private DataGridViewTextBoxColumn colBoyut;
    private DataGridViewTextBoxColumn colKural;
    private DataGridViewTextBoxColumn colHedef;
    private DataGridViewTextBoxColumn colIslemDurumu;
    private DataGridViewTextBoxColumn colNot;
}
