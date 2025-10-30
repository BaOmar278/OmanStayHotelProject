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
    public class Reservation
    {
        [Key]
        public int ReservationID { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        public int NumberOfNights => (CheckOutDate - CheckInDate).Days;

        [Required]
        public ReservationStatus reservationStatus { get; set; }

        public decimal TotalCost => (Room?.pricePerNight ?? 0) * NumberOfNights + TotalServiceCost + VAT;

      
        public ICollection<ReservationServices> ReservationServices { get; set; } = new List<ReservationServices>();

        public decimal TotalServiceCost => ReservationServices.Sum(rs => rs.AddOnService.CostPerUse * rs.Quantity);

        public decimal VAT => ((Room?.pricePerNight ?? 0) * NumberOfNights + TotalServiceCost) * 0.05m;


        [ForeignKey("Guest")]
        public int GuestId { get; set; }
        public Guest Guest { get; set; }

        [ForeignKey("Invoice")]
        public Invoice  InvoiceId { get; set; }
        public Invoice Invoice { get; set; }


        //Navigation
        public Room Room { get; set; }
    }
}
