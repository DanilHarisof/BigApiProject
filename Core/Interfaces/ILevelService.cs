using Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ILevelService
    {
        public int GetLevelForXp(double xp);
        public double GetXpForLevel(int level);
        public double GetProgressToNextLevel(double xp);
    }
}
