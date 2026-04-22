# Agenda com Conversor de Fuso Horário

Uma aplicação de console em C# para gerenciar compromissos com suporte a múltiplos fusos horários. Os compromissos são armazenados internamente em **UTC** e exibidos no fuso horário desejado pelo usuário, utilizando os identificadores de fuso do Windows.

---

## Nomes e RM

- Matheus Taylor, RM556211 (3ESPF)
- Henrique maldonado, RM557270

---

## Funcionalidades

- **Adicionar compromisso**  
  Informe título, data/hora local e o fuso de origem. O sistema converte e armazena a data/hora em UTC.

- **Visualizar compromissos do dia atual**  
  Escolha um fuso horário para exibição e veja todos os compromissos do dia corrente nesse fuso.

- **Consultar compromissos por data específica**  
  Informe uma data e um fuso para listar os compromissos daquele dia convertidos para o fuso escolhido.

- **Listar todos os compromissos (UTC)**  
  Exibe a lista completa de compromissos ordenada pela data/hora UTC.

- **Interface simples via console**  
  Menu interativo com opções numeradas e tratamento de erros básicos.

---

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (versão 5.0 ou superior recomendada)
- Sistema operacional **Windows** (os IDs de fuso horário utilizados são específicos do Windows, como `E. South America Standard Time`)

> *Em ambientes Linux/macOS, é possível adaptar o código para utilizar identificadores IANA (`America/Sao_Paulo`, etc.) com a biblioteca `TimeZoneConverter`.*

---

## Como executar

1. Clone ou baixe este repositório.
2. Navegue até a pasta do projeto onde está o arquivo `Program.cs`.
3. Execute o comando:

```bash
dotnet run
```

4. Siga as instruções no console para interagir com a agenda.

## Exemplos de Uso

### Adicionar um compromisso


```text
Opção: 1
Título: Reunião de Projeto
Data e hora local (formato: yyyy-MM-dd HH:mm): 2026-04-23 14:30
Fuso horário de origem (ex: E. South America Standard Time, UTC): E. South America Standard Time
```

Resultado: o compromisso será armazenado em UTC e confirmado com a mensagem de sucesso.

### Listar compromissos do dia em outro fuso

```text
Opção: 2
Fuso horário para exibição (ex: E. South America Standard Time): UTC
```

Serão exibidos os compromissos do dia atual convertidos para UTC.

### Consultar por data específica

```text
Opção: 3
Data (formato: yyyy-MM-dd): 2026-04-25
Fuso horário para exibição: E. South America Standard Time
```

A aplicação lista os compromissos da data informada no fuso brasileiro (horário de Brasília).

---

## Fusos Horários Comuns (Windows)

| Descrição                    | ID do Windows                         |
|------------------------------|---------------------------------------|
| Horário de Brasília          | `E. South America Standard Time`      |
| Horário de verão do Pacífico | `Pacific Standard Time`               |
| Horário Universal Coordenado | `UTC`                                 |
| Horário da Europa Ocidental  | `W. Europe Standard Time`             |
| Horário do Japão             | `Tokyo Standard Time`                 |

Para obter a lista completa de fusos disponíveis no sistema, execute no PowerShell:

```powershell
[System.TimeZoneInfo]::GetSystemTimeZones() | Select-Object Id, DisplayName
```

---

## Observações

- Os dados são armazenados **apenas em memória** durante a execução do programa. Ao encerrar, todos os compromissos são perdidos.
- O formato de entrada de data/hora é **`yyyy-MM-dd HH:mm`** (ex: `2026-04-22 09:30`).
- A aplicação utiliza `Console.OutputEncoding = UTF8` para garantir a exibição correta de caracteres acentuados.

---

## Possíveis Melhorias Futuras

- Persistência em arquivo (JSON, SQLite).
- Suporte a identificadores IANA para compatibilidade com Linux/macOS.
- Edição e exclusão de compromissos.
- Conversão automática de horário de verão (já tratada pelo `TimeZoneInfo`).
- Interface gráfica (WinForms, WPF ou console interativo com `Spectre.Console`).

---

