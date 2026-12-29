using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

public partial class KategorilerForm : Form
{
    private readonly KategoriServisi _servis;

    public KategorilerForm(KategoriServisi servis)
    {
        InitializeComponent();
        _servis = servis;
    }

    private Kategori? Secili => dgvKategoriler.CurrentRow?.Tag as Kategori;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile(int? secilecekId = null) => Mesaj.Dene(this, () =>
    {
        IReadOnlyList<Kategori> kategoriler = _servis.Listele(txtAra.Text, chkPasifler.Checked);
        dgvKategoriler.Rows.Clear();
        foreach (Kategori kategori in kategoriler)
        {
            int satir = dgvKategoriler.Rows.Add(kategori.Ad, kategori.KlasorAdi, kategori.Aktif ? "Aktif" : "Pasif");
            dgvKategoriler.Rows[satir].Tag = kategori;
            if (kategori.Id == secilecekId)
                dgvKategoriler.CurrentCell = dgvKategoriler.Rows[satir].Cells[0];
        }
        AlanlariDoldur();
    });

    private void AlanlariDoldur()
    {
        Kategori? kategori = Secili;
        txtAd.Text = kategori?.Ad ?? "";
        txtKlasorAdi.Text = kategori?.KlasorAdi ?? "";
        btnGuncelle.Enabled = btnDurum.Enabled = kategori is not null;
        btnDurum.Text = kategori is { Aktif: false } ? "Aktif et" : "Pasife al";
    }

    private void dgvKategoriler_SelectionChanged(object? sender, EventArgs e) => AlanlariDoldur();

    private void FiltreDegisti(object? sender, EventArgs e) => Yenile();

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        Kategori? yeni = null;
        if (Mesaj.Dene(this, () => yeni = _servis.Ekle(txtAd.Text, txtKlasorAdi.Text)))
            Yenile(yeni!.Id);
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (Secili is Kategori kategori && Mesaj.Dene(this, () => _servis.Guncelle(kategori, txtAd.Text, txtKlasorAdi.Text)))
            Yenile(kategori.Id);
    }

    private void btnDurum_Click(object? sender, EventArgs e)
    {
        if (Secili is not Kategori kategori) return;
        if (Mesaj.Dene(this, () => { if (kategori.Aktif) _servis.PasifeAl(kategori); else _servis.AktifEt(kategori); }))
            Yenile(kategori.Id);
    }
}
