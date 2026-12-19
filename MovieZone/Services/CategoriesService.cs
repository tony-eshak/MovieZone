using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MovieZone.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly DBcontext _context;
        public CategoriesService(DBcontext context)
        {
            _context = context;
        }

        public IEnumerable<SelectListItem> GetSelectLists()
        {
            return _context.Categories
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).OrderBy(c => c.Text).ToList();
                
        }
    }
}