using DesingPartnerBuilder.Builder;
using DesingPartnerBuilder.Product.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesingPartnerBuilder.Director
{
    public class DirectorReserva
    {
        public void ConstruirReservaVooEconomico(IReservaVooBuilder builder)
        {
            builder.BuildNomePassageiro("Vitor");
            builder.BuildDestino("Sao Paulo");
            builder.BuildAssento(TipoAssento.Econômico);
            builder.BuildDataVoo(DateTime.Now.AddDays(5));
            builder.BuildBagagem(false);
            builder.BuildRefeicao(TipoRefeicao.Simples);
        }
        public void ConstruirReservaVooPrimeiraClasse(IReservaVooBuilder builder)
        {
            builder.BuildNomePassageiro("Sandro");
            builder.BuildDestino("São Paulo");
            builder.BuildAssento(TipoAssento.PrimeiraClasse);
            builder.BuildDataVoo(DateTime.Now.AddDays(4));
            builder.BuildBagagem(true);
            builder.BuildRefeicao(TipoRefeicao.Premium);
        }
    }
}
