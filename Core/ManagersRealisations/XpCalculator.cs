using Core.Classes;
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
    public class XpCalculator : IXpCalculator
    {
        private ILevelService levelService;
        public XpCalculator(ILevelService levelService)
        {
            this.levelService = levelService;
        }

        public event Action<XpGained> XpGained;
        public event Action<LevelUp> ActionLevelUp;

        public XpTransaction AddXp(PlayerProfile playerProfile, double amount, XPSources source)
        {
            playerProfile.TotalXP += amount;
            XpGained?.Invoke(new XpGained
            {
                GainedXP = amount,
                XPSources = source,
                Player = playerProfile
            });

            if (levelService.GetLevelForXp(playerProfile.TotalXP) > playerProfile.Level)
            {
                playerProfile.Level = levelService.GetLevelForXp(playerProfile.TotalXP);
                ActionLevelUp?.Invoke(new LevelUp
                {
                    Player = playerProfile
                });
            }

            return new XpTransaction()
            {
                Id = Guid.NewGuid(),
                Amount = amount,
                CreatedAt = DateTime.UtcNow,
                PlayerId = playerProfile.Id,
                Source = source,
                Player = playerProfile
            };
        }
    }
}
