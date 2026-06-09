namespace GamingClubApp2.Models
{
    public class Computer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public List<Reservation> Reservations { get; set; } = new();
    }
}
