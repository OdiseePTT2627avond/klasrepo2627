
using BakkerijLimited.Models;
using BakkerijLimited.DAO;
using MySql.Data.MySqlClient;

namespace BakkerijLimited.DAO
{
    // Slaagt de klanten op in de DB
    public class KlantenDAO : IKlantenDAO
    {
        // REQ0019 De bakkerij kan een nieuwe klant registreren
        // Input:
        //      - klant: het klant object met de gegevens van de nieuwe klant
        // Output:
        //      - het aangemaakte klant object met uniek KlantId
        public Klant Create(Klant klant)
        {
            using var conn = new MySqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO Klanten (Naam) VALUES (@Naam); " +
                "SELECT LAST_INSERT_ID(); ",
                conn);

            cmd.Parameters.AddWithValue("@Naam", klant.Naam);
            klant.KlantId = Convert.ToInt32(cmd.ExecuteScalar());
            return klant;
        }
    
        public Klant? GetById(int id)
        {
            using var conn = new MySqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            var cmd = new MySqlCommand(
                "SELECT KlantId, Naam FROM Klanten WHERE KlantId = @Id",
                conn);

            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return new Klant(reader.GetString(1)) { KlantId = reader.GetInt32(0) };
        }

        public Klant? GetByNaam(string naam)
        {
            using var conn = new MySqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            var cmd = new MySqlCommand(
                "SELECT KlantId, Naam FROM Klanten WHERE Naam = @Naam",
                conn);

            cmd.Parameters.AddWithValue("@Naam", naam);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return new Klant(reader.GetString(1)) { KlantId = reader.GetInt32(0) };
        }

    }
}
