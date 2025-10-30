using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class AddOnService
    {
        [Key]
        public int ServiceID { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal CostPerUse { get; set; }
    }

}
