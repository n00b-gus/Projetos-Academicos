using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Transporte
{
    internal class Viagem
    {
        public int Id { get; }
        public Garagem Origem { get; }
        public Garagem Destino { get; }
        public Veiculo Veiculo { get; }
        public int Passageiros { get; }
        public DateTime DataHora { get; }

        public Viagem(int id, Garagem origem, Garagem destino, Veiculo veiculo, int passageiros)
        {
            Id = id;
            Origem = origem;
            Destino = destino;
            Veiculo = veiculo;
            Passageiros = passageiros;
            DataHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Viagem #{Id} | {Origem.Local} -> {Destino.Local} | Veículo #{Veiculo.Id} ({Veiculo.Placa}) | Passageiros: {Passageiros} | Horário: {DataHora:HH:mm:ss}";
        }
    }
}
