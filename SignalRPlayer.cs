using GameCleintTest.Models;
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GameCleintTest;

internal class SignalRPlayer
{
    private readonly string _battleId;
    private readonly SimplePlayer1 _simplePlayer1;

    public SignalRPlayer(string battleId)
    {
        _battleId = battleId;
        _simplePlayer1 = new SimplePlayer1();
    }

    public async Task PlayAsync()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7065/play") 
            .WithServerTimeout(TimeSpan.FromHours(1))
            //.WithAutomaticReconnect()
            .Build();

        connection.On<bool>("Joined", wasSuccessful =>
        {
            Console.WriteLine($"Joined battle: {wasSuccessful}");
        });

        connection.On("PendingMovement", async (BattleState battleState) =>
        {
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine($"Next Unit: {JsonSerializer.Serialize(battleState.NextUnitInfo)}");

            var action = await _simplePlayer1.ActAsync(battleState);
            

            Console.WriteLine($"Action: {action}");
            await connection.InvokeAsync("Act", action);
        });

        connection.On("GameEnd", async (BattleResult battleResult) =>
        {
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine("------------------RESULT---------------------------------------");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine($"Winner: {JsonSerializer.Serialize(battleResult.Winner)}");
            Console.WriteLine($"Number of actions: {battleResult.Actions.Count}");
        }
        );

        await connection.StartAsync();
        Console.WriteLine("Connected to SignalR hub.");

        await connection.InvokeAsync("Join", _battleId);

    }
}
