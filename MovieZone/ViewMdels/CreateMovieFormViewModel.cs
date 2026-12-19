using MovieZone.Attributes;

namespace MovieZone.ViewModels
{
    public class CreateMovieFormViewModel
    {
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

        [Display(Name = "Supportive Platforms")]
        public List<int> SelectedPlatforms { get; set; } = new List<int>();

        public IEnumerable<SelectListItem> Platforms { get; set; } = Enumerable.Empty<SelectListItem>();

        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [AllowedExtensions(".jpg,.jpeg,.png,.webp")]
        public IFormFile? Cover { get; set; }
    }
}
