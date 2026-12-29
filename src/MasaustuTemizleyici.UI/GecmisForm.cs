using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

public partial class GecmisForm : Form
{
    private static readonly TaramaDurumu[] Durumlar =
        [TaramaDurumu.Uygulandi, TaramaDurumu.KismenUygulandi, TaramaDurumu.GeriAlindi, TaramaDurumu.Onaylandi];

    private readonly GecmisServisi _gecmisServisi;
    private readonly DuzenlemeServisi _duzenlemeServisi;

    public GecmisForm(GecmisServisi gecmisServisi, DuzenlemeServisi duzenlemeServisi)
    {
        InitializeComponent();
        _gecmisServisi = gecmisServisi;
        _duzenlemeServisi = duzenlemeServisi;
        cmbDurum.Items.Add("Tümü");
        foreach (TaramaDurumu durum in Durumlar)
            cmbDurum.Items.Add(Adlar.Yaz(durum));
        cmbDurum.SelectedIndex = 0;
        FiltreyiTemizle();
    }

    private Tarama? Secili => dgvTaramalar.CurrentRow?.Tag as Tarama;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile(int? secilecekId = null) => Mesaj.Dene(this, () =>
    {
        var filtre = new GecmisFiltresi(
            dtpIlk.Checked ? dtpIlk.Value : null,
            dtpSon.Checked ? dtpSon.Value : null,
            cmbDurum.SelectedIndex > 0 ? Durumlar[cmbDurum.SelectedIndex - 1] : null,
            txtUzanti.Text);
        IReadOnlyList<Tarama> taramalar = _gecmisServisi.Listele(filtre);

        dgvTaramalar.Rows.Clear();
        foreach (Tarama tarama in taramalar)
        {
            int satir = dgvTaramalar.Rows.Add(tarama.Tarih.ToString("dd.MM.yyyy HH:mm"), tarama.KlasorYolu,
                tarama.Islemler.Count(i => i.Durum != IslemDurumu.Haric), Adlar.Yaz(tarama.Durum));
            dgvTaramalar.Rows[satir].Tag = tarama;
            if (tarama.Id == secilecekId)
                dgvTaramalar.CurrentCell = dgvTaramalar.Rows[satir].Cells[0];
        }
        lblSayi.Text = $"{taramalar.Count} kayıt bulundu.";
        AyrintiyiGoster();
    });

    private void AyrintiyiGoster()
    {
        dgvDosyalar.Rows.Clear();
        btnGeriAl.Enabled = Secili?.GeriAlinabilir ?? false;
        if (Secili is not Tarama tarama) return;

        foreach (DosyaIslemi islem in tarama.Islemler)
            dgvDosyalar.Rows.Add(islem.Dosya.Ad, BoyutBicimi.Yaz(islem.Dosya.BoyutBayt), islem.KuralAdi, islem.HedefYol,
                Adlar.Yaz(islem.Durum), islem.HataMesaji ?? "");
    }

    private void FiltreyiTemizle()
    {
        dtpIlk.Value = dtpSon.Value = DateTime.Today;
        dtpIlk.Checked = dtpSon.Checked = false;
        cmbDurum.SelectedIndex = 0;
        txtUzanti.Clear();
    }

    private void dgvTaramalar_SelectionChanged(object? sender, EventArgs e) => AyrintiyiGoster();

    private void btnFiltrele_Click(object? sender, EventArgs e) => Yenile();

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        FiltreyiTemizle();
        Yenile();
    }

    private void btnGeriAl_Click(object? sender, EventArgs e)
    {
        if (Secili is not Tarama tarama) return;
        int adet = tarama.Islemler.Count(i => i.Durum == IslemDurumu.Basarili);
        if (!Mesaj.Sor(this, $"{adet} dosya eski yerine taşınacak. Onaylıyor musunuz?"))
            return;

        Mesaj.Dene(this, () => _duzenlemeServisi.GeriAl(tarama));
        Yenile(tarama.Id);
    }
}
