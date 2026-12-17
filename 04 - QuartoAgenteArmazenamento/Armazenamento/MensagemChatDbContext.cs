using Microsoft.EntityFrameworkCore;

namespace QuartoAgenteArmazenamento.Armazenamento;

public sealed class MensagemChatDbContext(string connectionString) : DbContext
{
    public DbSet<MensagemDeChat> MensagensDeChat { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
    }
}