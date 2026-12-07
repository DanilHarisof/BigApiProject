using Core.Classes;
using Core.Events;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;
using Core.WorkWithMemory;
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

        private List<AchievementDefinition>? unlockedSerie = null;
        public GamificationEngine(IPlayerRepository repository, XpCalculator xpCalculator, IAchievementEvaluator evaluator)
        {
            this.repository = repository;
            this.xpCalculator = xpCalculator;
            this.evaluator = evaluator;
            //xpCalculator.ActionLevelUp += OnLevelUp;
            evaluator.AchievementUnlockedAction += OnAchievementUnlockedAction;
        }

        public PlayerProfile RegisterPlayer(string nickname)
        {
            var newPlayer = new PlayerProfile
            {
                Id = Guid.NewGuid(),
                NickName = nickname,
                CreatedAt = DateTime.UtcNow
            };
            repository.Add(newPlayer);
            evaluator.Evaluate(newPlayer, null);
            repository.Update(newPlayer);
            return newPlayer;
        }

        public List<AchievementDefinition> GrantXp(Guid playerId, double amount, XPSources source)
        {
            bool isTopLevel = unlockedSerie == null;
            if (isTopLevel)
                unlockedSerie = new List<AchievementDefinition>();

            try
            {
                var person = repository.GetById(playerId);
                if (person == null)
                    throw new ArgumentException("Игрок не найден");

                var transaction = xpCalculator.AddXp(person, amount, source);
                repository.Add(transaction);

                var listUnlocked = evaluator.Evaluate(person, new XpGained() { Player = person, XPSources = source, GainedXP = amount });
                repository.Update(person);
                unlockedSerie.AddRange(listUnlocked);

                return unlockedSerie;
            }
            finally
            {
                if (isTopLevel) unlockedSerie = null;
            }
        }

        //public void OnLevelUp(LevelUp levelUp)
        //{
        //    evaluator.Evaluate(levelUp.Player, levelUp);
        //}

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
