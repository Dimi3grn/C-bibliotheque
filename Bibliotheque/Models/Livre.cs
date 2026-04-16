namespace Bibliotheque.Models;

public class Livre
{
    public int    Id               { get; set; }
    public string Titre            { get; set; } = "";
    public string Auteur           { get; set; } = "";
    public string ISBN             { get; set; } = "";
    public int    AnneePublication { get; set; }
    public string Genre            { get; set; } = "";
    public string Rayon            { get; set; } = "";
    public string Etagere          { get; set; } = "";
    public bool   Disponible       { get; set; } = true;
    public string CouverturePath   { get; set; } = "";
}
