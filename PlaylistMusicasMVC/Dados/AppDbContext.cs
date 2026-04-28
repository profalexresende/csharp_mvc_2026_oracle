using Microsoft.EntityFrameworkCore;
using PlaylistMusicasMVC.Models;

namespace PlaylistMusicasMVC.Dados
{
    public class AppDbContext: DbContext
    {
        // Construtor padrão
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tabela de músicas
        public DbSet<Musica> Musicas { get; set; }
    }
}
