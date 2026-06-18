using Api_Spotify.Models;
using Microsoft.EntityFrameworkCore;


namespace SpotifyApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Musica> Musicas { get; set; }
}