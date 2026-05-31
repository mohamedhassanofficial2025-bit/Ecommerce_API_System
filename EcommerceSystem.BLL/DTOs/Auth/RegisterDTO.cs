using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class RegisterDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(255)]
        public required string FirstName { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(255)]
        public required string LastName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

    }
}
