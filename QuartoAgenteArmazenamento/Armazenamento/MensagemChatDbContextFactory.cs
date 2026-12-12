using Microsoft.EntityFrameworkCore.Design;

namespace QuartoAgenteArmazenamento.Armazenamento;

public sealed class MensagemChatDbContextFactory: IDesignTimeDbContextFactory<MensagemChatDbContext>
{
    public MensagemChatDbContext CreateDbContext(string[] args)
    {
        const string connectionString = "Host=localhost;Port=5432;Database=agente;Username=postgres;Password=postgres";
        return new MensagemChatDbContext(connectionString);
    }
}