// --- TAMBAHKAN DUA 'USING' INI DI BAGIAN PALING ATAS ---
using JarkomApiNetSqlServer.Data; // Untuk mengakses ApiDbContext
using Microsoft.EntityFrameworkCore;   // Untuk mengakses UseSqlServer()

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// (Ini adalah area untuk mendaftarkan service Anda)

builder.Services.AddControllers();

// --- TAMBAHKAN TIGA BARIS KODE DI BAWAH INI ---
// 1. Ambil Connection String dari appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Daftarkan ApiDbContext sebagai service
// 3. Beri tahu DbContext untuk menggunakan SQL Server dengan connection string tadi
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlServer(connectionString));
// -----------------------------------------------

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- SEMUA KODE SERVICE HARUS DITAMBAHKAN SEBELUM BARIS INI ---
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();