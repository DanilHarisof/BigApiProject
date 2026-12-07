using Api.Requests;
using Api.Services;
using Core.Classes;
using Core.Events;
using Core.Realisations;
using Core.ServiceData;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace Tests
{
    public class SimpleTests
    {
        // core

        // 1Ц4. ‘ормула уровней
        [Fact]
        public void GetXpForLevel_Level1_Returns0()
        {
            var service = new LevelService();
            Assert.Equal(0, service.GetXpForLevel(1));
        }

        [Fact]
        public void GetXpForLevel_Level2_Returns100()
        {
            var service = new LevelService();
            Assert.Equal(100, service.GetXpForLevel(2));
        }

        [Fact]
        public void GetLevelForXp_ZeroXp_ReturnsLevel1()
        {
            var service = new LevelService();
            Assert.Equal(1, service.GetLevelForXp(0));
        }

        [Fact]
        public void GetLevelForXp_150Xp_ReturnsLevel2()
        {
            var service = new LevelService();
            Assert.Equal(2, service.GetLevelForXp(150));
        }

        // 5Ц6. ¬алидаци€ PlayerProfile
        [Fact]
        public void PlayerProfile_EmptyNickName_Throws()
        {
            var player = new PlayerProfile();
            Assert.Throws<ArgumentException>(() => player.NickName = "");
        }

        [Fact]
        public void PlayerProfile_NegativeXp_Throws()
        {
            var player = new PlayerProfile();
            Assert.Throws<ArgumentException>(() => player.TotalXP = -5);
        }

        // 7Ц9. XpCalculator (теперь с ILevelService в конструкторе)
        [Fact]
        public void AddXp_IncreasesTotalXp()
        {
            var calc = new XpCalculator(new LevelService());
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            calc.AddXp(player, 50, XPSources.lesson);
            Assert.Equal(50, player.TotalXP);
        }

        [Fact]
        public void AddXp_ReturnsTransactionWithCorrectAmount()
        {
            var calc = new XpCalculator(new LevelService());
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            var transaction = calc.AddXp(player, 30, XPSources.purchase);
            Assert.Equal(30, transaction.Amount);
        }

        [Fact]
        public void AddXp_150Xp_LevelsUpTo2()
        {
            var calc = new XpCalculator(new LevelService());
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };
            calc.AddXp(player, 150, XPSources.lesson);
            Assert.Equal(2, player.Level);
        }

        // 10Ц12. AchievementEvaluator
        [Fact]
        public void AchievementEvaluator_Registration_Unlocks()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 1, RuleType = RuleTypes.Registration, RuleParam = "0", XpReward = 10 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 0, Level = 1 };

            evaluator.Evaluate(player, null);

            var record = player.Achievements.Find(a => a.AchievementId == 1);
            Assert.NotNull(record?.UnlockedAt);
        }

        [Fact]
        public void AchievementEvaluator_TotalXp_UnlocksAtThreshold()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 2, RuleType = RuleTypes.TotalXp, RuleParam = "100", XpReward = 20 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 100, Level = 1 };
            var xpEvent = new XpGained { Player = player, GainedXP = 100, XPSources = XPSources.lesson };

            evaluator.Evaluate(player, xpEvent);

            var record = player.Achievements.Find(a => a.AchievementId == 2);
            Assert.NotNull(record?.UnlockedAt);
        }

        [Fact]
        public void AchievementEvaluator_DoesNotUnlockTwice()
        {
            var achievements = new List<AchievementDefinition>
            {
                new AchievementDefinition { Code = 2, RuleType = RuleTypes.TotalXp, RuleParam = "100", XpReward = 20 }
            };
            var evaluator = new AchievementEvaluator(achievements);
            var player = new PlayerProfile { Id = Guid.NewGuid(), NickName = "Test", TotalXP = 100, Level = 1 };
            var xpEvent = new XpGained { Player = player, GainedXP = 100, XPSources = XPSources.lesson };

            evaluator.Evaluate(player, xpEvent);
            var firstUnlock = player.Achievements.Find(a => a.AchievementId == 2)?.UnlockedAt;

            evaluator.Evaluate(player, xpEvent);
            var secondUnlock = player.Achievements.Find(a => a.AchievementId == 2)?.UnlockedAt;

            Assert.Equal(firstUnlock, secondUnlock);
        }

        //JWT

        private static JwtTokenService NewJwtService()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "0123456789_0123456789_0123456789_0123456789",
                    ["Jwt:Issuer"] = "TestIssuer",
                    ["Jwt:Audience"] = "TestAudience",
                    ["Jwt:ExpiresMinutes"] = "60"
                })
                .Build();
            return new JwtTokenService(cfg);
        }

        private static JwtSecurityToken Parse(string token) =>
            new JwtSecurityTokenHandler().ReadJwtToken(token);

        [Fact]
        public void Jwt_Contains_NameIdentifier_Equal_To_UserId()
        {
            var id = Guid.NewGuid();
            var (token, _) = NewJwtService().CreateToken(id, "nick", "a@b.c");

            var claim = Parse(token).Claims.First(c => c.Type == ClaimTypes.NameIdentifier);

            Assert.Equal(id.ToString(), claim.Value);
        }

        [Fact]
        public void Jwt_Contains_Role_Player()
        {
            var (token, _) = NewJwtService().CreateToken(Guid.NewGuid(), "nick", "a@b.c");

            var role = Parse(token).Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

            Assert.NotNull(role);
            Assert.Equal("player", role!.Value);
        }

        [Fact]
        public void Jwt_ExpiresAt_Is_About_60_Minutes()
        {
            var (_, expiresAt) = NewJwtService().CreateToken(Guid.NewGuid(), "nick", "a@b.c");

            var minutes = (expiresAt - DateTime.UtcNow).TotalMinutes;

            Assert.InRange(minutes, 59, 61);
        }

        // хэширование

        private static string Hash(string password) =>
            new UserProfile { PasswordHash = password }.PasswordHash;

        [Fact]
        public void Password_Hash_Is_Not_Plaintext() =>
            Assert.NotEqual("Pass1234", Hash("Pass1234"));

        [Fact]
        public void Password_Same_Input_Produces_Same_Hash() =>
            Assert.Equal(Hash("Pass1234"), Hash("Pass1234"));

        [Fact]
        public void Password_Different_Input_Produces_Different_Hash() =>
            Assert.NotEqual(Hash("Pass1234"), Hash("Wrong1234"));

        // dto

        private static List<ValidationResult> Validate(object dto)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);
            return results;
        }

        private static RegisterPlayerRequest ValidRegister() => new()
        {
            Nickname = "Player",
            Email = "a@b.c",
            Password = "Pass1234",
            ConfirmPassword = "Pass1234"
        };

        [Fact]
        public void Register_Valid_Dto_Has_No_Errors()
        {
            Assert.Empty(Validate(ValidRegister()));
        }

        [Fact]
        public void Register_ShortNickname_Produces_Error()
        {
            var dto = ValidRegister();
            dto.Nickname = "ab";
            Assert.NotEmpty(Validate(dto));
        }

        [Fact]
        public void Register_PasswordMismatch_Produces_Error_On_ConfirmPassword()
        {
            var dto = ValidRegister();
            dto.ConfirmPassword = "Other1234";

            var results = Validate(dto);

            Assert.Contains(results,
                r => r.MemberNames.Contains(nameof(RegisterPlayerRequest.ConfirmPassword)));
        }

        [Fact]
        public void GrantXp_BadSource_Produces_Error()
        {
            var dto = new GrantXpRequest { Amount = 100, Source = "!!!" };
            Assert.NotEmpty(Validate(dto));
        }
    }
}