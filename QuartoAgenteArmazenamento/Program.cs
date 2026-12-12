using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

using OllamaSharp;

using QuartoAgenteArmazenamento.Armazenamento;

const string ConnectionString = "Host=localhost;Port=5432;Database=agente;Username=postgres;Password=postgres";

await using var mensagemDbContext = new MensagemChatDbContext(ConnectionString);
await mensagemDbContext.Database.MigrateAsync();

//Início do chat
var chatClient = new OllamaApiClient(new Uri("http://localhost:11434"), "gemma3:1b");

var postgresProvider = new PostgresChatHistoryProvider(mensagemDbContext);
var agente = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "AgentePersistente",
    ChatOptions = new ChatOptions
    {
        Instructions = "Você é um assistente simpático. Dê respostas curtas.",
    },
    ChatHistoryProvider = postgresProvider
});


//Criação de uma nova sessão
var session = await agente.CreateSessionAsync();


//AS LINHAS COMENTADAS ABAIXO SÃO 2 MODOS DE COMO RECUPERAR UMA CONVERSA DE CHAT SIMPLES


//Primeiro modo de Recuperação de uma sessão -> usando DeserializeSessionAsync 
// {"stateBag":{"PostgresChatHistoryProvider":{"sessionKey":"33c1ce54b03d480fb8c7818744472972"}}}
// var session = await agente.DeserializeSessionAsync(JsonElement.Parse(
//     "{\"stateBag\":{\"PostgresChatHistoryProvider\":{\"sessionKey\":\"5ba40ff67ec24f1c991955496ee71309\"}}}"));


//Segundo modo de Recuperção - método BindSessionKey implementado em PostgresChatHistoryProvider
postgresProvider.BindSessionKey(session, "c7d39d56d50d450ea3708b18b39dce18");


const string comandoSair = "/sair"; 

Console.WriteLine($"Digite /sair para encerrar");
while (true)
{
    var entradaUsuario = Console.ReadLine();
    if (entradaUsuario.Equals(comandoSair, StringComparison.InvariantCultureIgnoreCase))
        break;

    Console.WriteLine(await agente.RunAsync(entradaUsuario, session));
    Console.WriteLine(await agente.SerializeSessionAsync(session));
}


