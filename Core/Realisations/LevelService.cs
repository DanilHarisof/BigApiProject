using Core.Classes;
using Core.Events;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Realisations
{
    public class LevelService : ILevelService
    {
        public int GetLevelForXp(double xp)
        {
            int level = 1;
            while (xp >= GetXpForLevel(level+1))
            {
                level++;
            }

            return level;
        }

        public double GetXpForLevel(int level)
        {
            return 100 * level * (level - 1) / 2;
        }

        public double GetProgressToNextLevel(double xp)
        {
            int CurrentLevel = GetLevelForXp(xp);
            double dola = (xp - GetXpForLevel(CurrentLevel)) / (GetXpForLevel(CurrentLevel + 1) - GetXpForLevel(CurrentLevel));
            return Math.Round(dola, 2);
        }
    }
}
