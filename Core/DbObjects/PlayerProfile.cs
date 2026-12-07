using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class PlayerProfile
    {
        private Guid id;
        private DateTime createdAt;
        private string nickName;
        private double totalXP = 0;
        private int level = 1;      
        private List<PlayerAchievement> achievements = new List<PlayerAchievement>();
    }
}
