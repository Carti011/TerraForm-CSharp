---
data: 2026-06-06
tags: [terraform, csharp, diagrama, fluxo]
---

# Fluxo do Sistema — TerraForm C#

Sistema de monitoramento de estufas hermeticas em planetas do sistema solar.
Console App em .NET 8, com injecao de dependencia, persistencia em arquivo JSON e tratamento de excecoes para sistemas criticos espaciais.

## Fluxo principal

```mermaid
flowchart TD
    Start([Inicio do aplicativo]) --> DI[Configura container DI<br/>IRepositorioLog + IServicoMonitoramento]
    DI --> Seed[Carrega seed de planetas e hortas em memoria]
    Seed --> Menu{Menu principal}

    Menu -->|1| Listar[Listar estufas por planeta]
    Menu -->|2| Ler[Realizar leitura em uma estufa<br/>chama Sensor.Ler polimorfico]
    Menu -->|3| Aplicar[Aplicar composto no solo ou ar<br/>pode lancar EstoqueInsuficienteException]
    Menu -->|4| Historico[Consultar historico por periodo<br/>filtro com DateTime]
    Menu -->|5| Alertas[Listar alertas ativos<br/>polimorfismo Alerta abstract]
    Menu -->|0| Fim([Encerra])

    Listar --> Menu
    Ler --> Persistir[Persiste LogEntry via<br/>IRepositorioLog.Salvar]
    Aplicar --> Persistir
    Persistir --> JSON[(dados/logs.json)]
    JSON --> Menu
    Historico --> Menu
    Alertas --> Menu

    Aplicar -.->|excecao| Trata[Try/catch no menu<br/>nao quebra o app]
    Trata --> Menu
```

## Hierarquia de classes — Sensor

```mermaid
classDiagram
    class Sensor {
        <<abstract>>
        +string Id
        +DateTime UltimaLeitura
        +Ler(Horta)* Leitura
        +Calibrar() void
    }
    class SensorSolo {
        +Ler(Horta) Leitura
    }
    class SensorAr {
        +Ler(Horta) Leitura
    }
    class SensorTemperatura {
        +Ler(Horta) Leitura
    }
    Sensor <|-- SensorSolo
    Sensor <|-- SensorAr
    Sensor <|-- SensorTemperatura
```

## Hierarquia de classes — Alerta

```mermaid
classDiagram
    class Alerta {
        <<abstract>>
        +string Mensagem
        +DateTime Criado
        +NivelGravidade() string*
    }
    class AlertaAtencao {
        +NivelGravidade() string
    }
    class AlertaCritico {
        +NivelGravidade() string
        +RequerAcaoImediata() bool
    }
    Alerta <|-- AlertaAtencao
    Alerta <|-- AlertaCritico
```

## Servicos e injecao de dependencia

```mermaid
classDiagram
    class IRepositorioLog {
        <<interface>>
        +Salvar(LogEntry) void
        +ListarTodos() List~LogEntry~
        +ListarPorPeriodo(DateTime, DateTime) List~LogEntry~
    }
    class IServicoMonitoramento {
        <<interface>>
        +RealizarLeitura(Horta, Sensor) Leitura
        +AvaliarAlertas(Horta) List~Alerta~
    }
    class RepositorioLogJson {
        -string caminho
        +Salvar(LogEntry)
        +ListarTodos()
        +ListarPorPeriodo()
    }
    class ServicoMonitoramento {
        -IRepositorioLog repositorio
        +RealizarLeitura()
        +AvaliarAlertas()
    }
    IRepositorioLog <|.. RepositorioLogJson
    IServicoMonitoramento <|.. ServicoMonitoramento
    ServicoMonitoramento --> IRepositorioLog : injetado
```
