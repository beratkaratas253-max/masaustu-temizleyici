using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

/// <summary>Klasörü seçtirir, taramayı servisten ister ve sonucu listeler. İş kuralı içermez.</summary>
public partial class AnaForm : Form
{
    private readonly TaramaServisi _taramaServisi;
    private Tarama? _tarama;

    public AnaForm(TaramaServisi taramaServisi)
    {
        InitializeComponent();
        _taramaServisi = taramaServisi;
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
        catch (IsKuraliException hata)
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
        lblOzet.Text = $"{_tarama.Islemler.Count} dosyadan {secili.Count} tanesi seçili, "
            + $"toplam {BoyutBicimi.Yaz(secili.Sum(i => i.Dosya.BoyutBayt))}.";
    }

    private void Uyar(string mesaj) =>
        MessageBox.Show(this, mesaj, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
