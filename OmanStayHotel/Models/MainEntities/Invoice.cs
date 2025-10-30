using OmanStayHotel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public DateOnly Date { get; set; } 

        public decimal TotalRoomCost { get; set; }
        public decimal TotalServiceCost { get; set; }
        public decimal VAT { get; set; }
        public decimal FinalAmount { get; set; }

        public PaymentType PaymentType { get; set; }



    }
}
