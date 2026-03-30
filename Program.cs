using System;
using System.Threading.Tasks;
using GameCleintTest;
using Microsoft.AspNetCore.SignalR.Client;

public class Program
{
    public static async Task Main()
    {
        //await TestPvBAsync();
        await TestPvPAsync();

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    private static async Task TestPvBAsync()
    {
        var player = new SignalRPlayer("e40e523f-9ce4-4098-a4e0-27634a94ac1e");
        await player.PlayAsync();
    }

    private static async Task TestPvPAsync()
    {
        var inviteId = "009e8901-93c6-4dd6-951f-83ff5d90d86e";

        var playerA = new SignalRPlayer(inviteId);
        var playerB = new SignalRPlayer(inviteId);

        await Task.WhenAll(playerA.PlayAsync(), playerB.PlayAsync());   
    }
}