using System;

namespace ProjetoTCL.Models
{
    public class TarefaModel
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Descricao { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public StatusTarefaModel Status { get; set; } = StatusTarefaModel.Pendente;
    }

    public enum StatusTarefaModel
    {
        Pendente,
        EmAndamento,
        Concluida
    }
}