using Microsoft.AspNetCore.Mvc.Rendering;
                                                
namespace MovieZone.Services
{
    public interface IPlatformsService
    {
        IEnumerable<SelectListItem> GetSelectLists();
    }
}