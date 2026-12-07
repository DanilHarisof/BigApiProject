using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class PlayerProfile
    {
        [Key]
        public Guid Id
        {
            get => id;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("Не указан ID");
                id = value;
            }
        }

        public DateTime CreatedAt
        {
            get => createdAt;
            set
            {
                if (value > DateTime.UtcNow)
                    throw new ArgumentException("Некорректная дата");
                createdAt = value;
            }
        }

        public string NickName
        {
            get => nickName;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Некорректное имя");
                nickName = value;
            }
        }


        public double TotalXP
        {
            get => totalXP;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Отрицательный опыт");
                totalXP = value;
            }
        }

        public int Level
        {
            get => level;
            set
            {
                if (value < 0) 
                 throw new ArgumentException("Отрицательный уровень");
                level = value;
            }
        }

        public List<PlayerAchievement> Achievements 
        { 
            get => achievements;
            set
            {
                achievements = value;
            }
        }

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
