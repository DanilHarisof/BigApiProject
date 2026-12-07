using Core.Classes;
using Core.Events;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class GamificationEngine
    {
        private IPlayerRepository repository;
        private XpCalculator xpCalculator;
        private IAchievementEvaluator evaluator;

        public GamificationEngine(IPlayerRepository repository, XpCalculator xpCalculator, IAchievementEvaluator evaluator)
        {
            this.repository = repository;
            this.xpCalculator = xpCalculator;
            this.evaluator = evaluator;
            xpCalculator.ActionLevelUp += OnLevelUp;
            evaluator.AchievementUnlockedAction += OnAchievementUnlockedAction;
        }

        public PlayerProfile RegisterPlayer(string nickname)
        {
            var newPlayer = new PlayerProfile
            {
                Id = Guid.NewGuid(),
                NickName = nickname,
                CreatedAt = DateTime.Now
            };
            repository.Add(newPlayer);
            evaluator.Evaluate(newPlayer, null);
            return newPlayer;
        }

        public List<AchievementDefinition> GrantXp(Guid playerId, double amount, XPSources source)
        {
            var person = repository.GetById(playerId);
            if (person != null)
            {
                var transaction = xpCalculator.AddXp(person, amount, source);
                repository.Add(transaction);

                var listUnlocked = evaluator.Evaluate(person, new XpGained() { Player = person, XPSources = source, GainedXP = amount });
                return listUnlocked;
            }
            else throw new ArgumentException("Игрок не найден");
        }

        public void OnLevelUp(LevelUp levelUp)
        {
            evaluator.Evaluate(levelUp.Player, levelUp);
        }

        private void OnAchievementUnlockedAction(AchievementUnlocked obj)
        {
            GrantXp(obj.Player.Id, obj.XPGive, XPSources.achievement);
        }

        public PlayerProfile GetProfile(Guid playerId)
        {
            var player = repository.GetById(playerId);
            if (player != null)
                return player;
            else
                throw new ArgumentException("Не существует");
        }

        public List<PlayerProfile> GetLeaderboard(int amount)
        {
            return repository.GetLeaderboard(amount);
        }
    }
}
