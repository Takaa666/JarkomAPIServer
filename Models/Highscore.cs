namespace JarkomApiNetSqlServer.Models
{
    public class Highscore
    {
        // EF Core akan otomatis menjadikan 'Id' sebagai Primary Key
        public int Id { get; set; }

        // EF Core akan otomatis memetakan ini ke kolom 'PlayerName'
        public string PlayerName { get; set; } = string.Empty;

        public int Score { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}