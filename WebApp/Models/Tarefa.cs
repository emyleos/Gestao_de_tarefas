using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;

namespace WebApp.Models
{
    public class Tarefa
    {
        public int Id { get; set; }

        [Display(Name = "Descritivo")]
        public string Descritivo { get; set; }
        public string Titulo { get; set; }
        [Display(Name = "Data limite")]
        [DataType(DataType.Date)]
        public DateTime DataLimite { get; set; }

        [Display(Name = "Usuário Responsável")]

        [Required]
        public int UsuarioId { get; set; } // Required foreign key property
        public Usuario? Usuario { get; set; } = null!; // Required reference navigation to principal
    }
}
