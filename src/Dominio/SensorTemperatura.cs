namespace TerraFormCSharp.Dominio;

public class SensorTemperatura : Sensor
{
    private readonly double temperaturaBase;

    public SensorTemperatura(string id, double temperaturaBase = 22.0) : base(id)
    {
        this.temperaturaBase = temperaturaBase;
    }

    public override Leitura Ler(Horta horta)
    {
        UltimaLeitura = DateTime.Now;
        // temperatura simulada com base em O2 disponivel
        var temperatura = temperaturaBase + (horta.NivelO2 / 100.0);
        return new Leitura(Id, UltimaLeitura, $"temperatura: {temperatura:F1}C", temperatura);
    }
}
