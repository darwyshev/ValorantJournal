using MySql.Data.MySqlClient;

public class Database
{
    private string connectionString = "Server=localhost;Database=valorant_journal;Uid=root;Pwd=;";

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}
