using OmanStayHotel.Models.MaimEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.otherClasses
{
    public class GuestPhone
    {

        [Key]
        public int Id { get; set; }

        public string phoneNumber { get; set; }

        [ForeignKey("Guest")]
        public int GuestId { get; set; }
        public Guest Guest {  get; set; }
    }
}
