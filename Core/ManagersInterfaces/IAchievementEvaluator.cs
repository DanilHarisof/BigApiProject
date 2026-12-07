using Core.Classes;
using Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IAchievementEvaluator
    {
        event Action<AchievementUnlocked> AchievementUnlockedAction;
        public List<AchievementDefinition> Evaluate(PlayerProfile player, IGameEvent gameEvent);
        public List<AchievementDefinition> GetCatalog();
    }
}
