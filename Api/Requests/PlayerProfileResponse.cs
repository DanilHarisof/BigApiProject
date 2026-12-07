namespace Api.Requests
{
    public class PlayerProfileResponse
    {
        public Guid Id { get; set; }
        public string NickName { get; set; }
        public int Level { get; set; }
        public double TotalXp { get; set; }
    }
}
