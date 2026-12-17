namespace MovieZone.Controllers
{
    public class CreateMovieFormViewModel
    {
        public String Name { get; set; } = string.Empty;
        [Display (Name="Category")]
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        [Display(Name ="Supportive Platforms" )]
        public List<int> SelectedPlatforms { get; set; } = new List<int>();
        public IEnumerable<SelectListItem> Platforms { get; set; } = Enumerable.Empty<SelectListItem>();
        public string Description { get; set; } = string.Empty;
        public IFormFile? Cover { get; set; } = default!;
    }
}