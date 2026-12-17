namespace QuartoAgenteArmazenamento.Armazenamento;

public sealed class MensagemDeChat
{
    public long  Id { get; set; }
    public string SessionKey { get; set; } = string.Empty;
    public string MessageId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}