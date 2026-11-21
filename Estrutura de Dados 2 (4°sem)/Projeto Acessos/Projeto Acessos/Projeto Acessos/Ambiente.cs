using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Acessos
{
    internal class Ambiente
    {
        private const int LimiteLogs = 100;

        public int Id { get; private set; }
        public string Nome { get; private set; }
        private Queue<Log> logs;

        public Ambiente(int id, string nome)
        {
            Id = id;
            Nome = nome;
            logs = new Queue<Log>();
        }

        /// <summary>
        /// Registra um log no ambiente. Se ultrapassar 100 logs, descarta o mais antigo.
        /// </summary>
        public void RegistrarLog(Log log)
        {
            if (log == null) return;

            // Se já atingiu o limite de 100, remove o elemento mais antigo da fila
            while (logs.Count >= LimiteLogs)
            {
                logs.Dequeue();
            }

            logs.Enqueue(log);
        }

        /// <summary>
        /// Retorna uma cópia da coleção de logs para consulta/filtragem.
        /// </summary>
        public IEnumerable<Log> ObterLogs()
        {
            return logs.ToArray();
        }

        public override string ToString()
        {
            return $"Ambiente [ID: {Id} | Nome: {Nome} | Logs registrados: {logs.Count}/{LimiteLogs}]";
        }
    }
}
