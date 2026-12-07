using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public partial class UserProfile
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

        public string Email
        {
            get => email;
            set
            {
                if(value == string.Empty)
                    throw new ArgumentException("Некорректная почта");
                email = value;
            }
        }

        public string PasswordHash
        {
            get => passwordHash;
            set
            {
                if (value == string.Empty)
                    throw new ArgumentException("Некорректный пароль");
                passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLower();
            }
        }

        [ForeignKey("player")]
        public Guid PlayerId
        {
            get => playerId;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("Ссылка на неверный id");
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
