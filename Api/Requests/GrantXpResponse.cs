using Core.Classes;

namespace Api.Requests
{
    public class GrantXpResponse
    {
        public double TotalXP { get; set; }
        public int Level { get; set; }
        public int LevelUps { get; set; }
        public List<AchievementResponse> Unlocked { get; set; }
    }
}
