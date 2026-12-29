namespace MasaustuTemizleyici.UI;

partial class KategorilerForm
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
        dgvKategoriler = new DataGridView();
        lblAd = new Label();
        txtAd = new TextBox();
        lblKlasorAdi = new Label();
        txtKlasorAdi = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnDurum = new Button();
        colAd = new DataGridViewTextBoxColumn();
        colKlasorAdi = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvKategoriler).BeginInit();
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
        // dgvKategoriler
        // 
        dgvKategoriler.AllowUserToAddRows = false;
        dgvKategoriler.AllowUserToDeleteRows = false;
        dgvKategoriler.AllowUserToResizeRows = false;
        dgvKategoriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKategoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKategoriler.BackgroundColor = SystemColors.Window;
        dgvKategoriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKategoriler.Location = new Point(16, 52);
        dgvKategoriler.MultiSelect = false;
        dgvKategoriler.Name = "dgvKategoriler";
        dgvKategoriler.ReadOnly = true;
        dgvKategoriler.RowHeadersVisible = false;
        dgvKategoriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKategoriler.Size = new Size(608, 290);
        dgvKategoriler.TabIndex = 2;
        dgvKategoriler.Columns.AddRange(new DataGridViewColumn[] { colAd, colKlasorAdi, colDurum });
        dgvKategoriler.SelectionChanged += dgvKategoriler_SelectionChanged;
        // 
        // lblAd
        // 
        lblAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAd.AutoSize = true;
        lblAd.Location = new Point(16, 362);
        lblAd.Name = "lblAd";
        lblAd.Text = "Kategori adı:";
        // 
        // txtAd
        // 
        txtAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtAd.Location = new Point(110, 358);
        txtAd.MaxLength = 100;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(200, 23);
        txtAd.TabIndex = 3;
        // 
        // lblKlasorAdi
        // 
        lblKlasorAdi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblKlasorAdi.AutoSize = true;
        lblKlasorAdi.Location = new Point(330, 362);
        lblKlasorAdi.Name = "lblKlasorAdi";
        lblKlasorAdi.Text = "Klasör adı:";
        // 
        // txtKlasorAdi
        // 
        txtKlasorAdi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtKlasorAdi.Location = new Point(410, 358);
        txtKlasorAdi.MaxLength = 100;
        txtKlasorAdi.Name = "txtKlasorAdi";
        txtKlasorAdi.Size = new Size(214, 23);
        txtKlasorAdi.TabIndex = 4;
        // 
        // btnEkle
        // 
        btnEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEkle.Location = new Point(284, 418);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(104, 32);
        btnEkle.TabIndex = 5;
        btnEkle.Text = "Yeni ekle";
        btnEkle.UseVisualStyleBackColor = true;
        btnEkle.Click += btnEkle_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGuncelle.Location = new Point(400, 418);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new Size(104, 32);
        btnGuncelle.TabIndex = 6;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.UseVisualStyleBackColor = true;
        btnGuncelle.Click += btnGuncelle_Click;
        // 
        // btnDurum
        // 
        btnDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDurum.Location = new Point(516, 418);
        btnDurum.Name = "btnDurum";
        btnDurum.Size = new Size(108, 32);
        btnDurum.TabIndex = 7;
        btnDurum.Text = "Pasife al";
        btnDurum.UseVisualStyleBackColor = true;
        btnDurum.Click += btnDurum_Click;
        // 
        // colAd
        // 
        colAd.FillWeight = 120F;
        colAd.HeaderText = "Kategori";
        colAd.Name = "colAd";
        colAd.ReadOnly = true;
        // 
        // colKlasorAdi
        // 
        colKlasorAdi.FillWeight = 120F;
        colKlasorAdi.HeaderText = "Klasör adı";
        colKlasorAdi.Name = "colKlasorAdi";
        colKlasorAdi.ReadOnly = true;
        // 
        // colDurum
        // 
        colDurum.FillWeight = 50F;
        colDurum.HeaderText = "Durum";
        colDurum.Name = "colDurum";
        colDurum.ReadOnly = true;
        // 
        // KategorilerForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 470);
        Controls.Add(lblAra);
        Controls.Add(txtAra);
        Controls.Add(chkPasifler);
        Controls.Add(dgvKategoriler);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblKlasorAdi);
        Controls.Add(txtKlasorAdi);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnDurum);
        MinimumSize = new Size(640, 470);
        Name = "KategorilerForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kategoriler";
        ((System.ComponentModel.ISupportInitialize)dgvKategoriler).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblAra;
    private TextBox txtAra;
    private CheckBox chkPasifler;
    private DataGridView dgvKategoriler;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblKlasorAdi;
    private TextBox txtKlasorAdi;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnDurum;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colKlasorAdi;
    private DataGridViewTextBoxColumn colDurum;
}
