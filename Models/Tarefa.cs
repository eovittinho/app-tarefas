
using System;
using System.ComponentModel.DataAnnotations;

namespace app_tarefas.Models
{
    public class Tarefa
    {
        [Key]
        public int Id { get; set; }

    [Required(ErrorMessage = "O campo Título é obrigatório.")]
    [MinLength(2, ErrorMessage = "O título deve ter pelo menos 2 caracteres.")]
    [MaxLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
    [Display(Name = "Título")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Descrição é obrigatório.")]
    [MinLength(5, ErrorMessage = "A descrição deve ter pelo menos 5 caracteres.")]
    [MaxLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Data de Criação")]
        public DateTime DataCriacao { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Data de Conclusão")]
        public DateTime? DataConclusao { get; set; }

    // Removido relacionamento com Tipo

    public bool Concluida { get; set; } = false;

    // Identificador do usuário dono da tarefa

    public Tarefa() { DataCriacao = DateTime.Now; }
    }
}
