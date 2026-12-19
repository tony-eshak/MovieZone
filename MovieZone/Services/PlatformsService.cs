using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MovieZone.Services
{
    public class PlatformsService : IPlatformsService
    {
        private readonly DBcontext _context;

        public PlatformsService(DBcontext context)
        {
            _context = context;
        }

        public IEnumerable<SelectListItem> GetSelectLists()
        {
            return _context.Platforms
                .OrderBy(p => p.Name)
                .AsNoTracking()
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                })
                .ToList();
        }
    }
}