using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json.Serialization;

namespace WebApplication2.Areas.AdminPanel
{
    public class CreateTeamVM
    {
        [Required]
        public IFormFile Image { get; set; }
        [MinLength(3,ErrorMessage ="Name must be min 3 symbol")]
        [MaxLength(20)]
        [Required]

        public string Name { get; set; }
        [MinLength(1, ErrorMessage = "job must be min 1 symbol")]
        [MaxLength(20)]
        [Required]

        public string Job { get; set; }
        [MaxLength(250)]
        [Required]

        public string Description { get; set; }
    }
}
