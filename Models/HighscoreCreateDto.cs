// Models/HighscoreCreateDto.cs
using System.ComponentModel.DataAnnotations;
namespace JarkomApiNetSqlServer.Models
{
    public class HighscoreCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string PlayerName { get; set; } = string.Empty;

        [Required]
        public int Score { get; set; }
    }
}