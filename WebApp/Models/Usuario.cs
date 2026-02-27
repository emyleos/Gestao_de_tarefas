using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Display(Name = "Nome Completo")] 
        public string NomeCompleto { get; set; }
        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }
        [Display(Name = "Telefone Fixo")]
        public string TelefoneFixo { get; set; }
        [Display(Name = "Telefone Celular")]
        public string TelefoneCelular { get; set; }
        [Display(Name = "E-mail")]
        public string Email { get; set; }
        [Display(Name = "Endereço")]
        public string Enderco {  get; set; }

        //public string FotoUuario { get; set; } = string.Empty;
        public ICollection<Tarefa> Tarefas { get; } = new List<Tarefa>();
    }
}
