using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

public class GerenciadorDeTarefas
{
    private readonly List<Tarefa> _tarefas;

    private readonly string _arquivoDados = "tarefas.json";

    private int _proximoId = 1;

    public GerenciadorDeTarefas() 
    {
        _tarefas = new List<Tarefa>();
    }

    public async Task IniciarAsync()
    {
        await CarregarTarefasAsync();


        bool executando = true;
        while (executando)
        {
            ExibirMenu();
            var opcao = Console.ReadLine();

            try
            {
                executando = await ProcessarOpcaoAsync(opcao);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
                Console.WriteLine("Pressione Enter para continuar...");

                Console.ReadKey();
            }
        }
    }

    private async Task CarregarTarefasAsync()
    {
        if (File.Exists(_arquivoDados))
        {
            try
            {
                var json = await File.ReadAllTextAsync(_arquivoDados);
                var tarefas = JsonSerializer.Deserialize<List<Tarefa>>(json);

                if (tarefas != null)
                {
                    _tarefas.AddRange(tarefas);
                    _proximoId = _tarefas.Any() ? _tarefas.Max(t => t.Id) + 1 : 1;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar tarefas: {ex.Message}");
            
            }
        }
    }

    private void ExibirMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Gerenciador de Tarefas ===");
        Console.WriteLine("1. Adicionar Tarefa");
        Console.WriteLine("2. Listar Tarefas");
        Console.WriteLine("3. Atualizar Status");
        Console.WriteLine("4. Buscar Tarefa");
        Console.WriteLine("5. Remover Tarefas");
        Console.WriteLine("6. Estatisticas");
        Console.WriteLine("7. Exportar Relatorio");
        Console.WriteLine("0. Sair");
        Console.Write("\nEscolha uma opção: ");
    }

