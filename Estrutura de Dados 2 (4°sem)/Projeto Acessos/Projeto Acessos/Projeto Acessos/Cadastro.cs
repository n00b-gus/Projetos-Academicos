using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Acessos
{
    internal class Cadastro
    {
        private List<Usuario> usuarios;
        private List<Ambiente> ambientes;

        private const string ArquivoUsuarios = "usuarios_dados.txt";
        private const string ArquivoAmbientes = "ambientes_dados.txt";
        private const string ArquivoLogs = "logs_dados.txt";

        public Cadastro()
        {
            usuarios = new List<Usuario>();
            ambientes = new List<Ambiente>();
        }

        public void AdicionarUsuario(Usuario usuario)
        {
            if (usuario == null) return;
            if (PesquisarUsuario(usuario) == null)
            {
                usuarios.Add(usuario);
            }
        }

        /// <summary>
        /// Remove o usuário apenas se ele não tiver nenhuma permissão de acesso.
        /// </summary>
        public bool RemoverUsuario(Usuario usuario)
        {
            if (usuario == null) return false;

            Usuario encontrado = PesquisarUsuario(usuario);
            if (encontrado == null) return false;

            // Regra: usuários só podem ser removidos se estiverem sem nenhuma permissão
            if (encontrado.TemAlgumaPermissao())
                return false;

            return usuarios.Remove(encontrado);
        }

        public Usuario PesquisarUsuario(Usuario usuario)
        {
            if (usuario == null) return null;
            return usuarios.FirstOrDefault(u => u.Id == usuario.Id);
        }

        public Usuario PesquisarUsuarioPorId(int id)
        {
            return usuarios.FirstOrDefault(u => u.Id == id);
        }

        public void AdicionarAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return;
            if (PesquisarAmbiente(ambiente) == null)
            {
                ambientes.Add(ambiente);
            }
        }

        /// <summary>
        /// Remove o ambiente e também remove referências dele nas permissões dos usuários.
        /// </summary>
        public bool RemoverAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return false;

            Ambiente encontrado = PesquisarAmbiente(ambiente);
            if (encontrado == null) return false;

            foreach (Usuario u in usuarios)
            {
                u.RevogarPermissao(encontrado);
            }

            return ambientes.Remove(encontrado);
        }

        public Ambiente PesquisarAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return null;
            return ambientes.FirstOrDefault(a => a.Id == ambiente.Id);
        }

        public Ambiente PesquisarAmbientePorId(int id)
        {
            return ambientes.FirstOrDefault(a => a.Id == id);
        }

        public IReadOnlyList<Usuario> ListarUsuarios() => usuarios.AsReadOnly();
        public IReadOnlyList<Ambiente> ListarAmbientes() => ambientes.AsReadOnly();

        /// <summary>
        /// Salva usuários, permissões, ambientes e logs ao encerrar a aplicação.
        /// </summary>
        public void Upload()
        {
            // 1. Salva ambientes
            using (StreamWriter sw = new StreamWriter(ArquivoAmbientes, false))
            {
                foreach (Ambiente amb in ambientes)
                {
                    sw.WriteLine($"{amb.Id}|{amb.Nome}");
                }
            }

            // 2. Salva usuários e IDs dos ambientes permitidos
            using (StreamWriter sw = new StreamWriter(ArquivoUsuarios, false))
            {
                foreach (Usuario usr in usuarios)
                {
                    string idsPermissoes = string.Join(",", usr.ObterAmbientesPermitidos().Select(a => a.Id));
                    sw.WriteLine($"{usr.Id}|{usr.Nome}|{idsPermissoes}");
                }
            }

            // 3. Salva logs de cada ambiente
            using (StreamWriter sw = new StreamWriter(ArquivoLogs, false))
            {
                foreach (Ambiente amb in ambientes)
                {
                    foreach (Log log in amb.ObterLogs())
                    {
                        int idUsuario = log.Usuario != null ? log.Usuario.Id : -1;
                        string dataIso = log.DtAcesso.ToString("o", CultureInfo.InvariantCulture);
                        sw.WriteLine($"{amb.Id}|{dataIso}|{idUsuario}|{log.TipoAcesso}");
                    }
                }
            }
        }

        /// <summary>
        /// Carrega usuários, permissões, ambientes e logs ao iniciar a aplicação.
        /// </summary>
        public void Download()
        {
            usuarios.Clear();
            ambientes.Clear();

            // 1. Carrega ambientes
            if (File.Exists(ArquivoAmbientes))
            {
                foreach (string linha in File.ReadAllLines(ArquivoAmbientes))
                {
                    if (string.IsNullOrWhiteSpace(linha)) continue;
                    string[] partes = linha.Split('|');
                    if (partes.Length >= 2 && int.TryParse(partes[0], out int id))
                    {
                        ambientes.Add(new Ambiente(id, partes[1]));
                    }
                }
            }

            // 2. Carrega usuários e restaura permissões
            if (File.Exists(ArquivoUsuarios))
            {
                foreach (string linha in File.ReadAllLines(ArquivoUsuarios))
                {
                    if (string.IsNullOrWhiteSpace(linha)) continue;
                    string[] partes = linha.Split('|');
                    if (partes.Length >= 2 && int.TryParse(partes[0], out int id))
                    {
                        Usuario usr = new Usuario(id, partes[1]);
                        usuarios.Add(usr);

                        if (partes.Length >= 3 && !string.IsNullOrWhiteSpace(partes[2]))
                        {
                            string[] idsAmb = partes[2].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string idStr in idsAmb)
                            {
                                if (int.TryParse(idStr, out int idAmb))
                                {
                                    Ambiente amb = PesquisarAmbientePorId(idAmb);
                                    if (amb != null)
                                    {
                                        usr.ConcederPermissao(amb);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // 3. Carrega logs
            if (File.Exists(ArquivoLogs))
            {
                foreach (string linha in File.ReadAllLines(ArquivoLogs))
                {
                    if (string.IsNullOrWhiteSpace(linha)) continue;
                    string[] partes = linha.Split('|');
                    if (partes.Length >= 4 &&
                        int.TryParse(partes[0], out int idAmb) &&
                        DateTime.TryParse(partes[1], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dtAcesso) &&
                        int.TryParse(partes[2], out int idUsr) &&
                        bool.TryParse(partes[3], out bool tipoAcesso))
                    {
                        Ambiente amb = PesquisarAmbientePorId(idAmb);
                        Usuario usr = PesquisarUsuarioPorId(idUsr);

                        if (amb != null && usr != null)
                        {
                            amb.RegistrarLog(new Log(dtAcesso, usr, tipoAcesso));
                        }
                    }
                }
            }
        }
    }
}
