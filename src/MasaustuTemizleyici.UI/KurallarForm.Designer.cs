namespace MasaustuTemizleyici.UI;

partial class KurallarForm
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
        lblAra = new Label();
        txtAra = new TextBox();
        chkPasifler = new CheckBox();
        dgvKurallar = new DataGridView();
        lblAd = new Label();
        txtAd = new TextBox();
        lblOncelik = new Label();
        numOncelik = new NumericUpDown();
        lblTur = new Label();
        cmbTur = new ComboBox();
        lblUzantilar = new Label();
        txtUzantilar = new TextBox();
        lblEsik = new Label();
        numEsik = new NumericUpDown();
        lblIslem = new Label();
        cmbIslem = new ComboBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        lblNot = new Label();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnDurum = new Button();
        colOncelik = new DataGridViewTextBoxColumn();
        colAd = new DataGridViewTextBoxColumn();
        colKosul = new DataGridViewTextBoxColumn();
        colHedef = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvKurallar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOncelik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numEsik).BeginInit();
        SuspendLayout();
        // 
        // lblAra
        // 
        lblAra.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAra.AutoSize = true;
        lblAra.Location = new Point(16, 20);
        lblAra.Name = "lblAra";
        lblAra.Text = "Ara:";
        // 
        // txtAra
        // 
        txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtAra.Location = new Point(52, 16);
        txtAra.Name = "txtAra";
        txtAra.Size = new Size(240, 23);
        txtAra.TabIndex = 0;
        txtAra.TextChanged += FiltreDegisti;
        // 
        // chkPasifler
        // 
        chkPasifler.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkPasifler.AutoSize = true;
        chkPasifler.Location = new Point(310, 18);
        chkPasifler.Name = "chkPasifler";
        chkPasifler.TabIndex = 1;
        chkPasifler.Text = "Pasifleri de göster";
        chkPasifler.CheckedChanged += FiltreDegisti;
        // 
        // dgvKurallar
        // 
        dgvKurallar.AllowUserToAddRows = false;
        dgvKurallar.AllowUserToDeleteRows = false;
        dgvKurallar.AllowUserToResizeRows = false;
        dgvKurallar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKurallar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKurallar.BackgroundColor = SystemColors.Window;
        dgvKurallar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKurallar.Location = new Point(16, 52);
        dgvKurallar.MultiSelect = false;
        dgvKurallar.Name = "dgvKurallar";
        dgvKurallar.ReadOnly = true;
        dgvKurallar.RowHeadersVisible = false;
        dgvKurallar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKurallar.Size = new Size(868, 356);
        dgvKurallar.TabIndex = 2;
        dgvKurallar.Columns.AddRange(new DataGridViewColumn[] { colOncelik, colAd, colKosul, colHedef, colDurum });
        dgvKurallar.SelectionChanged += dgvKurallar_SelectionChanged;
        // 
        // lblAd
        // 
        lblAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAd.AutoSize = true;
        lblAd.Location = new Point(16, 428);
        lblAd.Name = "lblAd";
        lblAd.Text = "Kural adı:";
        // 
        // txtAd
        // 
        txtAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtAd.Location = new Point(100, 424);
        txtAd.MaxLength = 100;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(300, 23);
        txtAd.TabIndex = 3;
        // 
        // lblOncelik
        // 
        lblOncelik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblOncelik.AutoSize = true;
        lblOncelik.Location = new Point(420, 428);
        lblOncelik.Name = "lblOncelik";
        lblOncelik.Text = "Öncelik:";
        // 
        // numOncelik
        // 
        numOncelik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        numOncelik.Location = new Point(510, 424);
        numOncelik.Maximum = new decimal(999);
        numOncelik.Minimum = new decimal(1);
        numOncelik.Name = "numOncelik";
        numOncelik.Size = new Size(90, 23);
        numOncelik.TabIndex = 4;
        numOncelik.Value = new decimal(1);
        // 
        // lblTur
        // 
        lblTur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTur.AutoSize = true;
        lblTur.Location = new Point(620, 428);
        lblTur.Name = "lblTur";
        lblTur.Text = "Tür:";
        // 
        // cmbTur
        // 
        cmbTur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Location = new Point(690, 424);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(194, 23);
        cmbTur.TabIndex = 5;
        cmbTur.SelectedIndexChanged += TurVeyaIslemDegisti;
        // 
        // lblUzantilar
        // 
        lblUzantilar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblUzantilar.AutoSize = true;
        lblUzantilar.Location = new Point(16, 466);
        lblUzantilar.Name = "lblUzantilar";
        lblUzantilar.Text = "Uzantılar:";
        // 
        // txtUzantilar
        // 
        txtUzantilar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtUzantilar.Location = new Point(100, 462);
        txtUzantilar.Name = "txtUzantilar";
        txtUzantilar.PlaceholderText = ".jpg, .png";
        txtUzantilar.Size = new Size(300, 23);
        txtUzantilar.TabIndex = 6;
        // 
        // lblEsik
        // 
        lblEsik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblEsik.AutoSize = true;
        lblEsik.Location = new Point(420, 466);
        lblEsik.Name = "lblEsik";
        lblEsik.Text = "En az (MB):";
        // 
        // numEsik
        // 
        numEsik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        numEsik.Location = new Point(510, 462);
        numEsik.Maximum = new decimal(1000000);
        numEsik.Name = "numEsik";
        numEsik.Size = new Size(90, 23);
        numEsik.TabIndex = 7;
        // 
        // lblIslem
        // 
        lblIslem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblIslem.AutoSize = true;
        lblIslem.Location = new Point(16, 504);
        lblIslem.Name = "lblIslem";
        lblIslem.Text = "İşlem:";
        // 
        // cmbIslem
        // 
        cmbIslem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbIslem.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIslem.Location = new Point(100, 500);
        cmbIslem.Name = "cmbIslem";
        cmbIslem.Size = new Size(180, 23);
        cmbIslem.TabIndex = 8;
        cmbIslem.SelectedIndexChanged += TurVeyaIslemDegisti;
        // 
        // lblKategori
        // 
        lblKategori.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblKategori.AutoSize = true;
        lblKategori.Location = new Point(420, 504);
        lblKategori.Name = "lblKategori";
        lblKategori.Text = "Kategori:";
        // 
        // cmbKategori
        // 
        cmbKategori.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategori.Location = new Point(510, 500);
        cmbKategori.Name = "cmbKategori";
        cmbKategori.Size = new Size(180, 23);
        cmbKategori.TabIndex = 9;
        // 
        // lblNot
        // 
        lblNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblNot.AutoSize = true;
        lblNot.Location = new Point(16, 552);
        lblNot.Name = "lblNot";
        lblNot.Text = "Öncelik numarası küçük olan kural önce denenir.";
        // 
        // btnEkle
        // 
        btnEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEkle.Location = new Point(544, 546);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(104, 32);
        btnEkle.TabIndex = 10;
        btnEkle.Text = "Yeni ekle";
        btnEkle.UseVisualStyleBackColor = true;
        btnEkle.Click += btnEkle_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGuncelle.Location = new Point(660, 546);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new Size(104, 32);
        btnGuncelle.TabIndex = 11;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.UseVisualStyleBackColor = true;
        btnGuncelle.Click += btnGuncelle_Click;
        // 
        // btnDurum
        // 
        btnDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDurum.Location = new Point(776, 546);
        btnDurum.Name = "btnDurum";
        btnDurum.Size = new Size(108, 32);
        btnDurum.TabIndex = 12;
        btnDurum.Text = "Pasife al";
        btnDurum.UseVisualStyleBackColor = true;
        btnDurum.Click += btnDurum_Click;
        // 
        // colOncelik
        // 
        colOncelik.FillWeight = 40F;
        colOncelik.HeaderText = "Öncelik";
        colOncelik.Name = "colOncelik";
        colOncelik.ReadOnly = true;
        // 
        // colAd
        // 
        colAd.FillWeight = 130F;
        colAd.HeaderText = "Kural";
        colAd.Name = "colAd";
        colAd.ReadOnly = true;
        // 
        // colKosul
        // 
        colKosul.FillWeight = 190F;
        colKosul.HeaderText = "Koşul";
        colKosul.Name = "colKosul";
        colKosul.ReadOnly = true;
        // 
        // colHedef
        // 
        colHedef.FillWeight = 70F;
        colHedef.HeaderText = "Hedef";
        colHedef.Name = "colHedef";
        colHedef.ReadOnly = true;
        // 
        // colDurum
        // 
        colDurum.FillWeight = 45F;
        colDurum.HeaderText = "Durum";
        colDurum.Name = "colDurum";
        colDurum.ReadOnly = true;
        // 
        // KurallarForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(lblAra);
        Controls.Add(txtAra);
        Controls.Add(chkPasifler);
        Controls.Add(dgvKurallar);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblOncelik);
        Controls.Add(numOncelik);
        Controls.Add(lblTur);
        Controls.Add(cmbTur);
        Controls.Add(lblUzantilar);
        Controls.Add(txtUzantilar);
        Controls.Add(lblEsik);
        Controls.Add(numEsik);
        Controls.Add(lblIslem);
        Controls.Add(cmbIslem);
        Controls.Add(lblKategori);
        Controls.Add(cmbKategori);
        Controls.Add(lblNot);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnDurum);
        MinimumSize = new Size(900, 600);
        Name = "KurallarForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Düzenleme kuralları";
        ((System.ComponentModel.ISupportInitialize)dgvKurallar).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOncelik).EndInit();
        ((System.ComponentModel.ISupportInitialize)numEsik).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblAra;
    private TextBox txtAra;
    private CheckBox chkPasifler;
    private DataGridView dgvKurallar;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblOncelik;
    private NumericUpDown numOncelik;
    private Label lblTur;
    private ComboBox cmbTur;
    private Label lblUzantilar;
    private TextBox txtUzantilar;
    private Label lblEsik;
    private NumericUpDown numEsik;
    private Label lblIslem;
    private ComboBox cmbIslem;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private Label lblNot;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnDurum;
    private DataGridViewTextBoxColumn colOncelik;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colKosul;
    private DataGridViewTextBoxColumn colHedef;
    private DataGridViewTextBoxColumn colDurum;
}
