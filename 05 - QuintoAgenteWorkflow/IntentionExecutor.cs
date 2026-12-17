using Microsoft.Agents.AI.Workflows;

namespace QuintoAgenteWorkflow;

public record IntentionResult(bool toLowercase, string message); 


public class IntentionExecutor() : Executor<string, IntentionResult>("IntentionExecutor")
{
    public override ValueTask<IntentionResult> HandleAsync(string message, IWorkflowContext context,
        CancellationToken cancellationToken = new CancellationToken())
    {
        return ValueTask.FromResult(new IntentionResult(
            message.Contains("lower", StringComparison.InvariantCultureIgnoreCase),
            message
        ));
    }
}