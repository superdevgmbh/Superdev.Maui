using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Superdev.Maui.Utils.Threading;
using Xunit.Abstractions;

namespace Superdev.Maui.Tests.Utils
{
    public class SyncHelperTests
    {
        private readonly ITestOutputHelper testOutputHelper;

        public SyncHelperTests(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
        }

        [Fact]
        public void ShouldRunOnce_IsRunningFalse()
        {
            // Arrange
            var syncHelper = new SyncHelper();

            // Act
            var isRunning = syncHelper.IsRunning;

            // Assert
            isRunning.Should().BeFalse();
        }

        [Fact]
        public void ShouldRunOnce_IsRunningTrue()
        {
            // Arrange
            var isRunning = false;
            var syncHelper = new SyncHelper();

            // Act
            syncHelper.RunOnce(() =>
            {
                isRunning = syncHelper.IsRunning;
            });

            // Assert
            isRunning.Should().BeTrue();
        }

        [Fact]
        public void ShouldRunOnce_WithoutReturnValue()
        {
            // Arrange
            var counter = 0;
            var parallelThreads = 64;
            var syncHelper = new SyncHelper();
            using var ready = new CountdownEvent(parallelThreads);
            using var start = new ManualResetEventSlim(false);

            // Act - dedicated threads, so 64 blocked callers do not starve the thread pool of other tests.
            var threads = Enumerable.Range(1, parallelThreads)
                .Select(id => new Thread(() =>
                {
                    ready.Signal();
                    start.Wait();

                    syncHelper.RunOnce(() =>
                    {
                        Thread.Sleep(100);
                        var value = Interlocked.Increment(ref counter);
                        this.testOutputHelper.WriteLine($"Run #{id}: \t\tcounter={value}");
                    });
                }))
                .ToList();
            threads.ForEach(t => t.Start());
            ready.Wait();
            start.Set();
            threads.ForEach(t => t.Join());

            // Assert
            counter.Should().Be(1);
        }

        [Fact]
        public void ShouldRunOnce_WithReturnValue()
        {
            // Arrange
            var counter = 0;
            var parallelThreads = 64;
            var syncHelper = new SyncHelper();
            var results = new int[parallelThreads];
            using var ready = new CountdownEvent(parallelThreads);
            using var start = new ManualResetEventSlim(false);

            // Act - dedicated threads, so 64 blocked callers do not starve the thread pool of other tests.
            var threads = Enumerable.Range(0, parallelThreads)
                .Select(index => new Thread(() =>
                {
                    ready.Signal();
                    start.Wait();

                    results[index] = syncHelper.RunOnce(() =>
                    {
                        Thread.Sleep(100);
                        var value = Interlocked.Increment(ref counter);
                        this.testOutputHelper.WriteLine($"Run #{index + 1}: \t\tcounter={value}");
                        return value;
                    });
                }))
                .ToList();
            threads.ForEach(t => t.Start());
            ready.Wait();
            start.Set();
            threads.ForEach(t => t.Join());

            // Assert
            counter.Should().Be(1);
            results.Should().HaveCount(parallelThreads);
            results.Should().AllSatisfy(i => i.Should().Be(1));
        }

        [Fact]
        public async Task ShouldRunOnceAsync_WithoutReturnValue()
        {
            // Arrange
            var counter = 0;
            var calls = 64;
            var syncHelper = new SyncHelper();
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            // Act - every call is made while the first execution still waits for the release.
            var tasks = Enumerable.Range(1, calls)
                .Select(id => syncHelper.RunOnceAsync(async () =>
                {
                    await release.Task;
                    var value = Interlocked.Increment(ref counter);
                    this.testOutputHelper.WriteLine($"Run #{id}: \t\tcounter={value}");
                }))
                .ToList();
            release.SetResult();
            await Task.WhenAll(tasks);

            // Assert
            counter.Should().Be(1);
        }

        [Fact]
        public async Task ShouldRunOnceAsync_WithReturnValue()
        {
            // Arrange
            var counter = 0;
            var calls = 64;
            var syncHelper = new SyncHelper();
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            // Act - every call is made while the first execution still waits for the release.
            var tasks = Enumerable.Range(1, calls)
                .Select(id => syncHelper.RunOnceAsync(async () =>
                {
                    await release.Task;
                    var value = Interlocked.Increment(ref counter);
                    this.testOutputHelper.WriteLine($"Run #{id}: \t\tcounter={value}");
                    return value;
                }))
                .ToList();
            release.SetResult();
            var results = await Task.WhenAll(tasks);

            // Assert
            counter.Should().Be(1);
            results.Should().HaveCount(calls);
            results.Should().AllSatisfy(i => i.Should().Be(1));
        }
    }
}