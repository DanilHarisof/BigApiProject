using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public class PlayerProfile
    {

        [Key]
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; }

        private string nick;
        public string NickName
        {
            get => nick;
            set
            {
                if (!string.IsNullOrEmpty(value)) nick = value;
                else throw new ArgumentException("Некорректное имя");
            }
        }


        private double xp = 0;
        public double TotalXP
        {
            get => xp;
            set
            {
                if (value >= 0) xp = value;
                else throw new ArgumentException("Отрицательный опыт");
            }
        }

        private int level = 1;
        public int Level
        {
            get => level;
            set
            {
                if (value >=0) level = value;
                else throw new ArgumentException("Отрицательный уровень");
            }
        }

        public List<PlayerAchievement> Achievements { get; set; } = new List<PlayerAchievement>();

        public PlayerAchievement ReturnZapis(AchievementDefinition achievement)
        {
            var pa = Achievements.FirstOrDefault(a => a.AchievementId == achievement.Code);
            if (pa is null)
            {
                pa = new PlayerAchievement()
                {
                    PlayerId = Id,
                    AchievementId = achievement.Code,
                    Achievement = achievement,
                    Player = this,
                    Progress = 0,
                    UnlockedAt = null
                };
                Achievements.Add(pa);
            }
            return pa;
        }
    }
}
