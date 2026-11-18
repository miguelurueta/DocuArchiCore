using Xunit;

public class WorkerBrokerOwnershipTests
{
    private const string Run = "ddf355ba4782476f82d46439cbcfad12";

    [Fact]
    public void CleanupRequiresExactOwnedQueueAndMetadata()
    {
        var name = "scrum246-worker-" + Run;
        Assert.True(Scrum246WorkerBrokerChecks.OwnsQueue(name, name, "SCRUM246/" + Run, Run));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsQueue("production", name, "SCRUM246/" + Run, Run));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsQueue(name, name, "foreign", Run));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsQueue(name, name, "SCRUM246/" + Run, "invalid"));
    }

    [Fact]
    public void CleanupRejectsForeignOrUnattemptedMessages()
    {
        var id = Run + "-success";
        var attempted = new HashSet<string> { id };
        Assert.True(Scrum246WorkerBrokerChecks.OwnsMessage(id, Run, Run, attempted));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsMessage(id, "foreign", Run, attempted));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsMessage(Run + "-unknown", Run, Run, attempted));
        Assert.False(Scrum246WorkerBrokerChecks.OwnsMessage("foreign", Run, Run, new HashSet<string> { "foreign" }));
    }
}
