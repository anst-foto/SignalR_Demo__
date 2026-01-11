using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using SignalR_Demo.CoreLib;

var hubBuilder = new HubConnectionBuilder();
var hubConnection = hubBuilder
    .WithUrl("http://localhost:5050/test")
    .Build();
await hubConnection.StartAsync();
hubConnection.On<string>(MethodNames.Test, (message) => Console.WriteLine(message));

while (true)
{
    Console.Write("> ");
    var message = Console.ReadLine();
    await hubConnection.InvokeAsync(MethodNames.Send, message);
    await Task.Delay(1000);
    
    if (message == "exit") break;
}

await hubConnection.StopAsync();