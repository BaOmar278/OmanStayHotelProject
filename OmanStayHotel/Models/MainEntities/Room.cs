using OmanStayHotel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class Room
    {
        [Key]
        public int RoomNumber { get; set; }
        [Required]
        public RoomType type { get; set; }
        [Required]
        public decimal pricePerNight { get; set; }
        public int floorNumber { get; set; }
        [Required]
        public RoomStatus status { get; set; }

        [ForeignKey("Guest")]
        public int GuestId { get; set; }
        public Guest Guest { get; set; }

        [ForeignKey("Reservation")]
        public int ReservationID {  get; set; }
        public Reservation Reservation { get; set; }

    }
}
