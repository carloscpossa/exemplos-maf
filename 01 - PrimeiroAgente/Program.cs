using System.ClientModel;

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

using OpenAI;
using OpenAI.Chat;

//var chatClient = new OllamaApiClient("http://localhost:11434", "gemma3:1b");
var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY")!;

var options = new OpenAIClientOptions { Endpoint = new Uri("https://openrouter.ai/api/v1") };
var openAiChatClient = new ChatClient("deepseek/deepseek-v4.1-flash-1017", new ApiKeyCredential(apiKey), options);

var chatClient = openAiChatClient.AsIChatClient();

var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
    {
        Name = "AgenteTurismo",
        ChatOptions = new ChatOptions
        {
            Instructions = "Você é um assitente de turismo conhecedor de cidades pelo mundo. Responda de maneira objetiva e em português. Não invente resposta quando não souber.",
            Temperature = 0.2f,
        }
    }
);

Console.WriteLine("Para sair, digite /exit ou /sair");

while (true)
{
    var userPrompt = Console.ReadLine() ?? string.Empty;
    if (string.Equals(userPrompt, "/sair", StringComparison.InvariantCultureIgnoreCase) || string.Equals(userPrompt, "/exit", StringComparison.InvariantCultureIgnoreCase))
        break;
    
    var response = await agent.RunAsync<IReadOnlyCollection<Cidade>>(userPrompt);
    var cities = response.Result;
    
    if (cities.Count == 0)
    {
        Console.WriteLine("Não foi possível obter as cidades.");
        if (response.FinishReason is { } reason)
        {
            Console.WriteLine(reason.Value);
        }
    }
    else
    {
        foreach (var city in cities)
        {
            Console.WriteLine(city.ToString());
        }
    }
}