using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

public static class DbHelper
{
    private static string connStr = "Server=127.0.0.1;Database=valorant_journal;Uid=root;Pwd=;";

    private static MySqlConnection GetConn() => new MySqlConnection(connStr);

    public static List<ValorantStat> GetAll()
    {
        var list = new List<ValorantStat>();
        using (var conn = GetConn())
        {
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM stats ORDER BY id DESC", conn);
            var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new ValorantStat
                {
                    Id = r.GetInt32("id"),
                    Agent = r.GetString("agent"),
                    Score = r.GetInt32("score"),
                    Kills = r.GetInt32("kills"),
                    PlayDate = r.IsDBNull("play_date") ? null : r.GetDateTime("play_date")
                });
            }
        }
        return list;
    }

    public static void Insert(ValorantStat s)
    {
        using (var conn = GetConn())
        {
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO stats(agent, score, kills, play_date) VALUES (@a,@s,@k,@d)", conn);

            cmd.Parameters.AddWithValue("@a", s.Agent);
            cmd.Parameters.AddWithValue("@s", s.Score);
            cmd.Parameters.AddWithValue("@k", s.Kills);
            cmd.Parameters.AddWithValue("@d", s.PlayDate);

            cmd.ExecuteNonQuery();
        }
    }

    public static void Update(ValorantStat s)
    {
        using (var conn = GetConn())
        {
            conn.Open();
            var cmd = new MySqlCommand(
                "UPDATE stats SET agent=@a, score=@s, kills=@k, play_date=@d WHERE id=@id", conn);

            cmd.Parameters.AddWithValue("@a", s.Agent);
            cmd.Parameters.AddWithValue("@s", s.Score);
            cmd.Parameters.AddWithValue("@k", s.Kills);
            cmd.Parameters.AddWithValue("@d", s.PlayDate);
            cmd.Parameters.AddWithValue("@id", s.Id);

            cmd.ExecuteNonQuery();
        }
    }

    public static void Delete(int id)
    {
        using (var conn = GetConn())
        {
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM stats WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
