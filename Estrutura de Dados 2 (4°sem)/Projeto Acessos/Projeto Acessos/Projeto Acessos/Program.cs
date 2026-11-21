using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Acessos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cadastro cadastro = new Cadastro();

            // Carga dos dados ao iniciar a aplicação
            cadastro.Download();
            Console.WriteLine("Dados carregados com sucesso.\n");

            int opcao;
            do
            {
                ExibirMenu();
                Console.Write("Escolha uma opção: ");
                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    opcao = -1;
                }

                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        cadastro.Upload();
                        Console.WriteLine("Dados salvos com sucesso. Encerrando...");
                        break;

                    case 1:
                        CadastrarAmbiente(cadastro);
                        break;

                    case 2:
                        ConsultarAmbiente(cadastro);
                        break;

                    case 3:
                        ExcluirAmbiente(cadastro);
                        break;

                    case 4:
                        CadastrarUsuario(cadastro);
                        break;

                    case 5:
                        ConsultarUsuario(cadastro);
                        break;

                    case 6:
                        ExcluirUsuario(cadastro);
                        break;

                    case 7:
                        ConcederPermissaoMenu(cadastro);
                        break;

                    case 8:
                        RevogarPermissaoMenu(cadastro);
                        break;

                    case 9:
                        RegistrarAcessoMenu(cadastro);
                        break;

                    case 10:
                        ConsultarLogsMenu(cadastro);
                        break;

                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }

                Console.WriteLine("\n----------------------------------------\n");

            } while (opcao != 0);
        }

        static void ExibirMenu()
        {
            Console.WriteLine("=== CONTROLE DE ACESSOS ===");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Cadastrar ambiente");
            Console.WriteLine("2. Consultar ambiente");
            Console.WriteLine("3. Excluir ambiente");
            Console.WriteLine("4. Cadastrar usuário");
            Console.WriteLine("5. Consultar usuário");
            Console.WriteLine("6. Excluir usuário");
            Console.WriteLine("7. Conceder permissão de acesso ao usuário");
            Console.WriteLine("8. Revogar permissão de acesso ao usuário");
            Console.WriteLine("9. Registrar acesso");
            Console.WriteLine("10. Consultar logs de acesso");
        }

        static void CadastrarAmbiente(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            if (cadastro.PesquisarAmbientePorId(id) != null)
            {
                Console.WriteLine("Já existe um ambiente com esse ID.");
                return;
            }

            Console.Write("Nome do ambiente: ");
            string nome = Console.ReadLine()?.Trim() ?? "";

            cadastro.AdicionarAmbiente(new Ambiente(id, nome));
            Console.WriteLine("Ambiente cadastrado com sucesso!");
        }

        static void ConsultarAmbiente(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Ambiente amb = cadastro.PesquisarAmbientePorId(id);
            if (amb == null)
                Console.WriteLine("Ambiente não encontrado.");
            else
                Console.WriteLine(amb.ToString());
        }

        static void ExcluirAmbiente(Cadastro cadastro)
        {
            Console.Write("ID do ambiente a excluir: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Ambiente amb = cadastro.PesquisarAmbientePorId(id);
            bool removido = cadastro.RemoverAmbiente(amb);
            Console.WriteLine(removido ? "Ambiente excluído com sucesso!" : "Não foi possível excluir o ambiente.");
        }

        static void CadastrarUsuario(Cadastro cadastro)
        {
            Console.Write("ID do usuário: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            if (cadastro.PesquisarUsuarioPorId(id) != null)
            {
                Console.WriteLine("Já existe um usuário com esse ID.");
                return;
            }

            Console.Write("Nome do usuário: ");
            string nome = Console.ReadLine()?.Trim() ?? "";

            cadastro.AdicionarUsuario(new Usuario(id, nome));
            Console.WriteLine("Usuário cadastrado com sucesso!");
        }

        static void ConsultarUsuario(Cadastro cadastro)
        {
            Console.Write("ID do usuário: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Usuario usr = cadastro.PesquisarUsuarioPorId(id);
            if (usr == null)
                Console.WriteLine("Usuário não encontrado.");
            else
                Console.WriteLine(usr.ToString());
        }

        static void ExcluirUsuario(Cadastro cadastro)
        {
            Console.Write("ID do usuário a excluir: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Usuario usr = cadastro.PesquisarUsuarioPorId(id);
            bool removido = cadastro.RemoverUsuario(usr);
            Console.WriteLine(removido
                ? "Usuário excluído com sucesso!"
                : "Não foi possível excluir o usuário (verifique se ele existe ou se ainda possui permissões).");
        }

        static void ConcederPermissaoMenu(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            int.TryParse(Console.ReadLine(), out int idAmb);
            Console.Write("ID do usuário: ");
            int.TryParse(Console.ReadLine(), out int idUsr);

            Ambiente amb = cadastro.PesquisarAmbientePorId(idAmb);
            Usuario usr = cadastro.PesquisarUsuarioPorId(idUsr);

            if (amb == null || usr == null)
            {
                Console.WriteLine("Ambiente ou usuário não encontrado.");
                return;
            }

            bool concedida = usr.ConcederPermissao(amb);
            Console.WriteLine(concedida
                ? "Permissão concedida com sucesso!"
                : "O usuário já possui permissão para este ambiente.");
        }

        static void RevogarPermissaoMenu(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            int.TryParse(Console.ReadLine(), out int idAmb);
            Console.Write("ID do usuário: ");
            int.TryParse(Console.ReadLine(), out int idUsr);

            Ambiente amb = cadastro.PesquisarAmbientePorId(idAmb);
            Usuario usr = cadastro.PesquisarUsuarioPorId(idUsr);

            if (amb == null || usr == null)
            {
                Console.WriteLine("Ambiente ou usuário não encontrado.");
                return;
            }

            bool revogada = usr.RevogarPermissao(amb);
            Console.WriteLine(revogada
                ? "Permissão revogada com sucesso!"
                : "O usuário não possuía permissão para este ambiente.");
        }

        static void RegistrarAcessoMenu(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            int.TryParse(Console.ReadLine(), out int idAmb);
            Console.Write("ID do usuário: ");
            int.TryParse(Console.ReadLine(), out int idUsr);

            Ambiente amb = cadastro.PesquisarAmbientePorId(idAmb);
            Usuario usr = cadastro.PesquisarUsuarioPorId(idUsr);

            if (amb == null || usr == null)
            {
                Console.WriteLine("Ambiente ou usuário não encontrado.");
                return;
            }

            bool autorizado = usr.PossuiPermissao(amb);
            Log log = new Log(DateTime.Now, usr, autorizado);
            amb.RegistrarLog(log);

            Console.WriteLine(autorizado
                ? $"Acesso AUTORIZADO para {usr.Nome} em {amb.Nome}."
                : $"Acesso NEGADO para {usr.Nome} em {amb.Nome}.");
        }

        static void ConsultarLogsMenu(Cadastro cadastro)
        {
            Console.Write("ID do ambiente: ");
            if (!int.TryParse(Console.ReadLine(), out int idAmb))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Ambiente amb = cadastro.PesquisarAmbientePorId(idAmb);
            if (amb == null)
            {
                Console.WriteLine("Ambiente não encontrado.");
                return;
            }

            Console.WriteLine("Filtrar por: [1] Autorizados | [2] Negados | [3] Todos");
            Console.Write("Escolha: ");
            string filtro = Console.ReadLine()?.Trim();

            IEnumerable<Log> logsFiltrados = amb.ObterLogs();

            if (filtro == "1")
                logsFiltrados = logsFiltrados.Where(l => l.TipoAcesso);
            else if (filtro == "2")
                logsFiltrados = logsFiltrados.Where(l => !l.TipoAcesso);

            Console.WriteLine($"\nLogs do ambiente '{amb.Nome}':");
            bool encontrou = false;
            foreach (Log log in logsFiltrados)
            {
                Console.WriteLine(log.ToString());
                encontrou = true;
            }

            if (!encontrou)
                Console.WriteLine("Nenhum log encontrado para o filtro selecionado.");
        }
    }
}
