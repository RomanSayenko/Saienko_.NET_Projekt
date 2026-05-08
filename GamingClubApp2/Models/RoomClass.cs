namespace GamingClubApp2.Models
{
    public class RoomClass
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<RoomClassHelp> Rooms { get; set; } = new();
    }
}
