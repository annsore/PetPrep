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
    public class DetailsModel : PageModel
    {
        private readonly PetPrep.Data.ApplicationDbContext _context;

        public DetailsModel(PetPrep.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Pet Pet { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pets.FirstOrDefaultAsync(m => m.Id == id);

            if (pet is not null)
            {
                Pet = pet;

                return Page();
            }

            return NotFound();
        }
    }
}
