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
    public class AchievementDefinition
    {
        [Key]
        public int Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsSecret { get; set; }
        public double XpReward { get; set; }

        public RuleTypes RuleType { get; set; }
        public string RuleParam { get; set; }
    }
}
