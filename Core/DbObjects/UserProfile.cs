using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class UserProfile
    {
        private Guid id;
        private string email;
        private string passwordHash;
        private Guid playerId;
        private PlayerProfile player;
    }
}
