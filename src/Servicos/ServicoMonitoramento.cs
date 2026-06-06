using TerraFormCSharp.Dominio;
using TerraFormCSharp.Excecoes;

namespace TerraFormCSharp.Servicos;

public class ServicoMonitoramento : IServicoMonitoramento
{
    private readonly IRepositorioLog repositorio;

    // injecao de dependencia via construtor
    public ServicoMonitoramento(IRepositorioLog repositorio)
    {
        this.repositorio = repositorio;
    }

    public Leitura RealizarLeitura(Horta horta, Sensor sensor)
    {
        if (horta is null) throw new ArgumentNullException(nameof(horta));
        if (sensor is null) throw new ArgumentNullException(nameof(sensor));

        var leitura = sensor.Ler(horta);

        if (double.IsNaN(leitura.Valor) || double.IsInfinity(leitura.Valor))
            throw new LeituraInvalidaException(sensor.Id, "valor NaN ou infinito");

        // persistir leitura como log
        var entrada = new LogEntry
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8),
            Quando = leitura.Quando,
            Tipo = "leitura",
            PlanetaId = horta.PlanetaId,
            HortaId = horta.Id,
            Descricao = leitura.Descricao
        };
        repositorio.Salvar(entrada);

        return leitura;
    }

    public IReadOnlyList<Alerta> AvaliarAlertas(Horta horta)
    {
        if (horta is null) throw new ArgumentNullException(nameof(horta));

        var alertas = new List<Alerta>();

        // umidade
        if (horta.Umidade < 20)
            alertas.Add(new AlertaCritico($"umidade muito baixa ({horta.Umidade:F1}%)", horta.Localizacao));
        else if (horta.Umidade < 40)
            alertas.Add(new AlertaAtencao($"umidade baixa ({horta.Umidade:F1}%)", horta.Localizacao));

        // qualidade do solo
        if (horta.QualidadeSolo < 30)
            alertas.Add(new AlertaCritico($"qualidade do solo critica ({horta.QualidadeSolo:F1}%)", horta.Localizacao));
        else if (horta.QualidadeSolo < 50)
            alertas.Add(new AlertaAtencao($"qualidade do solo baixa ({horta.QualidadeSolo:F1}%)", horta.Localizacao));

        // O2 - evacuacao quando critico
        if (horta.NivelO2 < 16)
            alertas.Add(new AlertaCritico($"nivel de O2 critico ({horta.NivelO2:F1}%)", horta.Localizacao, requerEvacuacao: true));
        else if (horta.NivelO2 < 19)
            alertas.Add(new AlertaAtencao($"O2 baixo ({horta.NivelO2:F1}%)", horta.Localizacao));

        // estoques
        if (horta.EstoqueH2O < 20)
            alertas.Add(new AlertaAtencao($"estoque de H2O baixo ({horta.EstoqueH2O:F1}%)", horta.Localizacao));
        if (horta.EstoqueNH3 < 20)
            alertas.Add(new AlertaAtencao($"estoque de NH3 baixo ({horta.EstoqueNH3:F1}%)", horta.Localizacao));

        return alertas;
    }
}
