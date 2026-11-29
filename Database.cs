using Microsoft.Data.Sqlite;
using System.Data;

namespace MakiUniformManager;

internal static class Database
{
    private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MakiLabs", "MakiUniformManager"); 

    public static string FilePath =>
        Path.Combine(Folder, "divise.db"); //qui è dove si trova il nostro DataBase


    public static void Initialize()
    {
        Directory.CreateDirectory(Folder); //crea la cartella

        using var connection =
            new SqliteConnection($"Data Source={FilePath}"); //strada del database

        connection.Open(); //si connette al database

        using var command = connection.CreateCommand(); //crea un comando Query

        //questo è il testo del comando, bisogna seguire le regole SQL
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Dipendenti (
                Id INTEGER PRIMARY KEY,
                Nome TEXT NOT NULL,
                Cognome TEXT NOT NULL,
                Attivo INTEGER NOT NULL DEFAULT 1
            );
            """;

        command.ExecuteNonQuery(); //a quanto pare esegue il comando NON Query?
    }


    public static DataTable GetDipendenti()
    {
        using var connection =
            new SqliteConnection($"Data Source={FilePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
        SELECT Id, Nome, Cognome, Attivo 
        FROM Dipendenti
        ORDER BY Cognome, Nome;
        """;

        using var reader = command.ExecuteReader(); //esegue la query

        var table = new DataTable(); //è una tabella excel praticamente, ma non excel
        table.Load(reader); //carica il risultato della query e lo mette sulla tabella

        return table; //restituisce quella tabella
    }


    public static void AddDipendente(string nome, string cognome, bool attivo)
    {
        using var connection = new SqliteConnection($"Data Source ={FilePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        //qui sotto inserisco in Dipendenti (una pagina di Divise.db) con insert into (NonQuery)
        //di seguito $nome e $cognome sono parametri SQL, quindi segue altre regole
        command.CommandText = """
            INSERT INTO Dipendenti (Nome, Cognome, Attivo) 
            VALUES ($nome, $cognome, $attivo);
            """;

        command.Parameters.AddWithValue("$nome", nome);
        command.Parameters.AddWithValue("$cognome", cognome);
        command.Parameters.AddWithValue("$attivo", attivo ? 1 : 0);

        command.ExecuteNonQuery();
    }

    public static bool DelDipendente(long id)
    {
        using var connection = new SqliteConnection($"Data Source={FilePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM Dipendenti
            WHERE Id = $id;
            """;

        command.Parameters.AddWithValue("$id", id);

        int righeEliminate = command.ExecuteNonQuery();

        return righeEliminate == 1;

    }

    public static bool UpdDipendente(long id, string nome, string cognome, bool attivo)
    {
        using var connection = new SqliteConnection($"Data Source={FilePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE Dipendenti
            SET Nome = $nome,
                Cognome = $cognome,
                Attivo = $attivo
            WHERE Id = $id;
            """;

        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$nome", nome);
        command.Parameters.AddWithValue("$cognome", cognome);
        command.Parameters.AddWithValue("$attivo", attivo ? 1 : 0);

        int righeModificate = command.ExecuteNonQuery();

        return righeModificate == 1;
    }


    public static bool DipendenteEsiste(string nome, string cognome, long? idDaIgnorare = null)
    {
        using var connection = new SqliteConnection($"Data Source={FilePath}");

        connection.Open();

        using var command = connection.CreateCommand();

        //NOCASE rende non Keysensitive
        command.CommandText = """
        SELECT COUNT(*)
        FROM Dipendenti
        WHERE Nome = $nome COLLATE NOCASE
        AND Cognome = $cognome COLLATE NOCASE
        AND ($ignoraId IS NULL OR Id <> $ignoraId);
        """;

        command.Parameters.AddWithValue("$nome", nome);
        command.Parameters.AddWithValue("$cognome", cognome);
        command.Parameters.AddWithValue("$ignoraId", (object?)idDaIgnorare ?? DBNull.Value);

        return Convert.ToInt64(command.ExecuteScalar()) > 0; //executeScalar restituisce object, noi vogliamo un numero
        ;
    }
}