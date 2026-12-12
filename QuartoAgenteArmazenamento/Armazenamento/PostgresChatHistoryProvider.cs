using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace QuartoAgenteArmazenamento.Armazenamento;

public sealed class State()
{
    [JsonPropertyName("sessionKey")]
    public string SessionKey { get; set; } = Guid.NewGuid().ToString("N");
}


public sealed class PostgresChatHistoryProvider(MensagemChatDbContext mensagemChatDbContext) : ChatHistoryProvider
{
    private readonly ProviderSessionState<State> _sessionState =
        new(stateInitializer: _ => new State(),
            stateKey: nameof(PostgresChatHistoryProvider));

    protected override async ValueTask<IEnumerable<ChatMessage>> ProvideChatHistoryAsync(InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        var sessionState = _sessionState.GetOrInitializeState(context.Session);

        var payloads = await mensagemChatDbContext
            .MensagensDeChat
            .AsNoTracking()
            .Where(m => m.SessionKey == sessionState.SessionKey)
            .OrderBy(m => m.Id)
            .Select(m => m.PayloadJson)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var mensagens = payloads
            .Select(json => JsonSerializer.Deserialize<ChatMessage>(json))
            .Where(message => message is not null);

        return mensagens!;
    }
    
    protected override async ValueTask StoreChatHistoryAsync(InvokedContext context, CancellationToken cancellationToken = default)
    {
        var sessionState = _sessionState.GetOrInitializeState(context.Session);
        
        var newMessages = context.RequestMessages.Concat(context.ResponseMessages ?? []);

        var mensagens = newMessages.Select(message => new MensagemDeChat
        {
            SessionKey = sessionState.SessionKey,
            MessageId = message.MessageId ?? Guid.NewGuid().ToString("N"),
            Role = message.Role.Value,
            PayloadJson = JsonSerializer.Serialize(message)
        });

        await mensagemChatDbContext.MensagensDeChat.AddRangeAsync(mensagens, cancellationToken).ConfigureAwait(false);
        await mensagemChatDbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
    
    public void BindSessionKey(AgentSession session, string existingSessionKey)
    {
        _sessionState.SaveState(session, new State { SessionKey = existingSessionKey });
    }
}