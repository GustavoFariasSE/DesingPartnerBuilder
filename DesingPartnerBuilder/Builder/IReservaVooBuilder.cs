using DesingPartnerBuilder.Product;
using DesingPartnerBuilder.Product.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesingPartnerBuilder.Builder
{
    public interface IReservaVooBuilder
    {
        void BuildNomePassageiro(string nome);
        void BuildDestino(string destino);
        void BuildAssento(TipoAssento assento);
        void BuildDataVoo(DateTime dataVoo);
        void BuildBagagem(bool bagagemIncluida);
        void BuildRefeicao(TipoRefeicao refeicao);
        ReservaVoo GetReserva();
    }
}
