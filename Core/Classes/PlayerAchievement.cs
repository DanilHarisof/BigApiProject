using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public class PlayerAchievement
    {
        [Key]
        [ForeignKey("PlayerId")]
        public Guid PlayerId { get; set; }
        public PlayerProfile Player { get; set; }

        [Key]
        [ForeignKey("AchievementId")]
        public int AchievementId { get; set; }
        public AchievementDefinition Achievement { get; set; }
        public DateTime? UnlockedAt { get; set; } = null;
        public double Progress { get; set; }
    }
}
