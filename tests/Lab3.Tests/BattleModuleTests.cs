using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab3.VO;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class BattleModuleTests
{
    [Fact]
    public void TryExecuteBattle_ShouldDeclarePlayer1Winner_WhenPlayer2HasNoCreatures()
    {
        var battle = new Battle();
        var player1 = new PlayerBoard();
        var player2 = new PlayerBoard();

        player1.TryAddEntity(new BattleAnalyst());

        BattleExecuteResult result = battle.Execute(player1, player2);

        Assert.IsType<BattleExecuteResult.PlayerWins>(result);
        Assert.Equal(player1, (result as BattleExecuteResult.PlayerWins)?.Player);
    }

    [Fact]
    public void TryExecuteBattle_ShouldDeclareDraw_WhenNoAttackersOnBothSides()
    {
        var battle = new Battle();
        var player1 = new PlayerBoard();
        var player2 = new PlayerBoard();

        var creature1 = new BattleAnalyst();
        creature1.SetStats(new Attack(0), creature1.Health);
        player1.TryAddEntity(creature1);

        var creature2 = new AngryFighter();
        creature2.SetStats(new Attack(0), creature2.Health);
        player2.TryAddEntity(creature2);

        BattleExecuteResult result = battle.Execute(player1, player2);

        Assert.IsType<BattleExecuteResult.Draw>(result);
    }

    [Fact]
    public void TryExecuteBattle_ShouldNotModifyOriginalBoards_WhenBattleIsExecuted()
    {
        var battle = new Battle();
        var player1 = new PlayerBoard();
        var player2 = new PlayerBoard();

        player1.TryAddEntity(new BattleAnalyst());
        player2.TryAddEntity(new AngryFighter());

        Health originalHealth1 = player1.Creatures[0].Health;
        Health originalHealth2 = player2.Creatures[0].Health;

        battle.Execute(player1, player2);

        Assert.Equal(originalHealth1, player1.Creatures[0].Health);
        Assert.Equal(originalHealth2, player2.Creatures[0].Health);
    }
}