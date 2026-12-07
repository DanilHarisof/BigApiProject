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
    public partial class XpTransaction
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

        public double Amount
        {
            get => amount;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Отрицательное количество опыта");
                if (value >= double.MaxValue)
                    throw new ArgumentException("Чересчур много опыта");
                amount = value;
            }
        }
        public XPSources Source
        { 
            get => source; 
            set => source = value;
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

        [ForeignKey("player")]
        public Guid PlayerId
        {
            get => playerId;
            set
            {
                if (value == Guid.Empty ) 
                    throw new ArgumentException("Ссылка на отрицательный id");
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
    }
}
