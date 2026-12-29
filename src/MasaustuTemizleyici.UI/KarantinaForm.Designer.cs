namespace MasaustuTemizleyici.UI;

partial class KarantinaForm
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
        lblAciklama = new Label();
        dgvKarantina = new DataGridView();
        lblOzet = new Label();
        btnTumunuSec = new Button();
        btnGonder = new Button();
        colSec = new DataGridViewCheckBoxColumn();
        colDosya = new DataGridViewTextBoxColumn();
        colBoyut = new DataGridViewTextBoxColumn();
        colKlasor = new DataGridViewTextBoxColumn();
        colKural = new DataGridViewTextBoxColumn();
        colTarih = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvKarantina).BeginInit();
        SuspendLayout();
        // 
        // lblAciklama
        // 
        lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAciklama.AutoSize = true;
        lblAciklama.Location = new Point(16, 16);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Text = "Buradaki dosyalar düzenleme geri alınarak eski yerine dönebilir veya Geri Dönüşüm Kutusu'na gönderilebilir.";
        // 
        // dgvKarantina
        // 
        dgvKarantina.AllowUserToAddRows = false;
        dgvKarantina.AllowUserToDeleteRows = false;
        dgvKarantina.AllowUserToResizeRows = false;
        dgvKarantina.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKarantina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKarantina.BackgroundColor = SystemColors.Window;
        dgvKarantina.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKarantina.Location = new Point(16, 46);
        dgvKarantina.MultiSelect = false;
        dgvKarantina.Name = "dgvKarantina";
        dgvKarantina.RowHeadersVisible = false;
        dgvKarantina.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKarantina.Size = new Size(828, 364);
        dgvKarantina.TabIndex = 0;
        dgvKarantina.Columns.AddRange(new DataGridViewColumn[] { colSec, colDosya, colBoyut, colKlasor, colKural, colTarih });
        dgvKarantina.CellValueChanged += dgvKarantina_CellValueChanged;
        dgvKarantina.CurrentCellDirtyStateChanged += dgvKarantina_CurrentCellDirtyStateChanged;
        // 
        // lblOzet
        // 
        lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblOzet.Location = new Point(16, 428);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(420, 32);
        lblOzet.Text = "";
        lblOzet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnTumunuSec
        // 
        btnTumunuSec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnTumunuSec.Location = new Point(448, 428);
        btnTumunuSec.Name = "btnTumunuSec";
        btnTumunuSec.Size = new Size(116, 32);
        btnTumunuSec.TabIndex = 1;
        btnTumunuSec.Text = "Tümünü seç";
        btnTumunuSec.UseVisualStyleBackColor = true;
        btnTumunuSec.Click += btnTumunuSec_Click;
        // 
        // btnGonder
        // 
        btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGonder.Location = new Point(576, 428);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(268, 32);
        btnGonder.TabIndex = 2;
        btnGonder.Text = "Geri Dönüşüm Kutusu'na gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
        // 
        // colSec
        // 
        colSec.FillWeight = 30F;
        colSec.HeaderText = "Seç";
        colSec.Name = "colSec";
        // 
        // colDosya
        // 
        colDosya.FillWeight = 130F;
        colDosya.HeaderText = "Dosya";
        colDosya.Name = "colDosya";
        colDosya.ReadOnly = true;
        // 
        // colBoyut
        // 
        colBoyut.FillWeight = 55F;
        colBoyut.HeaderText = "Boyut";
        colBoyut.Name = "colBoyut";
        colBoyut.ReadOnly = true;
        // 
        // colKlasor
        // 
        colKlasor.FillWeight = 150F;
        colKlasor.HeaderText = "Geldiği klasör";
        colKlasor.Name = "colKlasor";
        colKlasor.ReadOnly = true;
        // 
        // colKural
        // 
        colKural.FillWeight = 120F;
        colKural.HeaderText = "Kural";
        colKural.Name = "colKural";
        colKural.ReadOnly = true;
        // 
        // colTarih
        // 
        colTarih.FillWeight = 85F;
        colTarih.HeaderText = "Tarih";
        colTarih.Name = "colTarih";
        colTarih.ReadOnly = true;
        // 
        // KarantinaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 480);
        Controls.Add(lblAciklama);
        Controls.Add(dgvKarantina);
        Controls.Add(lblOzet);
        Controls.Add(btnTumunuSec);
        Controls.Add(btnGonder);
        MinimumSize = new Size(860, 480);
        Name = "KarantinaForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Karantina";
        ((System.ComponentModel.ISupportInitialize)dgvKarantina).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblAciklama;
    private DataGridView dgvKarantina;
    private Label lblOzet;
    private Button btnTumunuSec;
    private Button btnGonder;
    private DataGridViewCheckBoxColumn colSec;
    private DataGridViewTextBoxColumn colDosya;
    private DataGridViewTextBoxColumn colBoyut;
    private DataGridViewTextBoxColumn colKlasor;
    private DataGridViewTextBoxColumn colKural;
    private DataGridViewTextBoxColumn colTarih;
}
