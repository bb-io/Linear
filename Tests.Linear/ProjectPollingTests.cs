using Apps.Linear.Events;
using Apps.Linear.Events.Models;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Tests.Linear;

[TestClass]
public class ProjectPollingTests
{
    [TestMethod]
    public async Task CompletionCycles_FireOncePerTransitionAndResetMemory()
    {
        var polling = new TestPolling();
        var first = await polling.Poll(null, existing: true, blocking: false);
        Assert.IsTrue(first.FlyBird);
        Assert.AreEqual("project", first.Result!.ProjectId);
        Assert.IsTrue(first.Memory!.WasComplete);

        var unchanged = await polling.Poll(first.Memory, existing: true, blocking: false);
        Assert.IsFalse(unchanged.FlyBird);
        Assert.IsNull(unchanged.Result);
        Assert.IsTrue(unchanged.Memory!.WasComplete);

        var incomplete = await polling.Poll(unchanged.Memory, existing: true, blocking: true);
        Assert.IsFalse(incomplete.FlyBird);
        Assert.IsNull(incomplete.Result);
        Assert.IsFalse(incomplete.Memory!.WasComplete);

        var completeAgain = await polling.Poll(incomplete.Memory, existing: true, blocking: false);
        Assert.IsTrue(completeAgain.FlyBird);
        Assert.IsTrue(completeAgain.Memory!.WasComplete);
    }

    [TestMethod]
    public async Task EmptyProject_DoesNotFire_AndCanBecomeComplete()
    {
        var polling = new TestPolling();
        var empty = await polling.Poll(null, existing: false, blocking: false);
        Assert.IsFalse(empty.FlyBird);
        Assert.IsFalse(empty.Memory!.WasComplete);
        Assert.IsNull(empty.Result);
        Assert.IsTrue((await polling.Poll(empty.Memory, existing: true, blocking: false)).FlyBird);
    }

    [TestMethod]
    public async Task FailedPoll_DoesNotChangePreviousMemory()
    {
        var polling = new TestPolling();
        var memory = new ProjectIssueStatusMemory { WasComplete = true };
        polling.Fail = true;
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => polling.Poll(memory, true, true));
        Assert.IsTrue(memory.WasComplete);
        polling.Fail = false;
        Assert.IsFalse((await polling.Poll(memory, true, false)).FlyBird);
    }

    [TestMethod]
    public async Task SeparateCheckpoints_CompleteIndependently()
    {
        var polling = new TestPolling();
        var first = await polling.Poll(null, true, false);
        var second = await polling.Poll(null, true, false);
        Assert.IsTrue(first.FlyBird);
        Assert.IsTrue(second.FlyBird);
        Assert.IsFalse((await polling.Poll(first.Memory, true, false)).FlyBird);
    }

    private sealed class TestPolling() : ProjectPollingList(new InvocationContext
    {
        AuthenticationCredentialsProviders = [new AuthenticationCredentialsProvider("api_key", "test")]
    })
    {
        private ProjectIssueStatusCheckDto check = null!;
        public bool Fail { get; set; }

        public Task<PollingEventResponse<ProjectIssueStatusMemory, ProjectIssueStatusResult>> Poll(
            ProjectIssueStatusMemory? memory, bool existing, bool blocking)
        {
            check = new ProjectIssueStatusCheckDto
            {
                ExistingIssues = new() { Nodes = existing ? [new()] : [] },
                BlockingIssues = new() { Nodes = blocking ? [new()] : [] }
            };
            return OnAllIssuesReachStatuses(new() { Memory = memory! },
                new ProjectIdentifier { ProjectId = "project" }, new ProjectIssueStatusInput { StatusIds = ["done"] });
        }

        protected override Task<ProjectIssueStatusCheckDto> CheckProjectIssueStatuses(string projectId, List<string> statusIds) =>
            Fail ? Task.FromException<ProjectIssueStatusCheckDto>(new InvalidOperationException("API failure")) : Task.FromResult(check);
    }
}
