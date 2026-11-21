using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Acessos
{
    internal class Usuario
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        private List<Ambiente> ambientes;

        public Usuario(int id, string nome)
        {
            Id = id;
            Nome = nome;
            ambientes = new List<Ambiente>();
        }

        /// <summary>
        /// Concede permissão ao usuário para o ambiente informado.
        /// Retorna false se o ambiente for nulo ou se o usuário já tiver permissão nele.
        /// </summary>
        public bool ConcederPermissao(Ambiente ambiente)
        {
            if (ambiente == null) return false;

            // Garante apenas uma permissão por ambiente para cada usuário
            if (ambientes.Any(a => a.Id == ambiente.Id))
                return false;

            ambientes.Add(ambiente);
            return true;
        }

        /// <summary>
        /// Revoga a permissão do usuário para o ambiente informado.
        /// Retorna true se a permissão existia e foi removida.
        /// </summary>
        public bool RevogarPermissao(Ambiente ambiente)
        {
            if (ambiente == null) return false;

            Ambiente existente = ambientes.FirstOrDefault(a => a.Id == ambiente.Id);
            if (existente == null) return false;

            return ambientes.Remove(existente);
        }

        /// <summary>
        /// Verifica se o usuário possui permissão para o ambiente.
        /// </summary>
        public bool PossuiPermissao(Ambiente ambiente)
        {
            if (ambiente == null) return false;
            return ambientes.Any(a => a.Id == ambiente.Id);
        }

        /// <summary>
        /// Indica se o usuário possui pelo menos uma permissão ativa.
        /// </summary>
        public bool TemAlgumaPermissao()
        {
            return ambientes.Count > 0;
        }

        public IReadOnlyList<Ambiente> ObterAmbientesPermitidos()
        {
            return ambientes.AsReadOnly();
        }

        public override string ToString()
        {
            string listaAmbientes = ambientes.Count > 0
                ? string.Join(", ", ambientes.Select(a => $"{a.Nome} (ID:{a.Id})"))
                : "Nenhuma";

            return $"Usuário [ID: {Id} | Nome: {Nome} | Permissões: {listaAmbientes}]";
        }
    }
}
