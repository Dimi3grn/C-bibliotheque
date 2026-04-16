using Bibliotheque.Models;
using MySql.Data.MySqlClient;

namespace Bibliotheque.Data;

public static class DatabaseHelper
{
    private const string ConnectionString =
        "Server=localhost;Database=bibliotheque;Uid=root;Pwd=;CharSet=utf8mb4;";

    // ── Connexion ─────────────────────────────────────────────────────────────
    public static MySqlConnection GetConnection()
    {
        var conn = new MySqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    // =========================================================================
    //  LIVRES
    // =========================================================================

    public static List<Livre> GetAllLivres()
    {
        var livres = new List<Livre>();
        using var conn = GetConnection();
        using var cmd  = new MySqlCommand("SELECT * FROM livres ORDER BY Titre", conn);
        using var rdr  = cmd.ExecuteReader();
        while (rdr.Read()) livres.Add(MapLivre(rdr));
        return livres;
    }

    public static List<Livre> Rechercher(string motCle, string champ)
    {
        var livres = new List<Livre>();
        string where = champ switch
        {
            "Titre"  => "WHERE Titre  LIKE @q",
            "Auteur" => "WHERE Auteur LIKE @q",
            "Genre"  => "WHERE Genre  LIKE @q",
            "ISBN"   => "WHERE ISBN   LIKE @q",
            _        => "WHERE Titre LIKE @q OR Auteur LIKE @q OR Genre LIKE @q OR ISBN LIKE @q"
        };
        using var conn = GetConnection();
        using var cmd  = new MySqlCommand($"SELECT * FROM livres {where} ORDER BY Titre", conn);
        cmd.Parameters.AddWithValue("@q", $"%{motCle}%");
        using var rdr = cmd.ExecuteReader();
        while (rdr.Read()) livres.Add(MapLivre(rdr));
        return livres;
    }

    public static void AjouterLivre(Livre l)
    {
        using var conn = GetConnection();
        const string sql = @"
            INSERT INTO livres (Titre, Auteur, ISBN, AnneePublication, Genre, Rayon, Etagere, Disponible, CouverturePath)
            VALUES (@titre, @auteur, @isbn, @annee, @genre, @rayon, @etagere, @dispo, @cover)";
        using var cmd = new MySqlCommand(sql, conn);
        BindLivreParams(cmd, l);
        cmd.ExecuteNonQuery();
    }

    public static void ModifierLivre(Livre l)
    {
        using var conn = GetConnection();
        const string sql = @"
            UPDATE livres SET
                Titre            = @titre,
                Auteur           = @auteur,
                ISBN             = @isbn,
                AnneePublication = @annee,
                Genre            = @genre,
                Rayon            = @rayon,
                Etagere          = @etagere,
                Disponible       = @dispo,
                CouverturePath   = @cover
            WHERE Id = @id";
        using var cmd = new MySqlCommand(sql, conn);
        BindLivreParams(cmd, l);
        cmd.Parameters.AddWithValue("@id", l.Id);
        cmd.ExecuteNonQuery();
    }

    public static void SupprimerLivre(int id)
    {
        using var conn = GetConnection();
        using var cmd  = new MySqlCommand("DELETE FROM livres WHERE Id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // =========================================================================
    //  EMPRUNTS
    // =========================================================================

    // Retourne l'emprunt actif pour un livre (null si disponible)
    public static Emprunt? GetEmpruntActif(int livreId)
    {
        using var conn = GetConnection();
        const string sql = @"
            SELECT * FROM emprunts
            WHERE LivreId = @id AND DateRetourEffective IS NULL
            LIMIT 1";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", livreId);
        using var rdr = cmd.ExecuteReader();
        return rdr.Read() ? MapEmprunt(rdr) : null;
    }

    public static void EmprunterLivre(int livreId, string emprunteur, DateTime dateRetourPrevue)
    {
        using var conn = GetConnection();
        using var tx   = conn.BeginTransaction();
        try
        {
            // Insérer emprunt
            const string sqlEmprunt = @"
                INSERT INTO emprunts (LivreId, NomEmprunteur, DateEmprunt, DateRetourPrevue)
                VALUES (@lid, @nom, @de, @drp)";
            using var cmd1 = new MySqlCommand(sqlEmprunt, conn, tx);
            cmd1.Parameters.AddWithValue("@lid", livreId);
            cmd1.Parameters.AddWithValue("@nom", emprunteur);
            cmd1.Parameters.AddWithValue("@de",  DateTime.Today.ToString("yyyy-MM-dd"));
            cmd1.Parameters.AddWithValue("@drp", dateRetourPrevue.ToString("yyyy-MM-dd"));
            cmd1.ExecuteNonQuery();

            // Marquer indisponible
            using var cmd2 = new MySqlCommand(
                "UPDATE livres SET Disponible = 0 WHERE Id = @id", conn, tx);
            cmd2.Parameters.AddWithValue("@id", livreId);
            cmd2.ExecuteNonQuery();

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public static void RetournerLivre(int empruntId, int livreId)
    {
        using var conn = GetConnection();
        using var tx   = conn.BeginTransaction();
        try
        {
            // Clore l'emprunt
            using var cmd1 = new MySqlCommand(
                "UPDATE emprunts SET DateRetourEffective = @d WHERE Id = @id", conn, tx);
            cmd1.Parameters.AddWithValue("@d",  DateTime.Today.ToString("yyyy-MM-dd"));
            cmd1.Parameters.AddWithValue("@id", empruntId);
            cmd1.ExecuteNonQuery();

            // Remettre disponible
            using var cmd2 = new MySqlCommand(
                "UPDATE livres SET Disponible = 1 WHERE Id = @id", conn, tx);
            cmd2.Parameters.AddWithValue("@id", livreId);
            cmd2.ExecuteNonQuery();

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    // =========================================================================
    //  HELPERS PRIVÉS
    // =========================================================================

    private static Livre MapLivre(MySqlDataReader rdr) => new()
    {
        Id               = rdr.GetInt32("Id"),
        Titre            = rdr.GetString("Titre"),
        Auteur           = rdr.GetString("Auteur"),
        ISBN             = rdr.IsDBNull(rdr.GetOrdinal("ISBN"))             ? "" : rdr.GetString("ISBN"),
        AnneePublication = rdr.IsDBNull(rdr.GetOrdinal("AnneePublication")) ? 0  : rdr.GetInt32("AnneePublication"),
        Genre            = rdr.IsDBNull(rdr.GetOrdinal("Genre"))            ? "" : rdr.GetString("Genre"),
        Rayon            = rdr.IsDBNull(rdr.GetOrdinal("Rayon"))            ? "" : rdr.GetString("Rayon"),
        Etagere          = rdr.IsDBNull(rdr.GetOrdinal("Etagere"))          ? "" : rdr.GetString("Etagere"),
        Disponible       = rdr.GetBoolean("Disponible"),
        CouverturePath   = rdr.IsDBNull(rdr.GetOrdinal("CouverturePath"))   ? "" : rdr.GetString("CouverturePath"),
    };

    private static Emprunt MapEmprunt(MySqlDataReader rdr) => new()
    {
        Id                  = rdr.GetInt32("Id"),
        LivreId             = rdr.GetInt32("LivreId"),
        NomEmprunteur       = rdr.GetString("NomEmprunteur"),
        DateEmprunt         = rdr.GetDateTime("DateEmprunt"),
        DateRetourPrevue    = rdr.GetDateTime("DateRetourPrevue"),
        DateRetourEffective = rdr.IsDBNull(rdr.GetOrdinal("DateRetourEffective"))
                                ? null
                                : rdr.GetDateTime("DateRetourEffective"),
    };

    private static void BindLivreParams(MySqlCommand cmd, Livre l)
    {
        cmd.Parameters.AddWithValue("@titre",  l.Titre);
        cmd.Parameters.AddWithValue("@auteur", l.Auteur);
        cmd.Parameters.AddWithValue("@isbn",   l.ISBN);
        cmd.Parameters.AddWithValue("@annee",  l.AnneePublication);
        cmd.Parameters.AddWithValue("@genre",  l.Genre);
        cmd.Parameters.AddWithValue("@rayon",  l.Rayon);
        cmd.Parameters.AddWithValue("@etagere",l.Etagere);
        cmd.Parameters.AddWithValue("@dispo",  l.Disponible ? 1 : 0);
        cmd.Parameters.AddWithValue("@cover",  string.IsNullOrEmpty(l.CouverturePath)
                                                ? DBNull.Value : l.CouverturePath);
    }
}
