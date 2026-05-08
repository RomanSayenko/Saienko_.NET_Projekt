namespace GamingClubApp2.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; }

        public List<Computer> Computers { get; set; } = new();
        public List<RoomClassHelp> RoomClasses { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
    }
}
