using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using SignalR_Demo.CoreLib;

namespace SignalR_Demo.Server;

public class TestHub : Hub
{
    public async Task Send(string message) =>
        await Clients.Others.SendAsync(MethodNames.Test, $"Message: {message}");
}