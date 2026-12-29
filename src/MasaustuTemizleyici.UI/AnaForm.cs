using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

/// <summary>Klasörü seçtirir, taramayı servisten ister ve sonucu listeler. İş kuralı içermez.</summary>
public partial class AnaForm : Form
{
    private readonly TaramaServisi _taramaServisi;
    private readonly DuzenlemeServisi _duzenlemeServisi;
    private readonly KuralServisi _kuralServisi;
    private readonly KategoriServisi _kategoriServisi;
    private readonly KarantinaServisi _karantinaServisi;
    private readonly GecmisServisi _gecmisServisi;
    private Tarama? _tarama;

    public AnaForm(TaramaServisi taramaServisi, DuzenlemeServisi duzenlemeServisi, KuralServisi kuralServisi,
        KategoriServisi kategoriServisi, KarantinaServisi karantinaServisi, GecmisServisi gecmisServisi)
    {
        InitializeComponent();
        _taramaServisi = taramaServisi;
        _duzenlemeServisi = duzenlemeServisi;
        _kuralServisi = kuralServisi;
        _kategoriServisi = kategoriServisi;
        _karantinaServisi = karantinaServisi;
        _gecmisServisi = gecmisServisi;
        GeriAlDugmesiniYenile();
    }

    private void mnuKurallar_Click(object? sender, EventArgs e) =>
        EkranAc(new KurallarForm(_kuralServisi, _kategoriServisi));

    private void mnuKategoriler_Click(object? sender, EventArgs e) => EkranAc(new KategorilerForm(_kategoriServisi));

    private void mnuKarantina_Click(object? sender, EventArgs e) => EkranAc(new KarantinaForm(_karantinaServisi));

    private void mnuGecmis_Click(object? sender, EventArgs e) => EkranAc(new GecmisForm(_gecmisServisi, _duzenlemeServisi));

    private void EkranAc(Form form)
    {
        using (form)
            form.ShowDialog(this);

        // Kurallar veya dosyalar değişmiş olabilir, eski önizleme geçersizdir.
        OnizlemeyiTemizle();
        GeriAlDugmesiniYenile();
    }

    private void btnSec_Click(object? sender, EventArgs e)
    {
        using var pencere = new FolderBrowserDialog
        {
            Description = "Düzenlenecek klasörü seçin",
            UseDescriptionForTitle = true
        };
        if (pencere.ShowDialog(this) == DialogResult.OK)
            txtKlasor.Text = pencere.SelectedPath;
    }

    private void btnTara_Click(object? sender, EventArgs e)
    {
        OnizlemeyiTemizle();
        try
        {
            _tarama = _taramaServisi.Tara(txtKlasor.Text);
        }
        catch (Exception hata) when (hata is IsKuraliException or VeriErisimException)
        {
            Uyar(hata.Message);
            return;
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            Uyar("Klasör okunamadı: " + hata.Message);
            return;
        }

        foreach (DosyaIslemi islem in _tarama.Islemler)
        {
            int satir = dgvOnizleme.Rows.Add(
                true,
                islem.Dosya.Ad,
                BoyutBicimi.Yaz(islem.Dosya.BoyutBayt),
                islem.Islem == KuralIslemi.Tasi ? "Taşı" : "Karantinaya al",
                Path.GetFileName(Path.GetDirectoryName(islem.HedefYol)) ?? "",
                islem.KuralAdi);
            dgvOnizleme.Rows[satir].Tag = islem;
        }
        btnVazgec.Enabled = _tarama.Islemler.Count > 0;
        OzetiYenile();
    }

    private void btnVazgec_Click(object? sender, EventArgs e) => OnizlemeyiTemizle();

    private void btnUygula_Click(object? sender, EventArgs e)
    {
        if (_tarama is null) return;

        Tarama tarama = _tarama;
        int secili = tarama.Islemler.Count(i => i.Durum == IslemDurumu.Bekliyor);
        if (!Sor($"{secili} dosya listedeki klasörlere taşınacak. Onaylıyor musunuz?"))
            return;

        try
        {
            _duzenlemeServisi.Onayla(tarama);
            _duzenlemeServisi.Uygula(tarama);
        }
        catch (Exception hata) when (hata is IsKuraliException or VeriErisimException)
        {
            Uyar(hata.Message);
            return;
        }
        finally
        {
            OnizlemeyiTemizle();
            GeriAlDugmesiniYenile();
        }

        int tasinan = tarama.Islemler.Count(i => i.Durum == IslemDurumu.Basarili);
        lblOzet.Text = $"{tasinan} dosya düzenlendi.";
        SorunlulariGoster($"{tasinan} dosya düzenlendi, bazı dosyalar işlenemedi:", tarama);
    }

