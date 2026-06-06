using Microsoft.Extensions.DependencyInjection;
using TerraFormCSharp.Dominio;
using TerraFormCSharp.Excecoes;
using TerraFormCSharp.Servicos;

namespace TerraFormCSharp;

public class Program
{
    public static void Main(string[] args)
    {
        // composition root - configura DI
        var provider = ConfigurarServicos();
        var monitoramento = provider.GetRequiredService<IServicoMonitoramento>();
        var repositorio = provider.GetRequiredService<IRepositorioLog>();

        // seed em memoria
        var planetas = CarregarPlanetas();
        var hortas = CarregarHortas();
        var sensores = CarregarSensores();

        ExibirCabecalho();

        var executando = true;
        while (executando)
        {
            ExibirMenu();
            var opcao = Console.ReadLine()?.Trim();

            try
            {
                switch (opcao)
                {
                    case "1":
                        ListarEstufas(planetas, hortas);
                        break;
                    case "2":
                        RealizarLeitura(hortas, sensores, monitoramento);
                        break;
                    case "3":
                        AplicarComposto(hortas, repositorio);
                        break;
                    case "4":
                        ConsultarHistorico(repositorio);
                        break;
                    case "5":
                        ListarAlertas(hortas, monitoramento);
                        break;
                    case "6":
                        ReabastecerEstoque(hortas, repositorio);
                        break;
                    case "0":
                        Console.WriteLine("\nencerrando TerraForm Control. uptime preservado.");
                        executando = false;
                        break;
                    default:
                        Console.WriteLine("opcao invalida");
                        break;
                }
            }
            catch (EstoqueInsuficienteException ex)
            {
                Console.WriteLine($"\n[ERRO operacional] {ex.Message}");
            }
            catch (LeituraInvalidaException ex)
            {
                Console.WriteLine($"\n[ERRO sensor] {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n[ERRO argumento] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("\n[ERRO] formato de entrada invalido");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\n[ERRO IO] {ex.Message}");
            }
            catch (Exception ex)
            {
                // catch-all - sistemas criticos espaciais nao podem quebrar abruptamente
                Console.WriteLine($"\n[ERRO inesperado] {ex.GetType().Name}: {ex.Message}");
            }

            if (executando)
            {
                Console.WriteLine("\npressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }

    private static ServiceProvider ConfigurarServicos()
    {
        // arquivo de logs na pasta dados da raiz do projeto
        var caminhoLogs = Path.Combine(Directory.GetCurrentDirectory(), "dados", "logs.json");

        var services = new ServiceCollection();
        services.AddSingleton<IRepositorioLog>(_ => new RepositorioLogJson(caminhoLogs));
        services.AddSingleton<IServicoMonitoramento, ServicoMonitoramento>();
        return services.BuildServiceProvider();
    }

    private static List<Planeta> CarregarPlanetas() => new()
    {
        new Planeta("lua", "Lua", 0.17),
        new Planeta("marte", "Marte", 0.38),
        new Planeta("europa", "Europa", 0.13),
        new Planeta("tita", "Tita", 0.14),
        new Planeta("terra", "Terra", 1.00)
    };

    private static List<Horta> CarregarHortas() => new()
    {
        new Horta("lua-01", "Selene-01", "lua", "alface", qualidadeSolo: 78, nivelO2: 21.0, umidade: 65),
        new Horta("marte-01", "Ares-01", "marte", "tomate", qualidadeSolo: 82, nivelO2: 20.5, umidade: 70),
        new Horta("europa-01", "Callisto-01", "europa", "soja", qualidadeSolo: 25, nivelO2: 19.8, umidade: 55, estoqueH2O: 15),
        new Horta("terra-01", "Terra-01", "terra", "trigo", qualidadeSolo: 90, nivelO2: 21.0, umidade: 60),
        new Horta("marte-02", "Ares-02", "marte", "batata", qualidadeSolo: 45, nivelO2: 15.2, umidade: 18, estoqueNH3: 10)
    };

    private static Dictionary<string, Sensor> CarregarSensores() => new()
    {
        ["solo"] = new SensorSolo("SS-01"),
        ["ar"] = new SensorAr("SA-01"),
        ["temperatura"] = new SensorTemperatura("ST-01")
    };

    private static void ExibirCabecalho()
    {
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("    TerraForm Control - Console");
        Console.WriteLine("    Estufas hermeticas no sistema solar");
        Console.WriteLine($"    Boot: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine("==================================================");
    }

    private static void ExibirMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--- menu principal ---");
        Console.WriteLine("1. listar estufas por planeta");
        Console.WriteLine("2. realizar leitura em estufa (sensor)");
        Console.WriteLine("3. aplicar composto (H2O / NH3)");
        Console.WriteLine("4. consultar historico por periodo");
        Console.WriteLine("5. listar alertas ativos");
        Console.WriteLine("6. reabastecer estoque");
        Console.WriteLine("0. sair");
        Console.Write("opcao: ");
    }

    private static void ListarEstufas(List<Planeta> planetas, List<Horta> hortas)
    {
        Console.WriteLine();
        foreach (var planeta in planetas)
        {
            Console.WriteLine($"[{planeta.Nome}] gravidade {planeta.Gravidade:F2}g - fator consumo {planeta.FatorConsumo:F3}");
            var dele = hortas.Where(h => h.PlanetaId == planeta.Id).ToList();
            if (dele.Count == 0)
            {
                Console.WriteLine("  (nenhuma estufa)");
                continue;
            }
            foreach (var h in dele)
            {
                Console.WriteLine($"  {h.Id,-12} {h.Nome,-15} ({h.Especie,-8}) | solo {h.QualidadeSolo,5:F0}% | O2 {h.NivelO2,5:F1}% | umidade {h.Umidade,5:F0}% | H2O {h.EstoqueH2O,5:F0}% | NH3 {h.EstoqueNH3,5:F0}%");
            }
            Console.WriteLine();
        }
    }

    private static void RealizarLeitura(List<Horta> hortas, Dictionary<string, Sensor> sensores, IServicoMonitoramento monitoramento)
    {
        var horta = SelecionarHorta(hortas);
        if (horta is null) return;

        Console.WriteLine("\nsensores disponiveis: solo, ar, temperatura");
        Console.Write("qual sensor? ");
        var tipo = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (!sensores.TryGetValue(tipo, out var sensor))
        {
            Console.WriteLine("sensor desconhecido");
            return;
        }

        // polimorfismo: sensor.Ler() despacha pra SensorSolo / SensorAr / SensorTemperatura
        var leitura = monitoramento.RealizarLeitura(horta, sensor);
        Console.WriteLine($"\n[{leitura.Quando:HH:mm:ss}] sensor {leitura.SensorId} ({sensor.GetType().Name}): {leitura.Descricao}");
    }

    private static void AplicarComposto(List<Horta> hortas, IRepositorioLog repositorio)
    {
        var horta = SelecionarHorta(hortas);
        if (horta is null) return;

        Console.WriteLine("\ncompostos: H2O (umidade + solo), NH3 (nitrogenio solo)");
        Console.Write("composto? ");
        var composto = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.Write("quantidade (1-50)? ");
        var qtdStr = Console.ReadLine()?.Trim() ?? "";
        if (!double.TryParse(qtdStr, out var qtd))
        {
            Console.WriteLine("quantidade invalida");
            return;
        }

        // pode lancar EstoqueInsuficienteException - tratada no menu
        switch (composto)
        {
            case "H2O":
                horta.AplicarH2O(qtd);
                Console.WriteLine($"OK: {qtd}% H2O aplicado em {horta.Nome}");
                break;
            case "NH3":
                horta.AplicarNH3(qtd);
                Console.WriteLine($"OK: {qtd}% NH3 aplicado em {horta.Nome}");
                break;
            default:
                Console.WriteLine("composto desconhecido");
                return;
        }

        repositorio.Salvar(new LogEntry
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8),
            Quando = DateTime.Now,
            Tipo = "aplicacao",
            PlanetaId = horta.PlanetaId,
            HortaId = horta.Id,
            Descricao = $"{composto} aplicado: {qtd}%"
        });

        Console.WriteLine($"  estado: solo {horta.QualidadeSolo:F0}% | umidade {horta.Umidade:F0}% | H2O {horta.EstoqueH2O:F0}% | NH3 {horta.EstoqueNH3:F0}%");
    }

    private static void ReabastecerEstoque(List<Horta> hortas, IRepositorioLog repositorio)
    {
        var horta = SelecionarHorta(hortas);
        if (horta is null) return;

        Console.Write("\ncomposto a reabastecer (H2O / NH3)? ");
        var composto = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.Write("quantidade (1-100)? ");
        var qtdStr = Console.ReadLine()?.Trim() ?? "";
        if (!double.TryParse(qtdStr, out var qtd))
        {
            Console.WriteLine("quantidade invalida");
            return;
        }

        horta.Reabastecer(composto, qtd);
        Console.WriteLine($"OK: estoque de {composto} reabastecido em {horta.Nome}");

        repositorio.Salvar(new LogEntry
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8),
            Quando = DateTime.Now,
            Tipo = "reabastecimento",
            PlanetaId = horta.PlanetaId,
            HortaId = horta.Id,
            Descricao = $"reabastecido {qtd}% de {composto}"
        });
    }

