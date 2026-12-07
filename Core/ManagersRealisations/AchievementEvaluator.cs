using Core.Classes;
using Core.DatabaseContext;
using Core.Events;
using Core.Interfaces;
using Core.ServiceData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Realisations
{
    public class AchievementEvaluator : IAchievementEvaluator
    {
        public event Action<AchievementUnlocked> AchievementUnlockedAction;
        private List<AchievementDefinition> AllAchievments = new List<AchievementDefinition>();


        public AchievementEvaluator(List<AchievementDefinition> allAchievements)
        {
            AllAchievments = allAchievements;
        }

        public List<AchievementDefinition> GetCatalog()
        {
            return AllAchievments;
        }

        public List<AchievementDefinition> Evaluate(PlayerProfile player, IGameEvent gameEvent)
        {
            var ListUnlocked = new List<AchievementDefinition>();
            foreach (var achievement in AllAchievments)
            {
                var zapis = player.ReturnZapis(achievement);

                if (zapis.UnlockedAt == null)
                    switch (achievement.RuleType)
                    {
                        case (RuleTypes.Registration):
                            zapis.UnlockedAt = DateTime.UtcNow;
                            zapis.Progress = 1;
                            AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                            {
                                Player = player,
                                XPGive = achievement.XpReward
                            });
                            ListUnlocked.Add(achievement);
                            break;

                        case (RuleTypes.TotalXp):
                            if (player.TotalXP >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress = player.TotalXP;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            break;

                        case (RuleTypes.Level):
                            if (player.Level >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress = player.Level;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            break;

                        case (RuleTypes.MultipleSources):
                            if (gameEvent is XpGained && zapis.Progress + 1 >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress++;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            else if(gameEvent is XpGained) zapis.Progress++;
                            break;

                        case (RuleTypes.LessonAction):
                            if (gameEvent is XpGained xp1 && xp1.XPSources == XPSources.lesson && zapis.Progress + 1 >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress++;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            else if (gameEvent is XpGained forProgress && forProgress.XPSources == XPSources.lesson) zapis.Progress++;
                            break;

                        case (RuleTypes.PurchaseAction):
                            if (gameEvent is XpGained xp2 && xp2.XPSources == XPSources.purchase && zapis.Progress + 1 >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress++;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            else if (gameEvent is XpGained forProgress && forProgress.XPSources == XPSources.purchase) zapis.Progress++;
                            break;

                        case (RuleTypes.Secret):
                            if (gameEvent is XpGained && player.Level >= 7 && zapis.Progress + 1 >= int.Parse(achievement.RuleParam))
                            {
                                zapis.UnlockedAt = DateTime.UtcNow;
                                zapis.Progress++;
                                AchievementUnlockedAction?.Invoke(new AchievementUnlocked
                                {
                                    Player = player,
                                    XPGive = achievement.XpReward
                                });
                                ListUnlocked.Add(achievement);
                            }
                            else if (gameEvent is XpGained) zapis.Progress++;
                            break;
                    }
            }
            return ListUnlocked;
        }
    }
}
