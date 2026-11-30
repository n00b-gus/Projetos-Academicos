using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Transporte
{
    internal class Garagem
    {
        public int Id { get; }
        public string Local { get; }
        public Stack<Veiculo> Veiculos { get; }

        public Garagem(int id, string local)
        {
            Id = id;
            Local = local;
            Veiculos = new Stack<Veiculo>();
        }

        public int QtdeDeVeiculos() => Veiculos.Count;

        public int PotencialDeTransporte() => Veiculos.Sum(v => v.Lotacao);

        public void Estacionar(Veiculo v) => Veiculos.Push(v);

        public Veiculo Retirar() => Veiculos.Count > 0 ? Veiculos.Pop() : null;

        public void Esvaziar() => Veiculos.Clear();

        public override string ToString() => $"Garagem #{Id} - {Local}";
    }
}
