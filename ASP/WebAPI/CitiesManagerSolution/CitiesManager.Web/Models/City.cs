using System.ComponentModel.DataAnnotations;

namespace CitiesManager.Web.Models
{
    public class City
    {
        [Key]
        public Guid CityId { get; set;  }

        [Required(ErrorMessage ="City Name is required")]
        public string? CityName { get; set; }
    }
}
