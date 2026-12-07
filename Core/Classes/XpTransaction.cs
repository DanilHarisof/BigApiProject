using Core.Events;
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
    public class XpTransaction
    {
        [Key]
        public Guid Id { get; set; }

        private double amount;
        public double Amount 
        { 
            get => amount;
            set
            {
                if (value > 0) amount = value;
                else throw new ArgumentException("Отрицательное количество опыта");
            }
        }
        public XPSources Source { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("Player")]
        public Guid PlayerId { get; set; }
        public PlayerProfile Player { get; set; }
    }
}
