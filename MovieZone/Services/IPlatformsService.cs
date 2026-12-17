namespace MovieZone.Services
{
    public interface IPlatformsService
    {
        IEnumerable<SelectListItem> GetSelectLists();
    }
}