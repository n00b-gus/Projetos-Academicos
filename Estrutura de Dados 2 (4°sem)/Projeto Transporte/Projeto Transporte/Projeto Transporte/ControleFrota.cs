using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Transporte
{
    internal class ControleFrota
    {
        public List<Veiculo> Frota { get; } = new List<Veiculo>();
        public List<Garagem> Garagens { get; } = new List<Garagem>();
        public List<Viagem> Viagens { get; } = new List<Viagem>();
        public bool JornadaIniciada { get; private set; } = false;

        private int _proximoIdViagem = 1;

        public ControleFrota()
        {
            // Carga inicial conforme o contexto do projeto
            Garagens.Add(new Garagem(1, "Congonhas"));
            Garagens.Add(new Garagem(2, "Guarulhos"));

            for (int i = 1; i <= 8; i++)
            {
                Frota.Add(new Veiculo(i, $"VAN-000{i}", 15));
            }
        }

        public bool CadastrarVeiculo(string placa, int lotacao)
        {
            if (JornadaIniciada || lotacao <= 0 || string.IsNullOrWhiteSpace(placa))
                return false;

            int novoId = Frota.Count + 1;
            Frota.Add(new Veiculo(novoId, placa.Trim().ToUpper(), lotacao));
            return true;
        }

        public bool CadastrarGaragem(string local)
        {
            if (JornadaIniciada || string.IsNullOrWhiteSpace(local))
                return false;

            int novoId = Garagens.Count + 1;
            Garagens.Add(new Garagem(novoId, local.Trim()));
            return true;
        }

        public string IniciarJornada()
        {
            if (JornadaIniciada)
                return "A jornada diária já está em andamento.";

            if (Garagens.Count < 2)
                return "É necessário ter ao menos 2 garagens cadastradas para iniciar a jornada.";

            if (Frota.Count == 0)
                return "Não há veículos cadastrados na frota.";

            foreach (var g in Garagens)
                g.Esvaziar();

            // Distribuição alternada dos veículos entre as garagens
            for (int i = 0; i < Frota.Count; i++)
            {
                Garagens[i % Garagens.Count].Estacionar(Frota[i]);
            }

            JornadaIniciada = true;
            return $"Jornada iniciada! {Frota.Count} veículos distribuídos alternadamente entre {Garagens.Count} garagens.";
        }

        public List<string> EncerrarJornada()
        {
            if (!JornadaIniciada)
                return null;

            var relatorio = new List<string>();
            foreach (var v in Frota)
            {
                relatorio.Add($"Veículo #{v.Id} ({v.Placa}) -> {v.PassageirosTransportados} passageiros transportados");
                v.ZerarViagens();
            }

            foreach (var g in Garagens)
                g.Esvaziar();

            Viagens.Clear();
            _proximoIdViagem = 1;
            JornadaIniciada = false;

            return relatorio;
        }

        public string LiberarViagem(int idOrigem, int idDestino)
        {
            if (!JornadaIniciada)
                return "Não é possível liberar viagem: a jornada diária ainda não foi iniciada.";

            Garagem origem = BuscarGaragem(idOrigem);
            Garagem destino = BuscarGaragem(idDestino);

            if (origem == null || destino == null)
                return "Garagem de origem ou destino não encontrada.";

            if (origem.Id == destino.Id)
                return "A garagem de origem e a de destino devem ser diferentes.";

            if (origem.QtdeDeVeiculos() == 0)
                return $"A garagem {origem.Local} está vazia. Aguarde o retorno de um veículo.";

            Veiculo veiculo = origem.Retirar();
            veiculo.RegistrarViagem();
            destino.Estacionar(veiculo);

            var viagem = new Viagem(_proximoIdViagem++, origem, destino, veiculo, veiculo.Lotacao);
            Viagens.Add(viagem);

            return $"Viagem liberada com sucesso!\n{viagem}";
        }

        public Garagem BuscarGaragem(int id) => Garagens.FirstOrDefault(g => g.Id == id);

        public List<Viagem> ConsultarViagens(int idOrigem, int idDestino)
        {
            return Viagens
                .Where(v => v.Origem.Id == idOrigem && v.Destino.Id == idDestino)
                .ToList();
        }

        public int QtdeViagens(int idOrigem, int idDestino) => ConsultarViagens(idOrigem, idDestino).Count;

        public int QtdePassageiros(int idOrigem, int idDestino) => ConsultarViagens(idOrigem, idDestino).Sum(v => v.Passageiros);
    }
}
