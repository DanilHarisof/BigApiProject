using Core.Classes;
using Core.Events;
using Core.ServiceData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IXpCalculator
    {
        public XpTransaction AddXp(PlayerProfile playerProfile, double amount, XPSources source);
    }
}
