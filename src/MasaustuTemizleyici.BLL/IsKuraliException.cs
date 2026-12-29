namespace MasaustuTemizleyici.BLL;

/// <summary>Bir işlem iş kuralı yüzünden durduğunda fırlatılır. Mesajı kullanıcıya gösterilebilir.</summary>
public class IsKuraliException(string mesaj, Exception? neden = null) : Exception(mesaj, neden);
