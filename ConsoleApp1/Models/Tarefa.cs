public class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public DateTime? DataConclusao { get; set; }

    public PrioridadeTarefa Prioridade { get; set; }

    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;

    public List<string> Tags { get; set; } = new();


    public bool EstaAtrasada => 
        Status != StatusTarefa.Concluida && DataConclusao.HasValue && DataConclusao.Value < DateTime.Now;


    public override string ToString()
    {
        return $"[{Id}] {Titulo} - {Status} - Prioridade: {Prioridade}";

    }


}