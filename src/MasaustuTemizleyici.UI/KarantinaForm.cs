using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

public partial class KarantinaForm : Form
{
    private readonly KarantinaServisi _servis;

    public KarantinaForm(KarantinaServisi servis)
    {
        InitializeComponent();
        _servis = servis;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private List<DosyaIslemi> Secilenler() => dgvKarantina.Rows.Cast<DataGridViewRow>()
        .Where(s => s.Cells[colSec.Index].Value is true).Select(s => (DosyaIslemi)s.Tag!).ToList();

    private void Yenile() => Mesaj.Dene(this, () =>
    {
        IReadOnlyList<KarantinaKaydi> kayitlar = _servis.Listele();
        dgvKarantina.Rows.Clear();
        foreach (KarantinaKaydi kayit in kayitlar)
        {
            int satir = dgvKarantina.Rows.Add(false, kayit.Islem.Dosya.Ad, BoyutBicimi.Yaz(kayit.Islem.Dosya.BoyutBayt),
                kayit.Tarama.KlasorYolu, kayit.Islem.KuralAdi, kayit.Tarama.Tarih.ToString("dd.MM.yyyy HH:mm"));
            dgvKarantina.Rows[satir].Tag = kayit.Islem;
        }
        btnTumunuSec.Enabled = kayitlar.Count > 0;
        OzetiYenile();
    });

    private void OzetiYenile()
    {
        List<DosyaIslemi> secilenler = Secilenler();
        btnGonder.Enabled = secilenler.Count > 0;
        lblOzet.Text = dgvKarantina.Rows.Count == 0
            ? "Karantinada dosya yok."
            : $"{dgvKarantina.Rows.Count} dosyadan {secilenler.Count} tanesi seçili, "
              + $"toplam {BoyutBicimi.Yaz(secilenler.Sum(i => i.Dosya.BoyutBayt))}.";
    }

    private void btnTumunuSec_Click(object? sender, EventArgs e)
    {
        foreach (DataGridViewRow satir in dgvKarantina.Rows)
            satir.Cells[colSec.Index].Value = true;
    }

    private void btnGonder_Click(object? sender, EventArgs e)
    {
        List<DosyaIslemi> secilenler = Secilenler();
        if (!Mesaj.Sor(this, $"{secilenler.Count} dosya Geri Dönüşüm Kutusu'na gönderilecek. "
            + "Sonrasında bu programdan geri alınamaz, yalnızca Geri Dönüşüm Kutusu'ndan geri yüklenebilir. Onaylıyor musunuz?"))
            return;

        IReadOnlyList<string> sorunlar = [];
        Mesaj.Dene(this, () => sorunlar = _servis.CopeGonder(secilenler));
        Yenile();
        if (sorunlar.Count > 0)
            Mesaj.Uyar(this, "Bazı dosyalar gönderilemedi:" + Environment.NewLine + string.Join(Environment.NewLine, sorunlar.Take(10)));
    }

    // İşaret kutusu değişikliği, hücreden çıkmayı beklemeden işlensin.
    private void dgvKarantina_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvKarantina.IsCurrentCellDirty)
            dgvKarantina.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void dgvKarantina_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex == colSec.Index)
            OzetiYenile();
    }
}