    private static void ConsultarHistorico(IRepositorioLog repositorio)
    {
        Console.Write("\ndias para tras (ex: 7)? ");
        var diasStr = Console.ReadLine()?.Trim() ?? "";
        if (!int.TryParse(diasStr, out var dias) || dias <= 0)
        {
            Console.WriteLine("valor invalido");
            return;
        }

        // filtro com DateTime
        var fim = DateTime.Now;
        var inicio = fim.AddDays(-dias);
        var logs = repositorio.ListarPorPeriodo(inicio, fim);

        Console.WriteLine($"\n=== historico {inicio:yyyy-MM-dd HH:mm} -> {fim:yyyy-MM-dd HH:mm} | {logs.Count} eventos ===");
        if (logs.Count == 0)
        {
            Console.WriteLine("(nenhum evento no periodo)");
            return;
        }

        foreach (var l in logs.OrderByDescending(x => x.Quando))
        {
            Console.WriteLine($"[{l.Quando:yyyy-MM-dd HH:mm:ss}] {l.Tipo,-15} {l.PlanetaId}/{l.HortaId,-10} - {l.Descricao}");
        }
    }

    private static void ListarAlertas(List<Horta> hortas, IServicoMonitoramento monitoramento)
    {
        Console.WriteLine("\n=== alertas ativos ===");
        var totalAlertas = 0;
        foreach (var h in hortas)
        {
            var alertas = monitoramento.AvaliarAlertas(h);
            if (alertas.Count == 0) continue;

            totalAlertas += alertas.Count;
            Console.WriteLine($"\n{h.Nome} ({h.PlanetaId}/{h.Id}):");
            foreach (var a in alertas)
            {
                // polimorfismo: ToString despacha pra AlertaAtencao ou AlertaCritico
                Console.WriteLine($"  {a}");
            }
        }
        if (totalAlertas == 0)
        {
            Console.WriteLine("(nenhum alerta ativo - todas as estufas estaveis)");
        }
        else
        {
            Console.WriteLine($"\ntotal: {totalAlertas} alertas em {hortas.Count} estufas monitoradas");
        }
    }

    private static Horta? SelecionarHorta(List<Horta> hortas)
    {
        Console.WriteLine("\nestufas disponiveis:");
        for (int i = 0; i < hortas.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {hortas[i].Id,-12} {hortas[i].Nome}");
        }
        Console.Write("escolha (numero): ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > hortas.Count)
        {
            Console.WriteLine("escolha invalida");
            return null;
        }
        return hortas[idx - 1];
    }
}
