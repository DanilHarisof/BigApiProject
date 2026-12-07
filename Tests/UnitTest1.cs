using Core;
using Core.Classes;
using Core.Events;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;
using System;
using System.Collections.Generic;
using Xunit;

namespace Tests
{
    public class SimpleTests
    {
        // 1. Формула: уровень 1 при 0 XP
        [Fact]
        public void GetXpForLevel_Level1_Returns0()
        {
            var service = new LevelService();
            Assert.Equal(0, service.GetXpForLevel(1));
        }

        // 2. Формула: уровень 2 при 100 XP
        [Fact]
        public void GetXpForLevel_Level2_Returns100()
        {
            var service = new LevelService();
            Assert.Equal(100, service.GetXpForLevel(2));
        }

        // 3. Уровень для 0 XP = 1
        [Fact]
        public void GetLevelForXp_ZeroXp_ReturnsLevel1()
        {
            var service = new LevelService();
            Assert.Equal(1, service.GetLevelForXp(0));
        }

        // 4. Уровень для 150 XP = 2
        [Fact]
        public void GetLevelForXp_150Xp_ReturnsLevel2()
        {
            var service = new LevelService();
            Assert.Equal(2, service.GetLevelForXp(150));
        }

        // 5. Пустой никнейм вызывает исключение
        [Fact]
        public void PlayerProfile_EmptyNickName_Throws()
        {
            var player = new PlayerProfile();
            Assert.Throws<ArgumentException>(() => player.NickName = "");
        }

        // 6. Отрицательный опыт вызывает исключение
        [Fact]
        public void PlayerProfile_NegativeXp_Throws()
        {
            var player = new PlayerProfile();
            Assert.Throws<ArgumentException>(() => player.TotalXP = -5);
        }

        // 7. Начисление опыта увеличивает TotalXP
        [Fact]
        public void AddXp_IncreasesTotalXp()
        {
            var calc = new XpCalculator();
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            calc.AddXp(player, 50, XPSources.lesson);
            Assert.Equal(50, player.TotalXP);
        }

        // 8. Начисление опыта возвращает транзакцию с правильной суммой
        [Fact]
        public void AddXp_ReturnsTransactionWithCorrectAmount()
        {
            var calc = new XpCalculator();
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            var transaction = calc.AddXp(player, 30, XPSources.purchase);
            Assert.Equal(30, transaction.Amount);
        }

        // 9. При начислении 150 XP игрок поднимается до 2 уровня
        [Fact]
        public void AddXp_150Xp_LevelsUpTo2()
        {
            var calc = new XpCalculator();
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            calc.AddXp(player, 150, XPSources.lesson);
            Assert.Equal(2, player.Level);
        }

        // 10. Достижение за регистрацию открывается при Evaluate
        [Fact]
        public void AchievementEvaluator_Registration_Unlocks()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 1, RuleType = RuleTypes.Registration, RuleParam = "0", XpReward = 10 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };

            evaluator.Evaluate(player, null);

            var record = player.Achievements.Find(a => a.AchievementId == 1);
            Assert.NotNull(record?.UnlockedAt);
        }

        // 11. Достижение за 100 XP открывается при достижении порога
        [Fact]
        public void AchievementEvaluator_TotalXp_UnlocksAtThreshold()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 2, RuleType = RuleTypes.TotalXp, RuleParam = "100", XpReward = 20 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 100, Level = 1 };
            var xpEvent = new XpGained { Player = player, GainedXP = 100, XPSources = XPSources.lesson };

            evaluator.Evaluate(player, xpEvent);

            var record = player.Achievements.Find(a => a.AchievementId == 2);
            Assert.NotNull(record?.UnlockedAt);
        }

        // 12. Повторная проверка не выдаёт достижение дважды
        [Fact]
        public void AchievementEvaluator_DoesNotUnlockTwice()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 2, RuleType = RuleTypes.TotalXp, RuleParam = "100", XpReward = 20 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 100, Level = 1 };
            var xpEvent = new XpGained { Player = player, GainedXP = 100, XPSources = XPSources.lesson };

            evaluator.Evaluate(player, xpEvent);
            var firstUnlock = player.Achievements.Find(a => a.AchievementId == 2)?.UnlockedAt;

            evaluator.Evaluate(player, xpEvent);
            var secondUnlock = player.Achievements.Find(a => a.AchievementId == 2)?.UnlockedAt;

            Assert.Equal(firstUnlock, secondUnlock);
        }

       
    }
}