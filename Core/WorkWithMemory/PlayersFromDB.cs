using Core.Classes;
using Core.DatabaseContext;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core.WorkWithMemory
{
    public class PlayersFromDB : IPlayerRepository
    {
        private ContextDB context;
        public PlayersFromDB(ContextDB contextDB)
        {
            context = contextDB;
        }


        public PlayerProfile? GetPlayerById(Guid id)
        {
            var player = context.PlayerProfiles.Include(p => p.Achievements).FirstOrDefault(u => u.Id == id);
            return player;
        }
        public UserProfile GetUserByEmail(string email)
        {
            var user = context.UserProfiles.FirstOrDefault(u => u.Email == email);
            return user;
        }
        public UserProfile LoginUser(string email, string password)
        {
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).ToLower();
            return context.UserProfiles.Include(u => u.Player).FirstOrDefault(u => u.Email == email && u.PasswordHash == hash);
        }
        public void AddPlayer(PlayerProfile player)
        {
            context.PlayerProfiles.Add(player);
            context.SaveChanges();
        }
        public void AddUser(UserProfile user)
        {
            context.UserProfiles.Add(user);
            context.SaveChanges();
        }
        public void AddTransaction(XpTransaction transaction)
        {
            context.XpTransactions.Add(transaction);
            context.SaveChanges();
        }
        public void Update(PlayerProfile player)
        {
            context.PlayerProfiles.Update(player);
            context.SaveChanges();

        }
        public List<PlayerProfile> GetLeaderboard(int top)
        {
            return context.PlayerProfiles.ToList().OrderByDescending(u => u.TotalXP).Take(top).ToList();
        }
    }
}
