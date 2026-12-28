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
        public async Task ShouldRunOnce_WithAnotherResultType_RunsAfterTheCurrentExecution()
        {
            // Arrange
            var syncHelper = new SyncHelper();
            var firstStarted = new ManualResetEventSlim();
            var releaseFirst = new ManualResetEventSlim();

            var (_, first) = StartThread(() => syncHelper.RunOnce(() =>
            {
                firstStarted.Set();
                releaseFirst.Wait();
                return 42;
            }));
            firstStarted.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue("the running execution has to be in place first");

            // Act - the second execution has another result type, so it cannot take over the result of the first one.
            var (secondThread, second) = StartThread(() => syncHelper.RunOnce(() => "text"));
            WaitUntilBlocked(secondThread);
            releaseFirst.Set();

            // Assert
            (await first).Should().Be(42);
            (await second).Should().Be("text", "it ran on its own once the first execution finished, instead of failing with an invalid cast");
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

        [Fact]
        public async Task RunOnce_CalledFromItsOwnFunction_Throws()
        {
            // Arrange
            var syncHelper = new SyncHelper();

            // Act
            Func<Task> act = () => Task.Run(() => syncHelper.RunOnce(() => syncHelper.RunOnce(() => 1)))
                .WaitAsync(TimeSpan.FromSeconds(5));

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>("the inner call would wait for the execution it runs in");
        }

        [Fact]
        public async Task RunOnce_CalledFromRunningAction_Throws()
        {
            // Arrange
            var syncHelper = new SyncHelper();
            Exception? caught = null;

            // Act
            await Task.Run(() => syncHelper.RunOnce(() =>
                {
                    caught = Record.Exception(() => syncHelper.RunOnce(() => 1));
                }))
                .WaitAsync(TimeSpan.FromSeconds(5));

            // Assert
            caught.Should().BeOfType<InvalidOperationException>();
        }

        [Fact]
        public async Task RunOnceAsync_CalledFromItsOwnTask_Throws()
        {
            // Arrange
            var syncHelper = new SyncHelper();

            // Act
            Func<Task> act = () => syncHelper.RunOnceAsync(async () =>
                {
                    await Task.Yield();
                    return await syncHelper.RunOnceAsync(() => Task.FromResult(1));
                })
                .WaitAsync(TimeSpan.FromSeconds(5));

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>("the inner call would wait for the execution it runs in");
        }

        [Fact]
        public async Task RunOnce_JoiningAsyncExecutionOnThreadWithSynchronizationContext_Throws()
        {
            // Arrange
            var syncHelper = new SyncHelper();
            var release = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var running = syncHelper.RunOnceAsync(() => release.Task);
            Exception? caught = null;
            var uiThread = new Thread(() =>
            {
                SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
                caught = Record.Exception(() => syncHelper.RunOnce(() => 2));
            });

            // Act
            uiThread.Start();
            var finished = uiThread.Join(TimeSpan.FromSeconds(5));
            release.SetResult(1);
            await running;

            // Assert
            finished.Should().BeTrue("the call must not block the thread");
            caught.Should().BeOfType<InvalidOperationException>();
        }

        [Fact]
        public async Task RunOnce_JoiningAsyncExecutionWithoutSynchronizationContext_ReturnsItsResult()
        {
            // Arrange
            var syncHelper = new SyncHelper();
            var release = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var running = syncHelper.RunOnceAsync(() => release.Task);

            // Act
            var (joiningThread, joined) = StartThread(() => syncHelper.RunOnce(() => 2));
            WaitUntilBlocked(joiningThread);
            release.SetResult(1);

            // Assert
            (await joined.WaitAsync(TimeSpan.FromSeconds(5))).Should().Be(1, "a thread without a synchronization context may wait for the result");
            (await running).Should().Be(1);
        }

        [Fact]
        public async Task RunOnce_FromWorkStartedInsideAnEndedExecution_JoinsTheRunningOne()
        {
            // Arrange
            var syncHelper = new SyncHelper();

            // The captured context carries the first execution as the one its work runs inside.
            ExecutionContext? endedExecutionContext = null;
            syncHelper.RunOnce(() =>
            {
                endedExecutionContext = ExecutionContext.Capture();
                return 0;
            });

            using var secondStarted = new ManualResetEventSlim();
            using var releaseSecond = new ManualResetEventSlim();
            var (_, second) = StartThread(() => syncHelper.RunOnce(() =>
            {
                secondStarted.Set();
                releaseSecond.Wait();
                return 5;
            }));
            secondStarted.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue("the running execution has to be in place first");

            // Act
            var (laterThread, laterCall) = StartThread(() =>
            {
                var result = 0;
                ExecutionContext.Run(endedExecutionContext!, _ => result = syncHelper.RunOnce(() => 7), null);
                return result;
            });
            WaitUntilBlocked(laterThread);
            releaseSecond.Set();

            // Assert
            (await laterCall.WaitAsync(TimeSpan.FromSeconds(5))).Should().Be(5, "the execution it was started from has ended, so it joins the running one");
            (await second).Should().Be(5);
        }

        /// <summary>
        /// Runs <paramref name="function"/> on a dedicated thread, so a test can tell when it blocks.
        /// </summary>
        private static (Thread Thread, Task<T> Result) StartThread<T>(Func<T> function)
        {
            var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            var thread = new Thread(() =>
            {
                try
                {
                    result.SetResult(function());
                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }
            })
            {
                IsBackground = true
            };
            thread.Start();
            return (thread, result.Task);
        }

        /// <summary>
        /// Waits until <paramref name="thread"/> blocks, i.e. until it waits for the running execution.
        /// A fixed delay instead is too short on a busy build agent, where the call then starts its own execution.
        /// </summary>
        private static void WaitUntilBlocked(Thread thread)
        {
            var isBlocked = SpinWait.SpinUntil(
                () => (thread.ThreadState & System.Threading.ThreadState.WaitSleepJoin) != 0,
                TimeSpan.FromSeconds(5));

            isBlocked.Should().BeTrue("the call has to wait for the running execution");
        }
    }
}