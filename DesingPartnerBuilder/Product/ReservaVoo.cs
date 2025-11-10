using DesingPartnerBuilder.Product.Enum;

namespace DesingPartnerBuilder.Product
{
    public class ReservaVoo
    {
        public string NomePassageiro { get; set; }
        public string Destino { get; set; }
        public TipoAssento Assento { get; set; }
        public DateTime DataVoo { get; set; }
        public bool BagagemIncluida { get; set; }
        public TipoRefeicao Refeicao { get; set; }

        public override string ToString()
        {
            return $"Reserva de Voo:\n" +
                   $"- Nome do Passageiro: {NomePassageiro}\n" +
                   $"- Destino: {Destino}\n" +
                   $"- Tipo de Assento: {Assento}\n" +
                   $"- Data do Voo: {DataVoo.ToShortDateString()}\n" +
                   $"- Bagagem Incluída: {(BagagemIncluida ? "Sim" : "Não")}\n" +
                   $"- Tipo de Refeição: {Refeicao}";
        }
    }
}
