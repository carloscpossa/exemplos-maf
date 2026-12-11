using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var apiKey = "";
var openAiClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions
{
    Endpoint = new Uri("https://openrouter.ai/api/v1")
});

var chatClient = openAiClient
    .GetChatClient("google/gemma-3-4b-it")
    .AsIChatClient();

var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "TerceiroAgente",
    ChatOptions = new ChatOptions
    {
        Instructions = "Você é um assistente simpático. Dê respostas curtas.",
        Temperature = 0.7f
    }
});

//var chatClient = new OllamaApiClient("http://localhost:11434", "granite4:350m");

// var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
// {
//     ChatOptions = new ChatOptions
//     {
//         Instructions = "Você é um assistente simpático. Dê respostas curtas.",
//         Temperature = 0.5f
//     }
// });

var session = await agent.CreateSessionAsync();

Console.WriteLine(await agent.RunAsync(
    "Meu nome é Carlos e adoro futebol. Sou torcedor do Cruzeiro Esporte Clube de Belo Horizonte, Minas Gerais, Brasil.", session));

Console.WriteLine(await agent.RunAsync("O que você lembra sobre mim?", session));

Console.WriteLine(await agent.RunAsync("Sou da mesma cidade do meu time. Você sabe de onde sou?", session));

