using Core.Classes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.WorkWithMemory
{
    public interface IPlayerRepository
    {
        PlayerProfile? GetPlayerById(Guid id);
        public UserProfile GetUserByEmail(string email);
        UserProfile LoginUser(string email, string password);
        void AddPlayer(PlayerProfile player);
        public void AddUser(UserProfile user);
        void AddTransaction(XpTransaction transaction);
        void Update(PlayerProfile player);
        List<PlayerProfile> GetLeaderboard(int top);
    }
}
