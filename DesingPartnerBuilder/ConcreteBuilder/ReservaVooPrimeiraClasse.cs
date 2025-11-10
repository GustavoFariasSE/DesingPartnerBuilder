using DesingPartnerBuilder.Builder;
using DesingPartnerBuilder.Product;
using DesingPartnerBuilder.Product.Enum;

namespace DesingPartnerBuilder.ConcreteBuilder
{
    public class ReservaVooPrimeiraClasse : IReservaVooBuilder
    {
        private ReservaVoo _reserva = new ReservaVoo();

        public void BuildNomePassageiro(string nome) => _reserva.NomePassageiro = nome;
        public void BuildDestino(string destino) => _reserva.Destino = destino;

        public void BuildAssento(TipoAssento assento) => _reserva.Assento = TipoAssento.PrimeiraClasse;

        public void BuildDataVoo(DateTime dataVoo) => _reserva.DataVoo = dataVoo;

        public void BuildBagagem(bool bagagemIncluida) => _reserva.BagagemIncluida = true;

        public void BuildRefeicao(TipoRefeicao refeicao)
        {
            _reserva.Refeicao = TipoRefeicao.Premium;
        }

        public ReservaVoo GetReserva()
        {
            var resultado = _reserva;
            _reserva = new ReservaVoo();
            return resultado;
        }
    }
}
