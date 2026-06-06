# TerraForm Control - .NET 8 Console

Sistema de monitoramento operacional de estufas hermeticamente isoladas em planetas do sistema solar.
Console App em C# (.NET 8) entregue como parte da **Global Solution 1 - FIAP 2026**, matéria de Programação .NET.

---

## Integrantes - Turma 3ESPZ

| Nome | RM |
|---|---|
| Weslley Cardoso | 557927 |
| Fernando Navajas Moraes | 555080 |
| Gabriel Terra Lilla dos Santos | 554575 |
| José Guilherme Sipaúba Costa | 557274 |
| Bruna da Costa Candeias | 558938 |

---

## Motivação

Cultivar alimentos no espaço é um problema operacional crítico. Estufas hermeticamente isoladas em planetas como Lua, Marte, Europa e Titã precisam ser monitoradas continuamente — qualquer falha em níveis de O2, umidade ou qualidade do solo pode comprometer uma colheita inteira e, em casos críticos, exigir evacuação da instalação.

Este projeto é a **camada de controle em terminal** do sistema TerraForm, voltada para operadores agrícolas espaciais que precisam:

- Consultar o estado das estufas distribuídas em diferentes planetas
- Realizar leituras pontuais de sensores específicos
- Aplicar compostos químicos (H₂O, NH₃) no solo das estufas
- Reabastecer estoques operacionais
- Consultar histórico de operações por período
- Receber alertas classificados por gravidade (atenção / crítico com evacuação)

---

## Como se integra com a Global Solution

A **Global Solution TerraForm** é composta por múltiplas camadas que compartilham o mesmo domínio:

| Camada | Tecnologia | Papel |
|---|---|---|
| Mobile | React Native + Expo | Interface visual rica para o operador no campo |
| Back-end principal | Java + Spring Boot | API REST que centraliza o estado das estufas |
| Cibersegurança | Análise de vulnerabilidades | Hardening da comunicação entre camadas |
| **Console (este projeto)** | **C# + .NET 8** | **Painel de controle em terminal para operação em ambientes sem GUI** |

A modelagem deste Console reproduz fielmente as entidades do mobile (`Planeta`, `Horta`, `Sensor`, `Alerta`) e mantém **paridade conceitual** com o back-end Java — as mesmas premissas científicas (estufas isoladas, fator de gravidade `0.7 + g × 0.3`, reações químicas balanceadas) valem nas três camadas.

> Persistência local em arquivo JSON. Nenhuma chamada de rede neste projeto — o Console opera de forma autônoma para suportar cenários sem conectividade orbital.

---

## Pré-requisitos

- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/8.0))
- Sistema operacional: macOS, Linux ou Windows
- Terminal com suporte a UTF-8

```bash
# verificar instalação
dotnet --version    # esperado: 8.0.x
```

---

## Como rodar

```bash
# 1. Clone o repositório
git clone https://github.com/Carti011/TerraForm-CSharp.git
cd TerraForm-CSharp

# 2. Restaure as dependências e compile
dotnet restore
dotnet build

# 3. Execute
dotnet run
```

Ao iniciar, o sistema carrega 5 planetas e 5 estufas em memória e abre o menu principal:

```
==================================================
    TerraForm Control - Console
    Estufas hermeticas no sistema solar
    Boot: 2026-06-06 00:11:36
==================================================

--- menu principal ---
1. listar estufas por planeta
2. realizar leitura em estufa (sensor)
3. aplicar composto (H2O / NH3)
4. consultar historico por periodo
5. listar alertas ativos
6. reabastecer estoque
0. sair
opcao:
```

Os logs de operação são persistidos em `dados/logs.json` na raiz do projeto.

---

## Estrutura de pastas

```
TerraForm-CSharp/
├── TerraFormCSharp.csproj      # projeto .NET 8
├── Program.cs                  # composition root + DI + menu CLI
├── README.md
├── entrega.txt                 # dados da turma e link do repo
├── docs/
│   └── fluxo.md                # diagrama Mermaid de fluxo e classes
├── evidencias/
│   ├── input-demo.txt          # entrada da sessao automatizada
│   └── execucao-demo.txt       # saida completa da execucao
├── dados/
│   └── logs.json               # gerado em runtime - persistencia de logs
└── src/
    ├── Dominio/
    │   ├── Planeta.cs               # classe + CalculadoraGravidade estatica
    │   ├── Coordenada.cs            # struct
    │   ├── Horta.cs                 # partial class - estado
    │   ├── Horta.Operacoes.cs       # partial class - metodos
    │   ├── Sensor.cs                # abstract class + record Leitura
    │   ├── SensorSolo.cs            # herda Sensor
    │   ├── SensorAr.cs              # herda Sensor
    │   ├── SensorTemperatura.cs     # herda Sensor
    │   ├── Alerta.cs                # abstract class
    │   ├── AlertaAtencao.cs         # herda Alerta
    │   ├── AlertaCritico.cs         # herda Alerta + flag evacuacao
    │   └── LogEntry.cs              # entidade de log persistido
    ├── Excecoes/
    │   ├── EstoqueInsuficienteException.cs
    │   └── LeituraInvalidaException.cs
    └── Servicos/
        ├── IRepositorioLog.cs
        ├── RepositorioLogJson.cs        # implementacao com System.Text.Json
        ├── IServicoMonitoramento.cs
        └── ServicoMonitoramento.cs      # injeta IRepositorioLog
```

