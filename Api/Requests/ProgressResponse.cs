namespace Api.Requests
{
    public class ProgressResponse
    {
        public int CurrentLevel { get; set; }
        public double CurrentXP { get; set; }
        public double XpToNextLevel { get; set; }
        public double Percent { get; set; }
    }
}
