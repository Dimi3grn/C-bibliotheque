namespace Bibliotheque.Models;

public class Emprunt
{
    public int       Id                  { get; set; }
    public int       LivreId             { get; set; }
    public string    NomEmprunteur       { get; set; } = "";
    public DateTime  DateEmprunt         { get; set; }
    public DateTime  DateRetourPrevue    { get; set; }
    public DateTime? DateRetourEffective { get; set; }
}