---

## Cobertura da rubrica

| Item | Pontos | Onde está implementado |
|---|---:|---|
| **Modelagem POO** (classes pub/static/privada, herança, polimorfismo) | 20 | `Sensor` abstract → `SensorSolo`, `SensorAr`, `SensorTemperatura`; `Alerta` abstract → `AlertaAtencao`, `AlertaCritico`; `CalculadoraGravidade` estática; campos privados em `RepositorioLogJson`, `ServicoMonitoramento`, `SensorTemperatura` |
| **Abstração + Interfaces + DI** | 20 | `IRepositorioLog`, `IServicoMonitoramento`; `Sensor` e `Alerta` abstratas; DI via `Microsoft.Extensions.DependencyInjection` no `Program.ConfigurarServicos()` |
| **Métodos + DateTime** | 15 | Modularização em métodos `static private` no `Program.cs`; `ConsultarHistorico()` filtra por `DateTime` com `AddDays(-n)`; `LogEntry.Quando`, `Sensor.UltimaLeitura`, `Horta.CriadoEm`/`AtualizadoEm` |
| **Tratamento de exceções** | 10 | `EstoqueInsuficienteException`, `LeituraInvalidaException`; bloco try/catch no menu captura específicas + catch-all (sistemas críticos espaciais não podem quebrar abruptamente) |
| **Structs e Partial** | 5 | `struct Coordenada` (planetaId + hortaId); `partial class Horta` dividido em `Horta.cs` e `Horta.Operacoes.cs` |
| **Organização** | 30 | Estrutura de pastas por responsabilidade; nomenclatura em pt-BR; este README; diagramas Mermaid em [docs/fluxo.md](docs/fluxo.md); evidências em [evidencias/](evidencias/) |

---

## Evidências de execução

A sessão de demonstração executa automaticamente os seguintes passos a partir de `evidencias/input-demo.txt`:

1. **Listar estufas por planeta** - mostra as 5 estufas em 4 planetas com seus estados iniciais
2. **Listar alertas ativos** - dispara polimorfismo de `AlertaAtencao` e `AlertaCritico [EVACUAR]` em `marte-02`
3. **Aplicar H₂O em Callisto-01 com qtd > estoque** - **dispara `EstoqueInsuficienteException`**, capturada como `[ERRO operacional]` sem crash
4. **Reabastecer Callisto-01** - normaliza o estoque
5. **Aplicar H₂O em Callisto-01** - operação bem-sucedida, log persistido
6. **Re-listar alertas** - confirma que solo melhorou após aplicação
7. **Leitura via `SensorSolo`** - polimorfismo: `Sensor.Ler()` despachado para `SensorSolo.Ler()`
8. **Consultar histórico de 1 dia** - filtro por `DateTime` retorna eventos persistidos
9. **Encerrar** - saída limpa

O output completo está em [evidencias/execucao-demo.txt](evidencias/execucao-demo.txt) e os logs persistidos em [dados/logs.json](dados/logs.json).

Para reproduzir:

```bash
dotnet run --no-restore < evidencias/input-demo.txt
```

---

## Diagramas

Diagramas de fluxo e hierarquia de classes em formato Mermaid: [docs/fluxo.md](docs/fluxo.md).

---

## Decisões de projeto

- **Console App em vez de WinForms/WPF** — a rubrica não pontua UI gráfica, e Console mantém portabilidade entre macOS, Linux e Windows.
- **Persistência em arquivo JSON** — `System.Text.Json` (built-in), sem necessidade de banco. Permite demonstrar exceções de IO (`IOException`, `JsonException`) naturalmente.
- **DI manual com `Microsoft.Extensions.DependencyInjection`** — em vez de `dotnet new worker` ou `Host.CreateDefaultBuilder`, mantém o `Program.cs` enxuto e explícito sobre o composition root.
- **Português em identificadores de domínio** — alinhado com a stack do back-end Java do projeto principal.

---

## Licença

Projeto acadêmico - FIAP Global Solution 1 - 2026.
