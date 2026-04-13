using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Battle
{
    private const int MaxTurns = 50;

    public BattleExecuteResult Execute(PlayerBoard player1Board, PlayerBoard player2Board)
    {
        PlayerBoard board1 = player1Board.CloneForBattle();
        PlayerBoard board2 = player2Board.CloneForBattle();

        int turnCount = 0;
        bool isPlayer1Turn = true;

        while (turnCount < MaxTurns)
        {
            PlayerBoard attackingBoard = isPlayer1Turn ? board1 : board2;
            PlayerBoard defendingBoard = isPlayer1Turn ? board2 : board1;

            IEntity? attacker = attackingBoard.TryGetAttackingEntity();
            IEntity? defender = defendingBoard.TryGetDefendingEntity();

            if (attacker != null && defender != null)
            {
                attacker.AttackEntity(defender);
            }
            else if (attacker != null && defender == null)
            {
                return isPlayer1Turn ? new BattleExecuteResult.PlayerWins(player1Board) : new BattleExecuteResult.PlayerWins(player2Board);
            }
            else if (attacker == null && defender == null)
            {
                return new BattleExecuteResult.Draw();
            }
            else if (!attackingBoard.HasAttackingCreatures() && !defendingBoard.HasAttackingCreatures())
            {
                return new BattleExecuteResult.Draw();
            }

            if (!board1.HasAliveCreatures() && !board2.HasAliveCreatures())
                return new BattleExecuteResult.Draw();

            if (!board1.HasAliveCreatures())
                return new BattleExecuteResult.PlayerWins(player2Board);

            if (!board2.HasAliveCreatures())
                return new BattleExecuteResult.PlayerWins(player1Board);

            isPlayer1Turn = !isPlayer1Turn;
            turnCount++;
        }

        return new BattleExecuteResult.Draw();
    }
}