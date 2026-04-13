using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Itmo.ObjectOrientedProgramming.Lab3.VO;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class ModificatorsModuleTests
{
    public class MagicShieldModifierTests
    {
        [Fact]
        public void TryTakeDamage_ShouldBlockFirstDamageOnly_WhenTakingMultipleHits()
        {
            // Arrange
            IEntity creature = Substitute.For<IEntity>();
            creature.Health.Returns(new Health(10));
            var shielded = new MagicShieldModifier(creature);

            // Act
            shielded.TakeDamage(new Attack(5)); // Блокируется
            shielded.TakeDamage(new Attack(3)); // Проходит

            // Assert
            creature.Received(1).TakeDamage(new Attack(3));
            creature.DidNotReceive().TakeDamage(new Attack(5));
        }

        [Fact]
        public void TryTakeDamage_ShouldPassDamage_WhenShieldIsCanceledBeforeAttack()
        {
            // Arrange
            var baseCreature = new BattleAnalyst();
            var shielded = new MagicShieldModifier(baseCreature);
            shielded.TakeDamage(new Attack(1)); // Снимаем щит

            // Act
            shielded.TakeDamage(new Attack(2));

            // Assert
            Assert.Equal(2, shielded.Health.Value); // Щит не сработал
        }
    }

    public class AttackMasteryModifierTests
    {
        [Fact]
        public void TryPerformAttack_ShouldAttackTwice_WhenTargetSurvivesFirstHit()
        {
            // Arrange
            IEntity creature = Substitute.For<IEntity>();
            creature.Attack.Returns(new Attack(3));
            creature.Health.Returns(new Health(10));
            var mastery = new AttackMasteryModifier(creature);
            IEntity target = Substitute.For<IEntity>();
            target.Health.Returns(new Health(10), new Health(7));
            target.IsAlive.Returns(true, false);

            // Act
            mastery.AttackEntity(target);

            // Assert
            creature.Received(2).AttackEntity(target);
        }

        [Fact]
        public void TryPerformAttack_ShouldAttackOnce_WhenTargetDiesFromFirstHit()
        {
            // Arrange
            IEntity creature = Substitute.For<IEntity>();
            creature.Attack.Returns(new Attack(10));
            creature.Health.Returns(new Health(10));
            var mastery = new AttackMasteryModifier(creature);
            IEntity target = Substitute.For<IEntity>();
            target.Health.Returns(new Health(5), new Health(0));

            // Act
            mastery.AttackEntity(target);

            // Assert
            creature.Received(1).AttackEntity(target);
        }
    }

    public class ModifierStackingTests
    {
        [Fact]
        public void TryTakeDamage_ShouldBlockMultipleHits_WhenMultipleShieldsAreStacked()
        {
            // Arrange
            var creature = new BattleAnalyst();
            var doubleShielded = new MagicShieldModifier(new MagicShieldModifier(creature));

            // Act
            doubleShielded.TakeDamage(new Attack(2));
            doubleShielded.TakeDamage(new Attack(2));
            doubleShielded.TakeDamage(new Attack(2));

            // Assert
            Assert.Equal(2, doubleShielded.Health.Value); // Заблокировано 2 атаки
        }

        [Fact]
        public void TryUseShieldAndMastery_ShouldWorkTogether_WhenModifiersAreCombined()
        {
            // Arrange
            var creature = new BattleAnalyst();
            var modified = new AttackMasteryModifier(new MagicShieldModifier(creature));
            var target = new AngryFighter();

            // Act
            modified.TakeDamage(new Attack(5));
            modified.AttackEntity(target);

            // Assert
            Assert.Equal(4, modified.Health.Value);
            Assert.Equal(0, target.Health.Value); // 6 - 4 - 4
        }
    }

    public class ModifierApplicatorTests
    {
        [Fact]
        public void TryApplyModifier_ShouldApplyMagicShield_WhenUsingMagicShieldApplicator()
        {
            // Arrange
            var creature = new BattleAnalyst();
            var applicator = new MagicShieldApplicator();

            // Act
            IEntity result = applicator.Apply(creature);

            // Assert
            Assert.IsType<MagicShieldModifier>(result);
        }

        [Fact]
        public void TryApplyModifier_ShouldApplyAttackMastery_WhenUsingAttackMasteryApplicator()
        {
            // Arrange
            var creature = new BattleAnalyst();
            var applicator = new AttackMasteryApplicator();

            // Act
            IEntity result = applicator.Apply(creature);

            // Assert
            Assert.IsType<AttackMasteryModifier>(result);
        }
    }
}