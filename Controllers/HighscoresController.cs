// File: Controllers/HighscoresController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// Ganti 'JarkomApiNetSqlServer' dengan nama proyek .NET Anda
using JarkomApiNetSqlServer.Data;
using JarkomApiNetSqlServer.Models;

[Route("api/[controller]")]
[ApiController]
public class HighscoresController : ControllerBase
{
    private readonly ApiDbContext _context;

    public HighscoresController(ApiDbContext context)
    {
        _context = context;
    }

    // =============================================================
    // BAGIAN 1: GET (Untuk menampilkan list di Unity)
    // =============================================================
    // Unity akan memanggil endpoint ini saat panel game over muncul
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Highscore>>> GetHighscores()
    {
        return await _context.Highscores
                             .OrderByDescending(s => s.Score)
                             .Take(10)
                             .ToListAsync();
    }

    // =============================================================
    // BAGIAN 2: POST (Untuk submit skor dari Unity)
    // =============================================================
    // Unity akan memanggil endpoint ini saat tombol "Submit" diklik
    [HttpPost]
    public async Task<ActionResult<Highscore>> PostHighscore(HighscoreCreateDto scoreDto)
    {
        // 1. Cek apakah nama pemain sudah ada
        var existingHighscore = await _context.Highscores
            .FirstOrDefaultAsync(h => h.PlayerName.ToLower() == scoreDto.PlayerName.ToLower());

        if (existingHighscore != null)
        {
            // 2. JIKA NAMA SUDAH ADA
            // Cek apakah skor baru lebih tinggi dari skor lama
            if (scoreDto.Score > existingHighscore.Score)
            {
                // 2a. Jika LEBIH TINGGI, update skor
                existingHighscore.Score = scoreDto.Score;
                existingHighscore.CreatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Ok(existingHighscore); // Kirim balasan 200 OK
            }
            else
            {
                // 2b. Jika TIDAK LEBIH TINGGI, abaikan
                return Ok(existingHighscore); // Kirim balasan 200 OK
            }
        }
        else
        {
            // 3. JIKA NAMA BELUM ADA (Pemain Baru)
            // Buat entri baru di database
            var highscore = new Highscore
            {
                PlayerName = scoreDto.PlayerName,
                Score = scoreDto.Score,
                CreatedAt = DateTime.UtcNow
            };

            _context.Highscores.Add(highscore);
            await _context.SaveChangesAsync();

            // Kirim balasan 201 Created
            return CreatedAtAction(nameof(GetHighscores), new { id = highscore.Id }, highscore);
        }
    }
}