    private void btnGeriAl_Click(object? sender, EventArgs e)
    {
        Tarama? tarama;
        try
        {
            tarama = _duzenlemeServisi.SonGeriAlinabilir();
        }
        catch (VeriErisimException hata)
        {
            Uyar(hata.Message);
            return;
        }
        if (tarama is null) return;

        int adet = tarama.Islemler.Count(i => i.Durum == IslemDurumu.Basarili);
        if (!Sor($"{tarama.KlasorYolu} klasöründeki {adet} dosya eski yerine taşınacak. Onaylıyor musunuz?"))
            return;

        try
        {
            _duzenlemeServisi.GeriAl(tarama);
        }
        catch (Exception hata) when (hata is IsKuraliException or VeriErisimException)
        {
            Uyar(hata.Message);
            return;
        }
        finally
        {
            OnizlemeyiTemizle();
            GeriAlDugmesiniYenile();
        }

        int donen = tarama.Islemler.Count(i => i.Durum == IslemDurumu.GeriAlindi);
        lblOzet.Text = $"{donen} dosya eski yerine taşındı.";
        if (tarama.Durum != TaramaDurumu.GeriAlindi)
            SorunlulariGoster("Bazı dosyalar geri alınamadı:", tarama);
    }

    // İşaret kutusu değişikliği, hücreden çıkmayı beklemeden işlensin.
    private void dgvOnizleme_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvOnizleme.IsCurrentCellDirty)
            dgvOnizleme.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void dgvOnizleme_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colSec.Index
            || dgvOnizleme.Rows[e.RowIndex].Tag is not DosyaIslemi islem)
            return;

        if (dgvOnizleme.Rows[e.RowIndex].Cells[colSec.Index].Value is true)
            islem.DahilEt();
        else
            islem.HaricTut();
        OzetiYenile();
    }

    private void OnizlemeyiTemizle()
    {
        _tarama = null;
        dgvOnizleme.Rows.Clear();
        btnVazgec.Enabled = false;
        btnUygula.Enabled = false;
        lblOzet.Text = "Bir klasör seçip Tara düğmesine basın.";
    }

    private void OzetiYenile()
    {
        if (_tarama is null) return;
        if (_tarama.Islemler.Count == 0)
        {
            lblOzet.Text = "Kurallara uyan dosya bulunamadı.";
            return;
        }

        List<DosyaIslemi> secili = _tarama.Islemler.Where(i => i.Durum == IslemDurumu.Bekliyor).ToList();
        btnUygula.Enabled = secili.Count > 0;
        lblOzet.Text = $"{_tarama.Islemler.Count} dosyadan {secili.Count} tanesi seçili, "
            + $"toplam {BoyutBicimi.Yaz(secili.Sum(i => i.Dosya.BoyutBayt))}.";
    }

    private void GeriAlDugmesiniYenile()
    {
        try
        {
            btnGeriAl.Enabled = _duzenlemeServisi.SonGeriAlinabilir() is not null;
        }
        catch (VeriErisimException)
        {
            // Bağlantı hatası, işlemi başlatan düğmede zaten gösterilir.
            btnGeriAl.Enabled = false;
        }
    }

    private void SorunlulariGoster(string baslik, Tarama tarama)
    {
        List<string> satirlar = tarama.Islemler.Where(i => i.HataMesaji is not null)
            .Select(i => $"• {i.Dosya.Ad}: {i.HataMesaji}").ToList();
        if (satirlar.Count == 0) return;

        const int enFazla = 10;
        string liste = string.Join(Environment.NewLine, satirlar.Take(enFazla));
        if (satirlar.Count > enFazla)
            liste += $"{Environment.NewLine}ve {satirlar.Count - enFazla} dosya daha";
        Uyar(baslik + Environment.NewLine + Environment.NewLine + liste);
    }

    private bool Sor(string soru) => Mesaj.Sor(this, soru);

    private void Uyar(string mesaj) => Mesaj.Uyar(this, mesaj);
}
