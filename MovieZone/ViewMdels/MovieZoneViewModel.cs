using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MovieZone.ViewModels
{
    public class MovieZoneViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile? Cover { get; set; }
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem>? Categories { get; set; }
        public List<int> SelectedPlatformIds { get; set; } = new();
        public IEnumerable<SelectListItem>? Platforms { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}