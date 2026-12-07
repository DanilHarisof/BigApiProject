namespace Api.Requests
{
    public class AchievementResponse
    {
        public int Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsSecret { get; set; }
        public DateTime? UnlockedAt { get; set; }
        public double Progress { get; set; }
    }
}
