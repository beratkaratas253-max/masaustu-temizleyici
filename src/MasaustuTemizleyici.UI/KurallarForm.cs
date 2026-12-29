using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

public partial class KurallarForm : Form
{
    // Sıraları KuralTuru ve KuralIslemi değerleriyle aynıdır.
    private static readonly string[] TurAdlari = ["Uzantıya göre", "Boyuta göre", "Yaşa göre"];
    private static readonly string[] IslemAdlari = ["Taşı", "Karantinaya al"];

    private readonly KuralServisi _kuralServisi;
    private readonly KategoriServisi _kategoriServisi;

    public KurallarForm(KuralServisi kuralServisi, KategoriServisi kategoriServisi)
    {
        InitializeComponent();
        _kuralServisi = kuralServisi;
        _kategoriServisi = kategoriServisi;
        cmbTur.Items.AddRange(TurAdlari);
        cmbIslem.Items.AddRange(IslemAdlari);
        cmbTur.SelectedIndex = cmbIslem.SelectedIndex = 0;
    }

    private DuzenlemeKurali? Secili => dgvKurallar.CurrentRow?.Tag as DuzenlemeKurali;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile(int? secilecekId = null) => Mesaj.Dene(this, () =>
    {
        IReadOnlyList<Kategori> kategoriler = _kategoriServisi.Listele("", pasiflerDahil: true);
        Dictionary<int, string> kategoriAdlari = kategoriler.ToDictionary(k => k.Id, k => k.Ad);
        IReadOnlyList<DuzenlemeKurali> kurallar = _kuralServisi.Listele(txtAra.Text, chkPasifler.Checked);

        cmbKategori.DisplayMember = nameof(Kategori.Ad);
        cmbKategori.ValueMember = nameof(Kategori.Id);
        cmbKategori.DataSource = kategoriler.Where(k => k.Aktif).ToList();

        dgvKurallar.Rows.Clear();
        foreach (DuzenlemeKurali kural in kurallar)
        {
            KuralGirdisi girdi = KuralGirdisi.Yukle(kural);
            int satir = dgvKurallar.Rows.Add(kural.Oncelik, kural.Ad, KosulYaz(girdi),
                kural.KategoriId is int id ? kategoriAdlari[id] : "Karantina", kural.Aktif ? "Aktif" : "Pasif");
            dgvKurallar.Rows[satir].Tag = kural;
            if (kural.Id == secilecekId)
                dgvKurallar.CurrentCell = dgvKurallar.Rows[satir].Cells[0];
        }
        AlanlariDoldur();
    });

    private static string KosulYaz(KuralGirdisi girdi)
    {
        string uzantilar = girdi.Uzantilar.Length == 0 ? "bütün dosyalar" : girdi.Uzantilar;
        return girdi.Tur switch
        {
            KuralTuru.Boyut => $"en az {girdi.Esik} MB, {uzantilar}",
            KuralTuru.Yas => $"en az {girdi.Esik} günlük, {uzantilar}",
            _ => uzantilar
        };
    }

    private void AlanlariDoldur()
    {
        DuzenlemeKurali? kural = Secili;
        btnGuncelle.Enabled = kural is { Aktif: true };
        btnDurum.Enabled = kural is not null;
        btnDurum.Text = kural is { Aktif: false } ? "Aktif et" : "Pasife al";
        if (kural is null) return;

        KuralGirdisi girdi = KuralGirdisi.Yukle(kural);
        txtAd.Text = girdi.Ad;
        numOncelik.Value = Math.Clamp(girdi.Oncelik, numOncelik.Minimum, numOncelik.Maximum);
        cmbTur.SelectedIndex = (int)girdi.Tur;
        cmbIslem.SelectedIndex = (int)girdi.Islem;
        numEsik.Value = Math.Clamp(girdi.Esik, numEsik.Minimum, numEsik.Maximum);
        txtUzantilar.Text = girdi.Uzantilar;
        if (girdi.KategoriId is int kategoriId)
            cmbKategori.SelectedValue = kategoriId;
    }

    private KuralGirdisi GirdiyiOku()
    {
        var islem = (KuralIslemi)cmbIslem.SelectedIndex;
        return new KuralGirdisi((KuralTuru)cmbTur.SelectedIndex, txtAd.Text, (int)numOncelik.Value, islem,
            islem == KuralIslemi.Tasi ? cmbKategori.SelectedValue as int? : null, (long)numEsik.Value, txtUzantilar.Text);
    }

    // Seçilen türde ve işlemde kullanılmayan alanlar kapatılır.
    private void TurVeyaIslemDegisti(object? sender, EventArgs e)
    {
        numEsik.Enabled = cmbTur.SelectedIndex != (int)KuralTuru.Uzanti;
        lblEsik.Text = cmbTur.SelectedIndex == (int)KuralTuru.Yas ? "En az (gün):" : "En az (MB):";
        cmbKategori.Enabled = cmbIslem.SelectedIndex == (int)KuralIslemi.Tasi;
    }

    private void dgvKurallar_SelectionChanged(object? sender, EventArgs e) => AlanlariDoldur();

    private void FiltreDegisti(object? sender, EventArgs e) => Yenile();

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        DuzenlemeKurali? yeni = null;
        if (Mesaj.Dene(this, () => yeni = _kuralServisi.Ekle(GirdiyiOku())))
            Yenile(yeni!.Id);
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (Secili is not DuzenlemeKurali kural) return;
        DuzenlemeKurali? yeni = null;
        if (Mesaj.Dene(this, () => yeni = _kuralServisi.Degistir(kural, GirdiyiOku())))
            Yenile(yeni!.Id);
    }

    private void btnDurum_Click(object? sender, EventArgs e)
    {
        if (Secili is not DuzenlemeKurali kural) return;
        if (Mesaj.Dene(this, () => { if (kural.Aktif) _kuralServisi.PasifeAl(kural); else _kuralServisi.AktifEt(kural); }))
            Yenile(kural.Id);
    }
}
