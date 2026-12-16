# Timeout vs Cancellation in C#

[Watch the Short](https://youtube.com/shorts/IrT90poakzc)

Two ways to deal with a slow task, with different results:

- **`WaitAsync`** limits how long the caller waits. The original operation has no cancellation token to observe, so it can still finish.
- **`CancelAfter` + a token** requests cancellation. The operation stops here because `Task.Delay` observes the token. Cancellation is cooperative, not a forced stop.

Both cases use a 250 ms limit and a simulated 900 ms operation.

## Run it

With the .NET 10 SDK installed, run this from the repository root:

```sh
dotnet run --project TimeoutDemo.csproj
```

Expected output:

```text
WaitAsync
caller: timed out
work: finished
CancelAfter + token
work: cancelled
caller: saw cancellation
```
