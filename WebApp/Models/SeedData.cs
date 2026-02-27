using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WebApp.Data;
using WebApp.Migrations;

namespace WebApp.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new WebAppContext(serviceProvider.GetRequiredService<DbContextOptions<WebAppContext>>()))
            {
                if(context == null || context.Usuario == null)
                {
                    throw new ArgumentNullException("Null WebAppContext");
                }

                // Look for any users
                if (context.Usuario.Any() && context.Tarefa.Any())
                {
                    return; // DB has been seeded
                }
                else
                {
                    context.Usuario.AddRange(
                    new Usuario
                    {
                        NomeCompleto = "Emyle Oliveira"
                    },

                    new Usuario
                    {
                        NomeCompleto = "Thales Machado"
                    });
               
                    context.Tarefa.AddRange(
                    new Tarefa
                    {
                        Descritivo = "Ajustar a div do front-end que não está na posição correta.",
                        Titulo = "Ajuste Div",
                        DataLimite = new DateTime(2026, 03, 05),
                        UsuarioId = 4
                    },

                    new Tarefa
                    {
                        Descritivo = "Ajustar a função de enviar email",
                        Titulo = "Ajuste Email",
                        DataLimite = new DateTime(2026, 03, 07),
                        UsuarioId = 4
                    });
                }
                context.SaveChanges();

            }
        }
    }
}
