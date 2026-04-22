using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AgendaFusoHorario
{
    class Compromisso
    {
        public string Titulo { get; set; }
        public DateTime DataHoraUtc { get; set; }

        public Compromisso(string titulo, DateTime dataHoraUtc)
        {
            Titulo = titulo;
            DataHoraUtc = dataHoraUtc;
        }

        public override string ToString()
        {
            return $"{DataHoraUtc:yyyy-MM-dd HH:mm} UTC - {Titulo}";
        }
    }

    class Program
    {
        static List<Compromisso> compromissos = new List<Compromisso>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== AGENDA COM CONVERSOR DE FUSO HORÁRIO ===\n");

            bool sair = false;
            while (!sair)
            {
                ExibirMenu();
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarCompromisso();
                        break;
                    case "2":
                        ListarCompromissosDoDia();
                        break;
                    case "3":
                        ListarCompromissosPorData();
                        break;
                    case "4":
                        ListarTodosCompromissosUtc();
                        break;
                    case "5":
                        sair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }

                if (!sair)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("Encerrando aplicação...");
        }

        static void ExibirMenu()
        {
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Adicionar compromisso");
            Console.WriteLine("2 - Ver compromissos do dia (em um fuso específico)");
            Console.WriteLine("3 - Ver compromissos de uma data (em um fuso específico)");
            Console.WriteLine("4 - Listar todos (UTC)");
            Console.WriteLine("5 - Sair");
            Console.Write("Opção: ");
        }

        static void AdicionarCompromisso()
        {
            Console.WriteLine("\n--- ADICIONAR COMPROMISSO ---");

            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Data e hora local (formato: yyyy-MM-dd HH:mm): ");
            string dataHoraStr = Console.ReadLine();
            if (!DateTime.TryParseExact(dataHoraStr, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime dataHoraLocal))
            {
                Console.WriteLine("Formato de data/hora inválido.");
                return;
            }

            Console.Write("Fuso horário de origem (ex: E. South America Standard Time, UTC): ");
            string fusoId = Console.ReadLine();

            try
            {
                TimeZoneInfo fusoOrigem = TimeZoneInfo.FindSystemTimeZoneById(fusoId);

               
                DateTime dataHoraUtc = TimeZoneInfo.ConvertTimeToUtc(dataHoraLocal, fusoOrigem);

                compromissos.Add(new Compromisso(titulo, dataHoraUtc));
                Console.WriteLine("Compromisso adicionado com sucesso (armazenado em UTC).");
            }
            catch (TimeZoneNotFoundException)
            {
                Console.WriteLine("Fuso horário não encontrado. Use um ID válido do Windows.");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("ID do fuso horário inválido.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        static void ListarCompromissosDoDia()
        {
            Console.WriteLine("\n--- COMPROMISSOS DO DIA ---");

            Console.Write("Fuso horário para exibição (ex: E. South America Standard Time): ");
            string fusoId = Console.ReadLine();

            try
            {
                TimeZoneInfo fusoExibicao = TimeZoneInfo.FindSystemTimeZoneById(fusoId);
                DateTime agoraUtc = DateTime.UtcNow;
                DateTime agoraNoFuso = TimeZoneInfo.ConvertTimeFromUtc(agoraUtc, fusoExibicao);

                
                DateTime inicioDia = agoraNoFuso.Date;
                DateTime fimDia = inicioDia.AddDays(1);

                
                DateTime inicioUtc = TimeZoneInfo.ConvertTimeToUtc(inicioDia, fusoExibicao);
                DateTime fimUtc = TimeZoneInfo.ConvertTimeToUtc(fimDia, fusoExibicao);

                var compromissosDoDia = compromissos
                    .Where(c => c.DataHoraUtc >= inicioUtc && c.DataHoraUtc < fimUtc)
                    .OrderBy(c => c.DataHoraUtc)
                    .ToList();

                if (compromissosDoDia.Count == 0)
                {
                    Console.WriteLine($"Nenhum compromisso para {inicioDia:dd/MM/yyyy} no fuso {fusoId}.");
                }
                else
                {
                    Console.WriteLine($"Compromissos para {inicioDia:dd/MM/yyyy} no fuso {fusoId}:");
                    foreach (var comp in compromissosDoDia)
                    {
                        DateTime dataHoraNoFuso = TimeZoneInfo.ConvertTimeFromUtc(comp.DataHoraUtc, fusoExibicao);
                        Console.WriteLine($"  {dataHoraNoFuso:HH:mm} - {comp.Titulo}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        static void ListarCompromissosPorData()
        {
            Console.WriteLine("\n--- COMPROMISSOS POR DATA ESPECÍFICA ---");

            Console.Write("Data (formato: yyyy-MM-dd): ");
            string dataStr = Console.ReadLine();
            if (!DateTime.TryParseExact(dataStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime dataConsulta))
            {
                Console.WriteLine("Data inválida.");
                return;
            }

            Console.Write("Fuso horário para exibição (ex: E. South America Standard Time): ");
            string fusoId = Console.ReadLine();

            try
            {
                TimeZoneInfo fusoExibicao = TimeZoneInfo.FindSystemTimeZoneById(fusoId);

                
                DateTime inicioDia = dataConsulta.Date;
                DateTime fimDia = inicioDia.AddDays(1);

              
                DateTime inicioUtc = TimeZoneInfo.ConvertTimeToUtc(inicioDia, fusoExibicao);
                DateTime fimUtc = TimeZoneInfo.ConvertTimeToUtc(fimDia, fusoExibicao);

                var compromissosNaData = compromissos
                    .Where(c => c.DataHoraUtc >= inicioUtc && c.DataHoraUtc < fimUtc)
                    .OrderBy(c => c.DataHoraUtc)
                    .ToList();

                if (compromissosNaData.Count == 0)
                {
                    Console.WriteLine($"Nenhum compromisso em {dataConsulta:dd/MM/yyyy} no fuso {fusoId}.");
                }
                else
                {
                    Console.WriteLine($"Compromissos em {dataConsulta:dd/MM/yyyy} no fuso {fusoId}:");
                    foreach (var comp in compromissosNaData)
                    {
                        DateTime dataHoraNoFuso = TimeZoneInfo.ConvertTimeFromUtc(comp.DataHoraUtc, fusoExibicao);
                        Console.WriteLine($"  {dataHoraNoFuso:HH:mm} - {comp.Titulo}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        static void ListarTodosCompromissosUtc()
        {
            Console.WriteLine("\n--- TODOS OS COMPROMISSOS (UTC) ---");
            if (compromissos.Count == 0)
            {
                Console.WriteLine("Nenhum compromisso cadastrado.");
                return;
            }

            foreach (var comp in compromissos.OrderBy(c => c.DataHoraUtc))
            {
                Console.WriteLine(comp);
            }
        }
    }
}