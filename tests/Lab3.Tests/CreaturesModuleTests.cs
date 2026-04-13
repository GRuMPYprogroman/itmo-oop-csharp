using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class CreaturesModuleTests
{
    public class BattleAnalystTests
    {
        [Fact]
        public void TryPerformAttack_ShouldIncreaseAttackByTwo_WhenAttackerIsAnalyst()
        {
            // Arrange
            var analyst = new BattleAnalyst();
            IEntity target = Substitute.For<IEntity>();

            target.Health.Returns(new Health(10));

            // Act
            analyst.AttackEntity(target);

            // Assert
            Assert.Equal(4, analyst.Attack.Value);
            target.Received(1).TakeDamage(analyst.Attack);
        }

        [Fact]
        public void TryClone_ShouldCreateIndependentCopy_WhenOriginalIsModifiedAfterCloning()
        {
            // Arrange
            var original = new BattleAnalyst();
            original.ModifyStats(new Attack(5), new Health(5));

            IEntity clone = original.Clone();

            // Act
            original.ModifyStats(new Attack(10), new Health(10));

            // Assert
            Assert.NotEqual(original.Attack, clone.Attack);
        }
    }

    public class AngryFighterTests
    {
        [Fact]
        public void TryTakeDamage_ShouldDoubleAttack_WhenDamageIsNonLethal()
        {
            // Arrange
            var fighter = new AngryFighter();

            // Act
            fighter.TakeDamage(new Attack(2));

            // Assert
            Assert.Equal(2, fighter.Attack.Value);
            Assert.Equal(4, fighter.Health.Value);
        }

        [Fact]
        public void TryTakeDamage_ShouldNotDoubleAttack_WhenDamageIsLethal()
        {
            // Arrange
            var fighter = new AngryFighter();

            // Act
            fighter.TakeDamage(new Attack(10));

            // Assert
            Assert.Equal(1, fighter.Attack.Value);
            Assert.True(fighter.Health.Value <= 0);
        }
    }

    public class ChestMimicTests
    {
        [Fact]
        public void TryPerformAttack_ShouldCopyMaxStats_WhenTargetAttackedByMimic()
        {
            // Arrange
            var mimic = new ChestMimic();
            IEntity target = Substitute.For<IEntity>();
            target.Attack.Returns(new Attack(5));
            target.Health.Returns(new Health(10));

            // Act
            mimic.AttackEntity(target);

            // Assert
            Assert.Equal(5, mimic.Attack.Value);
            Assert.Equal(10, mimic.Health.Value);
            target.Received(1).TakeDamage(new Attack(5));
        }
    }

    public class ImmortalHorrorTests
    {
        [Fact]
        public void TryTakeDamage_ShouldRebirthOnceOnly_WhenTakingLethalDamageTwice()
        {
            // Arrange
            var horror = new ImmortalHorror();

            // Act
            horror.TakeDamage(new Attack(10)); // Первая смерть

            // Assert
            Assert.Equal(1, horror.Health.Value);

            // Act
            horror.TakeDamage(new Attack(10)); // Вторая смерть

            // Assert
            Assert.True(horror.Health.Value <= 0);
        }
    }
}