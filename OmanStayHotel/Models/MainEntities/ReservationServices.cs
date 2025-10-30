using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class ReservationServices
    {
        public int ReservationID { get; set; }
  

        public int ServiceID { get; set; }
   

        public int Quantity { get; set; }


        [ForeignKey("AddOnService")]
        public AddOnService AddOnServiceId { get; set; }
        public AddOnService AddOnService { get; set; }

        [ForeignKey("Reservation")]
        public Reservation ReservationId { get; set; }
        public Reservation Reservation { get; set; }





    }
}
