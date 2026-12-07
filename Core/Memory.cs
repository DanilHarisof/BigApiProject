using Core.Classes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Memory : IPlayerRepository
    {
        ConcurrentDictionary<Guid, PlayerProfile> Players = new ConcurrentDictionary<Guid, PlayerProfile>();
        ConcurrentDictionary<Guid, XpTransaction> Transactions = new ConcurrentDictionary<Guid, XpTransaction>();

        public PlayerProfile? GetById(Guid id)
        {
            if (Players.TryGetValue(id, out PlayerProfile player)) return player;
            else return null;
        }
        public void Add(PlayerProfile player)
        {
            Players.TryAdd(player.Id, player);
        }
        public void Add(XpTransaction transaction)
        {
            Transactions.TryAdd(transaction.Id, transaction);
        }
        public void Update(PlayerProfile player)
        {
            Players[player.Id] = player;
        }
        public List<PlayerProfile> GetLeaderboard(int top)
        {
            return Players.Values.OrderByDescending(u => u.TotalXP).Take(top).ToList();
        }
    }
}
