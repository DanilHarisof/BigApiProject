using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    [PrimaryKey(nameof(PlayerId), nameof(AchievementId))]
    public partial class PlayerAchievement
    {
        [ForeignKey("PlayerId")]
        public Guid PlayerId
        {
            get => playerId;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("Не указан ID игрока");
                playerId = value;
            }
        }
        public PlayerProfile Player
        {
            get => player;
            set
            {
                if (value == null)
                    throw new ArgumentException("Передан не созданный игрок");
                player = value;
            }
        }

        [ForeignKey("AchievementId")]
        public int AchievementId
        {
            get => achievementId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Указан не корректный ID достижения");
                achievementId = value;
            }
        }

        public AchievementDefinition Achievement
        {
            get => achievement;
            set
            {
                if (value == null)
                    throw new ArgumentException("Передан не созданное достижение");
                achievement = value;
            }
        }
        public DateTime? UnlockedAt
        {
            get => unlockedAt;
            set
            {
                if (value > DateTime.UtcNow)
                    throw new ArgumentException("Некорректная дата");
                unlockedAt = value;
            }
        }
        public double Progress
        {
            get => progress;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Указан не корректное значение прогресса");
                progress = value;
            }
        }
    }
}
