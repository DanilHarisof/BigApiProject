using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class PlayerAchievement
    {

        public Guid playerId;
        public PlayerProfile player;

        
        public int achievementId;
        public AchievementDefinition achievement;
        public DateTime? unlockedAt = null;
        public double progress;
    }
}
