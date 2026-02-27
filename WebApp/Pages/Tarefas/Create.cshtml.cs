using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Pages.Tarefas
{
    public class CreateModel : PageModel
    {
        private readonly WebApp.Data.WebAppContext _context;

        public CreateModel(WebApp.Data.WebAppContext context)
        {
            _context = context;
        }

        public SelectList Usuarios { get; set; } = default!;

        public IActionResult OnGet()
        {
            Usuarios = new SelectList(_context.Usuario, "Id","NomeCompleto");
            return Page();
        }


        [BindProperty]
        public Tarefa Tarefa { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    Usuarios = new SelectList(_context.Usuario, "Id", "NomeCompleto");
                    return Page();

                }

                _context.Tarefa.Add(Tarefa);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                var erro = ex.Message;
                return Page();
            }

            
        }
    }
}
