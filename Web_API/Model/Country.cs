
using System.ComponentModel.DataAnnotations;

namespace Web_API.Model
{
    public class Country
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string  NAME { get; set; }

        [Required]
        [MaxLength(5)]
        public string SHORT_NAME { get; set; }

        [Required]
        [MaxLength(10)]
        public string  CODE { get; set; }
    }
}
