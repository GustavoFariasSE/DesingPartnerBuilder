using DesingPartnerBuilder.Builder;
using DesingPartnerBuilder.ConcreteBuilder;
using DesingPartnerBuilder.Director;
using DesingPartnerBuilder.Product;
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var builderEconomico = new ReservaVooEconomico();
            var builderPrimeiraClasse = new ReservaVooPrimeiraClasse(); 
            var director = new DirectorReserva();

            director.ConstruirReservaVooEconomico(builderEconomico);
            var reservaEconomica = builderEconomico.GetReserva();

            director.ConstruirReservaVooPrimeiraClasse(builderPrimeiraClasse);
            var reservaPrimeiraClasse = builderPrimeiraClasse.GetReserva();


            Console.WriteLine("=== Reserva Econômica ===");
            Console.WriteLine(reservaEconomica);

            Console.WriteLine();

            Console.WriteLine("=== Reserva Primeira Classe ===");
            Console.WriteLine(reservaPrimeiraClasse);
        }
    }
}