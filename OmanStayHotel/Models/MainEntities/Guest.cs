using OmanStayHotel.Models.compsitValue;
using OmanStayHotel.Models.otherClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class Guest
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public FullName fullName { get; set; }
        [Required]
        public string NationalId { get; set; }
        [Required]
        public ICollection<GuestPhone> Phones { get; set; } = new HashSet<GuestPhone>();
        [EmailAddress]
        public string email { get; set; }
        public string Notionality { get; set; }

        public bool IsGuestLoyal { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();






    }
}
