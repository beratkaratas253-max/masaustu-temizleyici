namespace MasaustuTemizleyici.Entities;

/// <summary>Veritabanına ulaşılamadığında veya kayıt yapılamadığında fırlatılır. Üst katmanlar MySQL'i bilmek zorunda kalmaz.</summary>
public class VeriErisimException(string mesaj, Exception? neden = null) : Exception(mesaj, neden);
