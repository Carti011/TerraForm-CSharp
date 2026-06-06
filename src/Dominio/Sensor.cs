namespace TerraFormCSharp.Dominio;

// classe abstrata - polimorfismo via override em SensorSolo, SensorAr, SensorTemperatura
public abstract class Sensor
{
    public string Id { get; }
    public DateTime UltimaLeitura { get; protected set; }

    protected Sensor(string id)
    {
        Id = id;
        UltimaLeitura = DateTime.MinValue;
    }

    public abstract Leitura Ler(Horta horta);

    public virtual void Calibrar()
    {
        UltimaLeitura = DateTime.Now;
    }
}

public record Leitura(string SensorId, DateTime Quando, string Descricao, double Valor);
