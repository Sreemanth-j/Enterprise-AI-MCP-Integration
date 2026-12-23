namespace EnterpriseAiMcp;

/// <summary>
/// Transport-independent contracts for a narrowly scoped, read-only tool.
/// Adapt these contracts to the selected MCP SDK when wiring the protocol host.
/// </summary>
public sealed record ToolResult(bool Success, string? Value, string? Error);

public interface IWorkItemReader
{
    Task<string?> FindSummaryAsync(Guid workItemId, CancellationToken cancellationToken);
}

public sealed class WorkItemSummaryTool(IWorkItemReader reader)
{
    public async Task<ToolResult> ExecuteAsync(string? workItemId, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(workItemId, out var id))
            return new ToolResult(false, null, "A valid work item ID is required.");

        var summary = await reader.FindSummaryAsync(id, cancellationToken);
        return summary is null
            ? new ToolResult(false, null, "Work item was not found.")
            : new ToolResult(true, summary, null);
    }
}
