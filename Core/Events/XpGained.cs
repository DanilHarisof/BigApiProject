using Core.Classes;
using Core.ServiceData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Events
{
    public class XpGained : IGameEvent
    {
        public PlayerProfile Player { get; set; }
        public double GainedXP { get; set; }
        public XPSources XPSources { get; set; }
    }
}
