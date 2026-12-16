using Microsoft.AspNetCore.Mvc.Rendering;

namespace MovieZone.Services
{
    public interface ICategoriesService
    {
        IEnumerable<SelectListItem> GetSelectLists(); //sss
    }
}