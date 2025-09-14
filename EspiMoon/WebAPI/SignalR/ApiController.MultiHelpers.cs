
using Microsoft.AspNetCore.SignalR.Client;

namespace EspiMoon.WebAPI.SignalR;

public partial class ApiController
{
    private async Task BroadcastAsync(Func<HubConnection, Task> action)
    {
        foreach (var hub in _mareHubs)
        {
            try { await action(hub).ConfigureAwait(false); } catch { /* ignore per-server errors */ }
        }
    }

    private async Task<T?> InvokeFirstAsync<T>(Func<HubConnection, Task<T?>> inv) where T : class
    {
        foreach (var hub in _mareHubs)
        {
            try
            {
                var res = await inv(hub).ConfigureAwait(false);
                if (res != null) return res;
            }
            catch { }
        }
        return default;
    }

    private async Task<bool> InvokeAnyBoolAsync(Func<HubConnection, Task<bool>> inv)
    {
        var any = false;
        foreach (var hub in _mareHubs)
        {
            try { any |= await inv(hub).ConfigureAwait(false); } catch { }
        }
        return any;
    }

    private async Task<int> InvokeSumAsync(Func<HubConnection, Task<int>> inv)
    {
        int sum = 0;
        foreach (var hub in _mareHubs)
        {
            try { sum += await inv(hub).ConfigureAwait(false); } catch { }
        }
        return sum;
    }

    private async Task<List<T>> InvokeConcatAsync<T>(Func<HubConnection, Task<List<T>>> inv)
    {
        var all = new List<T>();
        foreach (var hub in _mareHubs)
        {
            try
            {
                var res = await inv(hub).ConfigureAwait(false);
                if (res != null) all.AddRange(res);
            }
            catch { }
        }
        return all;
    }

    private void ForEachHub(Action<HubConnection> act)
    {
        foreach (var hub in _mareHubs)
        {
            try { act(hub); } catch { }
        }
    }
}
