using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Web_API.Model
{
    public class DetailsDto
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
