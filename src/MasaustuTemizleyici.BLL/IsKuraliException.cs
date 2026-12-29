namespace MasaustuTemizleyici.BLL;

/// <summary>Bir iş kuralı işlemi engellediğinde fırlatılır. Mesajı kullanıcıya gösterilebilir.</summary>
public class IsKuraliException(string mesaj) : Exception(mesaj);
