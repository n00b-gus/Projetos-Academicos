using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Transporte
{
    internal class Veiculo
    {
        public int Id { get; }
        public string Placa { get; }
        public int Lotacao { get; }
        public int PassageirosTransportados { get; private set; }

        public Veiculo(int id, string placa, int lotacao)
        {
            Id = id;
            Placa = placa;
            Lotacao = lotacao;
            PassageirosTransportados = 0;
        }

        public void RegistrarViagem()
        {
            PassageirosTransportados += Lotacao;
        }

        public void ZerarViagens()
        {
            PassageirosTransportados = 0;
        }

        public override string ToString()
        {
            return $"Veículo #{Id} | Placa: {Placa} | Lotação: {Lotacao} passageiros";
        }
    }
}
