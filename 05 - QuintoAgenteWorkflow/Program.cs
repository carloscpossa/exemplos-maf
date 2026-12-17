using Microsoft.Agents.AI.Workflows;

using QuintoAgenteWorkflow;

Func<IntentionResult, string> uppercaseFunc = intentResult =>
    intentResult.message.ToUpperInvariant();
var uppercase = uppercaseFunc.BindAsExecutor("UppercaseExecutor");

Func<IntentionResult, string> lowercaseFunc = intentionResult =>
    intentionResult.message.ToLowerInvariant();
var lowercase = lowercaseFunc.BindAsExecutor("LowercaseExecutor");

var intent = new IntentionExecutor(); 
var reverse = new ReverseTextExecutor();

var workflowBuilder = new WorkflowBuilder(intent);
workflowBuilder.AddEdge(intent, uppercase, (IntentionResult intentResult) => !intentResult.toLowercase);
workflowBuilder.AddEdge(intent, lowercase, (IntentionResult intentResult) => intentResult.toLowercase);
workflowBuilder.AddEdge(uppercase, reverse);
workflowBuilder.AddEdge(lowercase, reverse);
workflowBuilder.WithOutputFrom(reverse);

var workflow = workflowBuilder.Build();

Console.WriteLine("Input text:");
var input = Console.ReadLine() ?? string.Empty;

await using Run run = await InProcessExecution.RunAsync(workflow, input);

// IMPRIMIR NA TELA CADA EVENTO DO WORKFLOW
// foreach (WorkflowEvent evt in run.NewEvents)
// {
//     if (evt is ExecutorCompletedEvent executorComplete)
//     {
//         Console.WriteLine($"{executorComplete.ExecutorId}: {executorComplete.Data}");
//     }
// }


// PEGAR O ÚLTIMO EVENTO DE OUTPUT DO WORKFLOW
var result = run
    .NewEvents
    .OfType<WorkflowOutputEvent>()
    .LastOrDefault();

Console.WriteLine(result?.Data ?? string.Empty);    