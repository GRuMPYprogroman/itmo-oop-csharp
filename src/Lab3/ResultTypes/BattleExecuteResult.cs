namespace Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

public abstract record BattleExecuteResult
{
    private BattleExecuteResult() { }

    public sealed record PlayerWins(PlayerBoard Player) : BattleExecuteResult;

    public sealed record Draw : BattleExecuteResult;
}