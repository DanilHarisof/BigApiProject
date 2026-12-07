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
        [Key]
        public int Code
        {
            get => code;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Указан не корректный ID достижения");
                code = value;
            }
        }
        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Пустой заголовок");
                title = value;
            }
        }
        public string Description
        {
            get => description;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Пустое описание");
                description = value;
            }
        }
        public bool IsSecret
        {
            get => isSecret;
            set => isSecret = value;
        }

        public double XpReward
        {
            get => xpReward;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Некорректная выдача опыта");
                xpReward = value;
            }
        }

        public RuleTypes RuleType
        {
            get => ruleType;
            set => ruleType = value;
        }

        public string RuleParam
        {
            get => ruleParam;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Пустой параметр достижения");
                ruleParam = value;
            }
        }
    }
}
