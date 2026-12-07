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

        public PlayerProfile RegisterPlayer(string nickname, string email, string password)
        {
            if (repository.GetUserByEmail(email) != null)
                throw new ArgumentException("Игрок с такой почтой уже существует");

            var newPlayer = new PlayerProfile
            {
                Id = Guid.NewGuid(),
                NickName = nickname,
                CreatedAt = DateTime.UtcNow,
            };
            var newUser = new UserProfile
            {
                Email = email,
                Id = newPlayer.Id,
                PasswordHash = password,
                PlayerId = newPlayer.Id,
                Player = newPlayer
            };
            repository.AddPlayer(newPlayer);
            repository.AddUser(newUser);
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
                var person = repository.GetPlayerById(playerId);
                if (person == null)
                    throw new ArgumentException("Игрок не найден");

                var transaction = xpCalculator.AddXp(person, amount, source);
                repository.AddTransaction(transaction);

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

        public PlayerProfile GetPlayerProfile(Guid playerId)
        {
            var player = repository.GetPlayerById(playerId);
            if (player == null)
                throw new ArgumentException("Не существует");

            return player;
  
        }

        public UserProfile GetUserProfile(string email, string password)
        {
            var user = repository.LoginUser(email, password);
            
            if (user == null)
                throw new ArgumentException("Неверный логин или пароль");

            return user;
        }

        public List<PlayerProfile> GetLeaderboard(int amount)
        {
            return repository.GetLeaderboard(amount);
        }
    }
}
