using TerraFormCSharp.Dominio;

namespace TerraFormCSharp.Servicos;

public interface IServicoMonitoramento
{
    Leitura RealizarLeitura(Horta horta, Sensor sensor);
    IReadOnlyList<Alerta> AvaliarAlertas(Horta horta);
}
