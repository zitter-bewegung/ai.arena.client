using GameCleintTest.Models;
using System.Text.Json.Serialization;

namespace GameCleintTest;

public class SimplePlayer1
{
    public Task<UserAction> ActAsync(BattleState battleState)
    {
        var enemies = battleState.TeamA.Name == battleState.NextUnitInfo.TeamName ? battleState.TeamB : battleState.TeamA;
        var actor = battleState.NextUnitInfo.Unit;

        var closestUnit = enemies.AliveUnits
            .Select(u => new { Unit = u, Distance = DistanceCalculator.GetShortestDistanceValue(actor, u) })
            .OrderBy(x => x.Distance).Select(x => x.Unit).First();

        var canAttackWithoutMoving = DistanceCalculator.CanAttackWithoutMoving(actor, closestUnit);
        var canAttackWithMovement = DistanceCalculator.CanAttackWithMovement(actor, closestUnit);

        if(canAttackWithoutMoving && battleState.NextUnitInfo.AvailableAttackTarget.Contains(closestUnit.Name))
        {
            return Task.FromResult(UserAction.Attack(closestUnit.Name));
        }

        var availableTargetNames = battleState.NextUnitInfo.AvailableAttackTarget;
        var availableDestinations = battleState.NextUnitInfo.AvailableDestinations;

        if(availableTargetNames.Count > 0)
        {
            var unitToAttack = enemies.AliveUnits.Where(u => availableTargetNames.Contains(u.Name))
                .Select(u => new { Unit = u, Distance = DistanceCalculator.GetShortestDistanceValue(actor, u) })
                .OrderBy(x => x.Distance).Select(x => x.Unit).First();

            if(DistanceCalculator.CanAttackWithoutMoving(actor, unitToAttack))
            {
                return Task.FromResult(UserAction.Attack(unitToAttack.Name));
            }
            else
            {
                var copy = actor.DeepCopy();
                while(!DistanceCalculator.CanAttackWithoutMoving(copy, unitToAttack))
                {
                    var xDiff = unitToAttack.XPosition - copy.XPosition;
                    var yDiff = unitToAttack.YPosition - copy.YPosition;

                    if(Math.Abs(xDiff) > Math.Abs(yDiff))
                    {
                        var xProposed = copy.XPosition + Math.Sign(xDiff);
                        if(availableDestinations.Contains(NumberLetterConverter.GetDestination(xProposed, copy.YPosition)))
                        {
                            copy.XPosition = xProposed;
                            continue;
                        }
                    }

                    copy.YPosition += Math.Sign(yDiff);
                }

                return Task.FromResult(UserAction.Move(NumberLetterConverter.GetDestination(copy.XPosition, copy.YPosition)));
            }
        }
        else
        {
            var copy = actor.DeepCopy();

            var closestAvailableDestination = availableDestinations
                .Select(d =>
                {
                    NumberLetterConverter.TryParseDestination(d, out var dest);
                    copy.XPosition = dest.Item1;
                    copy.YPosition = dest.Item2;
                    return new { Destination = d, Distance = DistanceCalculator.GetShortestDistanceValue(copy, closestUnit) };
                })
                .OrderBy(x => x.Distance).Select(x => x.Destination).FirstOrDefault();

            if(closestAvailableDestination != null)
            {
                return Task.FromResult(UserAction.Move(closestAvailableDestination));
            }
        }
        
        return Task.FromResult(UserAction.Skip());
    }

    public Task ReportResultAsync(BattleResult result) => Task.CompletedTask;
}

public class BattleResult
{
    public string BattleId { get; set; }
    public string Winner { get; set; }
    public List<BattleAction> Actions { get; set; }
}

public class BattleAction
{
    public string UnitName { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public UnitType UnitType { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public BattleActionType ActionType { get; set; }
    public string? Target { get; set; }
    public int? Amount { get; set; }
    public string? Destination { get; set; }
}

public enum BattleActionType
{
    Appears,
    Moves,
    Attacks,
    LoosesHealth,
    Dies
}