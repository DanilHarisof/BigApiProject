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
    public partial class XpTransaction
    {
        private Guid id;

        private double amount;

        public XPSources source;
        public DateTime createdAt;

        public Guid playerId;
        public PlayerProfile player;
    }
}
