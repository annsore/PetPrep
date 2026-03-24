using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetPrep.Data;
using PetPrep.Models;

namespace PetPrep.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PetPrep.Data.ApplicationDbContext _context;

        public IndexModel(PetPrep.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Pet> Pet { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Pet = await _context.Pets.ToListAsync();
        }
    }
}
