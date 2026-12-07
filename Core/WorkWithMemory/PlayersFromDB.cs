using Core.Classes;
using Core.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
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


        public PlayerProfile? GetById(Guid id)
        {
            var player = context.PlayerProfiles.Include(p => p.Achievements).FirstOrDefault(u => u.Id == id);
            return player;
        }
        public void Add(PlayerProfile player)
        {
            context.PlayerProfiles.Add(player);
            context.SaveChanges();
        }
        public void Add(XpTransaction transaction)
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
