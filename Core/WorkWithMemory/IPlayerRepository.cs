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
        PlayerProfile? GetById(Guid id);
        void Add(PlayerProfile player);
        void Add(XpTransaction transaction);
        void Update(PlayerProfile player);
        List<PlayerProfile> GetLeaderboard(int top);
    }
}
