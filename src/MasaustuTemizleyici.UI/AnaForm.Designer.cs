namespace MasaustuTemizleyici.UI;

partial class AnaForm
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
        menu = new MenuStrip();
        mnuKurallar = new ToolStripMenuItem();
        mnuKategoriler = new ToolStripMenuItem();
        mnuKarantina = new ToolStripMenuItem();
        mnuGecmis = new ToolStripMenuItem();
        lblKlasor = new Label();
        txtKlasor = new TextBox();
        btnSec = new Button();
        btnTara = new Button();
        dgvOnizleme = new DataGridView();
        colSec = new DataGridViewCheckBoxColumn();
        colDosya = new DataGridViewTextBoxColumn();
        colBoyut = new DataGridViewTextBoxColumn();
        colIslem = new DataGridViewTextBoxColumn();
        colHedef = new DataGridViewTextBoxColumn();
        colKural = new DataGridViewTextBoxColumn();
        lblOzet = new Label();
        btnGeriAl = new Button();
        btnVazgec = new Button();
        btnUygula = new Button();
        menu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOnizleme).BeginInit();
        SuspendLayout();
        // 
        // menu
        // 
        menu.Items.AddRange(new ToolStripItem[] { mnuKurallar, mnuKategoriler, mnuKarantina, mnuGecmis });
        menu.Location = new Point(0, 0);
        menu.Name = "menu";
        menu.Size = new Size(960, 24);
        // 
        // mnuKurallar
        // 
        mnuKurallar.Name = "mnuKurallar";
        mnuKurallar.Text = "&Kurallar";
        mnuKurallar.Click += mnuKurallar_Click;
        // 
        // mnuKategoriler
        // 
        mnuKategoriler.Name = "mnuKategoriler";
        mnuKategoriler.Text = "K&ategoriler";
        mnuKategoriler.Click += mnuKategoriler_Click;
        // 
        // mnuKarantina
        // 
        mnuKarantina.Name = "mnuKarantina";
        mnuKarantina.Text = "Ka&rantina";
        mnuKarantina.Click += mnuKarantina_Click;
        // 
        // mnuGecmis
        // 
        mnuGecmis.Name = "mnuGecmis";
        mnuGecmis.Text = "&Geçmiş";
        mnuGecmis.Click += mnuGecmis_Click;
        // 
        // lblKlasor
        // 
        lblKlasor.AutoSize = true;
        lblKlasor.Location = new Point(16, 51);
        lblKlasor.Name = "lblKlasor";
        lblKlasor.Text = "Klasör:";
        // 
        // txtKlasor
        // 
        txtKlasor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtKlasor.Location = new Point(72, 47);
        txtKlasor.Name = "txtKlasor";
        txtKlasor.Size = new Size(664, 23);
        txtKlasor.TabIndex = 0;
        // 
        // btnSec
        // 
        btnSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSec.Location = new Point(748, 44);
        btnSec.Name = "btnSec";
        btnSec.Size = new Size(92, 30);
        btnSec.TabIndex = 1;
        btnSec.Text = "Seç...";
        btnSec.UseVisualStyleBackColor = true;
        btnSec.Click += btnSec_Click;
        // 
        // btnTara
        // 
        btnTara.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTara.Location = new Point(852, 44);
        btnTara.Name = "btnTara";
        btnTara.Size = new Size(92, 30);
        btnTara.TabIndex = 2;
        btnTara.Text = "Tara";
        btnTara.UseVisualStyleBackColor = true;
        btnTara.Click += btnTara_Click;
        // 
        // dgvOnizleme
        // 
        dgvOnizleme.AllowUserToAddRows = false;
        dgvOnizleme.AllowUserToDeleteRows = false;
        dgvOnizleme.AllowUserToResizeRows = false;
        dgvOnizleme.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvOnizleme.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOnizleme.BackgroundColor = SystemColors.Window;
        dgvOnizleme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvOnizleme.Columns.AddRange(new DataGridViewColumn[] { colSec, colDosya, colBoyut, colIslem, colHedef, colKural });
        dgvOnizleme.Location = new Point(16, 88);
        dgvOnizleme.MultiSelect = false;
        dgvOnizleme.Name = "dgvOnizleme";
        dgvOnizleme.RowHeadersVisible = false;
        dgvOnizleme.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOnizleme.Size = new Size(928, 390);
        dgvOnizleme.TabIndex = 3;
        dgvOnizleme.CellValueChanged += dgvOnizleme_CellValueChanged;
        dgvOnizleme.CurrentCellDirtyStateChanged += dgvOnizleme_CurrentCellDirtyStateChanged;
        // 
        // colSec
        // 
        colSec.FillWeight = 30F;
        colSec.HeaderText = "Seç";
        colSec.Name = "colSec";
        // 
        // colDosya
        // 
        colDosya.FillWeight = 170F;
        colDosya.HeaderText = "Dosya";
        colDosya.Name = "colDosya";
        colDosya.ReadOnly = true;
        // 
        // colBoyut
        // 
        colBoyut.FillWeight = 60F;
        colBoyut.HeaderText = "Boyut";
        colBoyut.Name = "colBoyut";
        colBoyut.ReadOnly = true;
        // 
        // colIslem
        // 
        colIslem.FillWeight = 70F;
        colIslem.HeaderText = "İşlem";
        colIslem.Name = "colIslem";
        colIslem.ReadOnly = true;
        // 
        // colHedef
        // 
        colHedef.FillWeight = 90F;
        colHedef.HeaderText = "Hedef klasör";
        colHedef.Name = "colHedef";
        colHedef.ReadOnly = true;
        // 
        // colKural
        // 
        colKural.FillWeight = 120F;
        colKural.HeaderText = "Kural";
        colKural.Name = "colKural";
        colKural.ReadOnly = true;
        // 
        // lblOzet
        // 
        lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblOzet.Location = new Point(16, 492);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(552, 32);
        lblOzet.Text = "Bir klasör seçip Tara düğmesine basın.";
        lblOzet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnGeriAl
        // 
        btnGeriAl.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGeriAl.Enabled = false;
        btnGeriAl.Location = new Point(580, 492);
        btnGeriAl.Name = "btnGeriAl";
        btnGeriAl.Size = new Size(156, 32);
        btnGeriAl.TabIndex = 6;
        btnGeriAl.Text = "Son işlemi geri al";
        btnGeriAl.UseVisualStyleBackColor = true;
        btnGeriAl.Click += btnGeriAl_Click;
        // 
        // btnVazgec
        // 
        btnVazgec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnVazgec.Enabled = false;
        btnVazgec.Location = new Point(748, 492);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(92, 32);
        btnVazgec.TabIndex = 4;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.UseVisualStyleBackColor = true;
        btnVazgec.Click += btnVazgec_Click;
        // 
        // btnUygula
        // 
        btnUygula.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnUygula.Enabled = false;
        btnUygula.Location = new Point(852, 492);
        btnUygula.Name = "btnUygula";
        btnUygula.Size = new Size(92, 32);
        btnUygula.TabIndex = 5;
        btnUygula.Text = "Uygula";
        btnUygula.UseVisualStyleBackColor = true;
        btnUygula.Click += btnUygula_Click;
        // 
        // AnaForm
        // 
        AcceptButton = btnTara;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 540);
        Controls.Add(lblKlasor);
        Controls.Add(txtKlasor);
        Controls.Add(btnSec);
        Controls.Add(btnTara);
        Controls.Add(dgvOnizleme);
        Controls.Add(lblOzet);
        Controls.Add(btnGeriAl);
        Controls.Add(btnVazgec);
        Controls.Add(btnUygula);
        Controls.Add(menu);
        MainMenuStrip = menu;
        MinimumSize = new Size(760, 420);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Masaüstü Temizleyici";
        ((System.ComponentModel.ISupportInitialize)dgvOnizleme).EndInit();
        menu.ResumeLayout(false);
        menu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menu;
    private ToolStripMenuItem mnuKurallar;
    private ToolStripMenuItem mnuKategoriler;
    private ToolStripMenuItem mnuKarantina;
    private ToolStripMenuItem mnuGecmis;
    private Label lblKlasor;
    private TextBox txtKlasor;
    private Button btnSec;
    private Button btnTara;
    private DataGridView dgvOnizleme;
    private DataGridViewCheckBoxColumn colSec;
    private DataGridViewTextBoxColumn colDosya;
    private DataGridViewTextBoxColumn colBoyut;
    private DataGridViewTextBoxColumn colIslem;
    private DataGridViewTextBoxColumn colHedef;
    private DataGridViewTextBoxColumn colKural;
    private Label lblOzet;
    private Button btnGeriAl;
    private Button btnVazgec;
    private Button btnUygula;
}
