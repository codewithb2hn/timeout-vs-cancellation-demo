using System.Threading;

static async Task WorkAsync(CancellationToken token)
{
    try
    {
        await Task.Delay(900, token);
        Console.WriteLine("work: finished");
    }
    catch (OperationCanceledException) when (token.IsCancellationRequested)
    {
        Console.WriteLine("work: cancelled");
        throw;
    }
}

Console.WriteLine("WaitAsync");
var work = WorkAsync(CancellationToken.None);
try { await work.WaitAsync(TimeSpan.FromMilliseconds(250)); }
catch (TimeoutException) { Console.WriteLine("caller: timed out"); }
await work;

Console.WriteLine("CancelAfter + token");
using var cts = new CancellationTokenSource();
cts.CancelAfter(250);
try { await WorkAsync(cts.Token); }
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    Console.WriteLine("caller: saw cancellation");
}