    private async Task<bool> ProcessarOpcaoAsync(string? opcao)
    {
        switch (opcao)
        {
            case "1":
               await AdicionarTarefaAsync();
                break;
            case "2":
                ListarTarefas();
                break;
            case "3":
                await AtualizarStatusAsync();
                break;
            case "4":
                BuscarTarefa();
                break;
            case "5":
                await RemoverTarefaAsync();
                break;
            case "6":
                ExibirEstatisticas();
                return false;
            case "7":
                await ExportarRelatorioAsync();
                break;
            case "0":
                    await SalvarTarefasAsync();
                    Console.WriteLine("Saindo...");
                    return false;
            default:
                Console.WriteLine("Opção inválida. Tente novamente.");
                Console.WriteLine("Pressione Enter para continuar...");
                Console.ReadKey();
                break;
        }
        
        if (opcao != "0")
        {
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        return true;

    }

    private async Task SalvarTarefasAsync()
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(_tarefas, options);
            await File.WriteAllTextAsync(_arquivoDados, json);

        }
        catch(Exception ex)
        {
            Console.WriteLine($"Erro ao salvar tarefas: {ex.Message}");
        }
    }

    private async Task ExportarRelatorioAsync()
    {
        Console.Clear();
        Console.WriteLine("=== Exportar Relatório de Tarefas ===");

        var nomeArquivo = $"relatorio_tarefas_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

        using (var writer = new StreamWriter(nomeArquivo))
        {
            await writer.WriteLineAsync("RELATORIO DE TAREFAS");
            await writer.WriteLineAsync($"Gerado em: {DateTime.Now:dd/mm/yyyy HH:mm}");
            await writer.WriteLineAsync(new string('=', 50));


            foreach (var status in Enum.GetValues<StatusTarefa>())
            {
                var tarefasStatus = _tarefas.Where(t => t.Status == status);

                if(tarefasStatus.Any())
                {
                    await writer.WriteLineAsync($"{status.ToString().ToUpper()}");
                    foreach (var tarefa in tarefasStatus.OrderByDescending(t => t.Prioridade))
                    {
                        await writer.WriteLineAsync($"[{tarefa.Id}] {tarefa.Titulo}");
                        if (!string.IsNullOrWhiteSpace(tarefa.Descricao))
                        {
                            await writer.WriteLineAsync($"{tarefa.Descricao}");
                        }
                    }
                }
            }
        }
    }

    private void ExibirEstatisticas()
    {
        Console.Clear();
        Console.WriteLine("=== Estatísticas de Tarefas ===");

        if(!_tarefas.Any())
        { 
            Console.WriteLine("Nenhuma Tarefa para analise!");
            return;
        }

        Console.WriteLine($"Total de tarefas: {_tarefas.Count}");
        Console.WriteLine($"Concluídas: {_tarefas.Count(t => t.Status == StatusTarefa.Concluida)}");
        Console.WriteLine($"Em andamento: {_tarefas.Count(t => t.Status == StatusTarefa.EmProgresso)}");
        Console.WriteLine($"Pendentes: {_tarefas.Count(t => t.Status == StatusTarefa.Pendente)}");
        Console.WriteLine($"Canceladas: {_tarefas.Count(t => t.Status == StatusTarefa.Cancelada)}");

        var taxaConclusao = _tarefas.Any() ?
            (_tarefas.Count(t => t.Status == StatusTarefa.Concluida) * 100.0 / _tarefas.Count) : 0;

        Console.WriteLine($"🏆 Taxa de Conclusão: {taxaConclusao:F1}%");

        Console.WriteLine("\nTarefas por Prioridade: ");
        var porPrioridade = _tarefas
            .GroupBy(t => t.Prioridade)
            .OrderByDescending(g => g.Key);
        foreach (var grupo in porPrioridade)
        {
            Console.WriteLine($"{grupo.Key}: {grupo.Count()} tarefa(s)");
        }

        var topTags = _tarefas
            .SelectMany(t => t.Tags)
            .GroupBy(tag => tag)
            .OrderByDescending(g => g.Count())
            .Take(5);

        if (topTags.Any()) 
        {
            Console.WriteLine("\nTop 5 Tags: ");
            foreach (var tag in topTags)
            {
                Console.WriteLine($"{tag.Key}: {tag.Count()} uso(s)");
            }
        }


    }

    private async Task RemoverTarefaAsync()
    {
        Console.Clear();
        Console.WriteLine("=== Remover Tarefa ===");

        Console.Write("Digite o ID da tarefa a ser removida: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            throw new ArgumentException("ID invalido!");
        }

        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);
        if (tarefa == null)
        {
            throw new KeyNotFoundException($"Tarefa do #{id} não encontrada!");
        }

        Console.Write($"\nTarefa: {tarefa.Titulo}");
        Console.Write("Confirma exclusão: (S/N): ");

        if (Console.ReadLine().ToUpper() == "S")
        {
            _tarefas.Remove(tarefa);
            await SalvarTarefasAsync();
            Console.WriteLine($"\n✅ Tarefa #{id} removida com sucesso!");
        }else
        {

            Console.WriteLine("\nOperação cancelada pelo usuário.");
        }

        
    }

    private void BuscarTarefa()
    {
        Console.Clear();
        Console.WriteLine("=== Buscar Tarefa ===");

        Console.Write("Digite o termo de busca: ");


        var termo = Console.ReadLine()?.ToLower() ?? string.Empty;

        var resultado = _tarefas.Where(t =>
            t.Titulo.ToLower().Contains(termo) ||
            t.Descricao.ToLower().Contains(termo) ||
            t.Tags.Any(tag => tag.ToLower().Contains(termo))
        ).ToList();

        if (!resultado.Any())
        {
            Console.WriteLine($"Nenhuma tarefa com o termo '{termo}' encontrada");
            return;
        }

        Console.WriteLine($"\n{resultado.Count} tarefa(s) encontrada(s):\n");
        foreach (var tarefa in resultado)
        {
            Console.WriteLine(tarefa);
        }
    }

    private async Task AtualizarStatusAsync()
    {
        Console.Clear();
        Console.WriteLine("=== Atualizar Status da Tarefa ===");

        Console.Write("Digite o ID da tarefa: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            throw new ArgumentException("ID invalido");
        }


        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);

        if (tarefa == null)
        {
            throw new KeyNotFoundException($"Tarefa #{id} não encontrado!");
        }

        Console.WriteLine($"\nTarefa: {tarefa.Titulo}");
        Console.WriteLine($"Status da tarefa: {tarefa.Status}");

        Console.WriteLine("\nNovo Status: ");
        foreach (var status in Enum.GetValues<StatusTarefa>())
        {
            Console.WriteLine($"{(int)status}, {status}");
        }

        Console.Write("Escolha: ");
        if (int.TryParse(Console.ReadLine(), out int statusSelecionado))
        {
            Enum.IsDefined(typeof(StatusTarefa), statusSelecionado);
        }

        var novoStatus = (StatusTarefa)statusSelecionado;
        var statusAnterior = tarefa.Status;
        tarefa.Status = novoStatus;

        if (novoStatus == StatusTarefa.Concluida && statusAnterior != StatusTarefa.Concluida)
        {
            tarefa.DataConclusao = DateTime.Now;
        }

        await SalvarTarefasAsync();
        Console.WriteLine($"\n✅ Tarefa #{tarefa.Id} atualizada para {tarefa.Status} com sucesso!");
    }

    private void ListarTarefas()
    {
        Console.Clear();
        Console.WriteLine("=== Lista de Tarefas ===");


        if (_tarefas.Count == 0)
        {
            Console.WriteLine("📪 Nenhuma tarefa cadastrada");
            return;
        }

        var tarefasAgrupadas = _tarefas
            .GroupBy(t => t.Status)
            .OrderBy(g => g.Key);

        foreach (var grupo in tarefasAgrupadas)
        {
            Console.WriteLine($"\n {grupo.Key} ({grupo.Count()}): ");
            Console.WriteLine(new string('-', 30));

            foreach (var tarefa in grupo.OrderByDescending(t => t.Prioridade))
            {
                var simboloPrioridade = tarefa.Prioridade switch
                {
                    PrioridadeTarefa.Urgente => "🔴",
                    PrioridadeTarefa.Alta => "🟠",
                    PrioridadeTarefa.Media => "🟡",
                    _ => "🟢"
                };

                Console.WriteLine($"{simboloPrioridade} [{tarefa.Id:D3}] {tarefa.Titulo}");
                if (!string.IsNullOrWhiteSpace(tarefa.Descricao))
                {
                    Console.WriteLine($"{tarefa.Descricao}");
                }

                if (tarefa.Tags.Any())
                {
                    Console.WriteLine($"{string.Join(", ", tarefa.Tags)}");
                }

                if (tarefa.EstaAtrasada)
                {
                    Console.WriteLine(" ⚠ Atrasada");
                }
            }
        }
    }

    private async Task AdicionarTarefaAsync()
    {
        Console.Clear();
        Console.WriteLine("=== Adicionar Nova Tarefa ===");

        var tarefa = new Tarefa { Id = _proximoId++ };

        string? titulo;

        do
        {
            Console.Write("Titulo: ");
            titulo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(titulo))
            {
                Console.WriteLine("Titulo não pode ser vazio!");
            }

        }
        while (string.IsNullOrWhiteSpace(titulo));
        tarefa.Titulo = titulo!;

        Console.Write("Descrição: ");
        tarefa.Descricao = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("\nPrioridade: ");
        foreach (var prioridade in Enum.GetValues<PrioridadeTarefa>())
        {
            Console.WriteLine($"{(int)prioridade}. {prioridade}");
        }

        Console.Write("Escolha: ");

        if (int.TryParse(Console.ReadLine(), out int prioridadeEscolhida) && Enum.IsDefined(typeof(PrioridadeTarefa), prioridadeEscolhida))
        {
            tarefa.Prioridade = (PrioridadeTarefa)prioridadeEscolhida;
        }

        Console.Write("Tags (separadas por virgula): ");
        var tagsInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(tagsInput))
        {
            tarefa.Tags = tagsInput.Split(',')
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .ToList();
        }

        _tarefas.Add(tarefa);
        await SalvarTarefasAsync();


        Console.WriteLine($"\n✅ Tarefa #{tarefa.Id} adicionada com sucesso!");
    }
}