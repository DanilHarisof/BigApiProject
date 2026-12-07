using Core.ServiceData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class AchievementDefinition
    {
        public int code;
        public string title;
        public string description;
        public bool isSecret;
        public double xpReward;

        public RuleTypes ruleType;
        public string ruleParam;
    }
}
