namespace GamingClubApp2.Models
{
    public class ReservationDto
    {
        public int? ComputerId { get; set; }
        public int? RoomId { get; set; }

        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }
}
