using System.ComponentModel;

using Microsoft.Extensions.AI;

using OllamaSharp;

[Description("Obter o clima dado um local")]
static string ObterClima([Description("Local do qual deve ser usado para obter o clima")] string local)
    => $"O clima em {local} é nublado com no máximo 15° C."; 

var chatClient = new OllamaApiClient("http://localhost:11434", "granite4:350m");

var agent = chatClient.AsAIAgent(
    instructions: "Você é um ajudante prestativo. Responda em português do Brasil com objetividade",
    tools: [AIFunctionFactory.Create(ObterClima)]
);

await foreach (var response in agent.RunStreamingAsync("Qual é o clima em Belo Horizonte?"))
{
    Console.Write(response.Text);    
}
