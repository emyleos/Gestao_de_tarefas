using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Net.Mail;
using WebApp.Models;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using WebApp.Data;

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

        //Envia o email com a tarefa para o empregado
        public async Task EnviarEmail(string emailEmpregado, string nomeEmpregado, string tarefaEmpregado)
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("email@gmail.com", "senha"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("email@gmail.com"),
                Subject = "Nova tarefa " + nomeEmpregado,
                Body = tarefaEmpregado,
                IsBodyHtml = false,
            };

            mailMessage.To.Add(emailEmpregado);

            await smtpClient.SendMailAsync(mailMessage);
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

                var usuario = await _context.Usuario.FindAsync(Tarefa.UsuarioId);

                if (usuario != null && usuario.Email != null)
                {
                    await EnviarEmail(usuario.Email, usuario.NomeCompleto, Tarefa.Descritivo);
                }

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                var erro = ex.Message;
                return Page();
            }

            
        }
    }
}
