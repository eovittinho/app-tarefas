
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace app_tarefas.Models
{
    public class Tipo
    {
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [MinLength(2, ErrorMessage = "O nome deve ter pelo menos 2 caracteres.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "O campo Descrição é obrigatório.")]
    [MinLength(2, ErrorMessage = "A descrição deve ter pelo menos 2 caracteres.")]
    [MaxLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = null!;

        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    }
}
