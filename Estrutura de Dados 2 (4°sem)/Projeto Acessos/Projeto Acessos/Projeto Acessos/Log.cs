using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Acessos
{
    internal class Log
    {
        public DateTime DtAcesso { get; private set; }
        public Usuario Usuario { get; private set; }
        // true = Autorizado | false = Negado
        public bool TipoAcesso { get; private set; }

        public Log(DateTime dtAcesso, Usuario usuario, bool tipoAcesso)
        {
            DtAcesso = dtAcesso;
            Usuario = usuario;
            TipoAcesso = tipoAcesso;
        }

        public override string ToString()
        {
            string status = TipoAcesso ? "Autorizado" : "Negado";
            string nomeUsuario = Usuario != null ? Usuario.Nome : "Desconhecido";
            return $"[{DtAcesso:dd/MM/yyyy HH:mm:ss}] Usuário: {nomeUsuario} | Acesso: {status}";
        }
    }
}
