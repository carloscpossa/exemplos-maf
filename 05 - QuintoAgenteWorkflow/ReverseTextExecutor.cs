using Microsoft.Agents.AI.Workflows;

namespace QuintoAgenteWorkflow;

public class ReverseTextExecutor(string id = "ReverseExecutor") : Executor<string, string>(id)
{
    public override ValueTask<string> HandleAsync(string message, IWorkflowContext context,
        CancellationToken cancellationToken = new CancellationToken())
    {
        return ValueTask.FromResult(string.Concat(message.Reverse()));
    }
}