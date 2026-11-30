using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Transporte
{
    internal class Program
    {
        private static readonly ControleFrota sistema = new ControleFrota();
        static void Main(string[] args)
        {
            int opcao = -1;

            while (opcao != 0)
            {
                ExibirMenu();
                Console.Write("\nEscolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida. Digite um número de 0 a 9.");
                    continue;
                }

                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Encerrando o programa...");
                        break;
                    case 1:
                        OpcaoCadastrarVeiculo();
                        break;
                    case 2:
                        OpcaoCadastrarGaragem();
                        break;
                    case 3:
                        Console.WriteLine(sistema.IniciarJornada());
                        break;
                    case 4:
                        OpcaoEncerrarJornada();
                        break;
                    case 5:
                        OpcaoLiberarViagem();
                        break;
                    case 6:
                        OpcaoListarVeiculosGaragem();
                        break;
                    case 7:
                        OpcaoInformarQtdeViagens();
                        break;
                    case 8:
                        OpcaoListarViagens();
                        break;
                    case 9:
                        OpcaoInformarQtdePassageiros();
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }

        static void ExibirMenu()
        {
            string status = sistema.JornadaIniciada ? "EM ANDAMENTO" : "ENCERRADA";
            Console.WriteLine("\n==========================================");
            Console.WriteLine($"   PROJETO TRANSPORTE | Jornada: {status}");
            Console.WriteLine("==========================================");
            Console.WriteLine("0. Finalizar");
            Console.WriteLine("1. Cadastrar veículo");
            Console.WriteLine("2. Cadastrar garagem");
            Console.WriteLine("3. Iniciar jornada");
            Console.WriteLine("4. Encerrar jornada");
            Console.WriteLine("5. Liberar viagem (origem -> destino)");
            Console.WriteLine("6. Listar veículos em determinada garagem");
            Console.WriteLine("7. Informar quantidade de viagens (origem -> destino)");
            Console.WriteLine("8. Listar viagens efetuadas (origem -> destino)");
            Console.WriteLine("9. Informar quantidade de passageiros transportados (origem -> destino)");
        }

        static void ExibirGaragens()
        {
            Console.WriteLine("Garagens disponíveis:");
            foreach (var g in sistema.Garagens)
                Console.WriteLine($"  {g}");
        }

        static int LerInteiro(string mensagem)
        {
            Console.Write(mensagem);
            int.TryParse(Console.ReadLine(), out int valor);
            return valor;
        }

        static void OpcaoCadastrarVeiculo()
        {
            if (sistema.JornadaIniciada)
            {
                Console.WriteLine("Cadastro bloqueado: encerre a jornada diária antes de cadastrar veículos.");
                return;
            }

            Console.Write("Placa do veículo: ");
            string placa = Console.ReadLine();
            int lotacao = LerInteiro("Capacidade (lotação de passageiros): ");

            if (sistema.CadastrarVeiculo(placa, lotacao))
                Console.WriteLine("Veículo cadastrado com sucesso!");
            else
                Console.WriteLine("Dados inválidos. Verifique a placa e a lotação.");
        }

        static void OpcaoCadastrarGaragem()
        {
            if (sistema.JornadaIniciada)
            {
                Console.WriteLine("Cadastro bloqueado: encerre a jornada diária antes de cadastrar garagens.");
                return;
            }

            Console.Write("Nome/Local da garagem (ex: Viracopos): ");
            string local = Console.ReadLine();

            if (sistema.CadastrarGaragem(local))
                Console.WriteLine("Garagem cadastrada com sucesso!");
            else
                Console.WriteLine("Nome de garagem inválido.");
        }

        static void OpcaoEncerrarJornada()
        {
            var relatorio = sistema.EncerrarJornada();
            if (relatorio == null)
            {
                Console.WriteLine("Nenhuma jornada está ativa no momento.");
                return;
            }

            Console.WriteLine("=== RELATÓRIO DE ENCERRAMENTO DA JORNADA ===");
            foreach (var linha in relatorio)
                Console.WriteLine(linha);

            Console.WriteLine("Ocorrências de viagens limpas e jornada encerrada.");
        }

        static void OpcaoLiberarViagem()
        {
            ExibirGaragens();
            int idOrigem = LerInteiro("ID da garagem de origem: ");
            int idDestino = LerInteiro("ID da garagem de destino: ");
            Console.WriteLine(sistema.LiberarViagem(idOrigem, idDestino));
        }

        static void OpcaoListarVeiculosGaragem()
        {
            ExibirGaragens();
            int idGaragem = LerInteiro("ID da garagem: ");
            var garagem = sistema.BuscarGaragem(idGaragem);

            if (garagem == null)
            {
                Console.WriteLine("Garagem não encontrada.");
                return;
            }

            Console.WriteLine($"\n{garagem}");
            Console.WriteLine($"Quantidade de veículos: {garagem.QtdeDeVeiculos()}");
            Console.WriteLine($"Potencial de transporte: {garagem.PotencialDeTransporte()} passageiros");

            if (garagem.QtdeDeVeiculos() == 0)
            {
                Console.WriteLine("Nenhum veículo estacionado.");
                return;
            }

            Console.WriteLine("Ordem de saída (topo -> fundo da pilha):");
            foreach (var v in garagem.Veiculos)
                Console.WriteLine($"  - {v}");
        }

        static void OpcaoInformarQtdeViagens()
        {
            ExibirGaragens();
            int idOrigem = LerInteiro("ID da garagem de origem: ");
            int idDestino = LerInteiro("ID da garagem de destino: ");
            int qtde = sistema.QtdeViagens(idOrigem, idDestino);
            Console.WriteLine($"Total de viagens efetuadas nesse trajeto: {qtde}");
        }

        static void OpcaoListarViagens()
        {
            ExibirGaragens();
            int idOrigem = LerInteiro("ID da garagem de origem: ");
            int idDestino = LerInteiro("ID da garagem de destino: ");
            var lista = sistema.ConsultarViagens(idOrigem, idDestino);

            if (lista.Count == 0)
            {
                Console.WriteLine("Nenhuma viagem registrada para este trajeto na jornada atual.");
                return;
            }

            Console.WriteLine($"\nViagens efetuadas ({lista.Count}):");
            foreach (var viagem in lista)
                Console.WriteLine($"  - {viagem}");
        }

        static void OpcaoInformarQtdePassageiros()
        {
            ExibirGaragens();
            int idOrigem = LerInteiro("ID da garagem de origem: ");
            int idDestino = LerInteiro("ID da garagem de destino: ");
            int total = sistema.QtdePassageiros(idOrigem, idDestino);
            Console.WriteLine($"Total de passageiros transportados nesse trajeto: {total}");
        }
    }
}
