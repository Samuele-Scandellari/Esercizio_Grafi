using System.Security;
using System.Xml.Linq;

namespace esGrafi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Nodo<string> radice = CreazioneGrafo();
            Visita(radice);
            Nodo<string> stradaCorta = RicercaStradaCorta(radice);
            if (stradaCorta == null)
                Console.WriteLine("Non è stato trovato nessun luogo in cui mangiare");
            else
                Console.WriteLine($"Il luogo più vicino è {stradaCorta.Valore}");
        }
        private static Nodo<string> CreazioneGrafo()
        {
            Nodo<string> casa = new Nodo<string>() { Valore = "Casa" };
            Nodo<string> parco = new Nodo<string>() { Valore = "Parco" };
            Nodo<string> biblioteca = new Nodo<string>() { Valore = "Biblioteca" };
            casa.Prossimi.Add(parco);
            casa.Prossimi.Add(biblioteca);
            Nodo<string> supermercato = new Nodo<string>() { Valore = "Supermercato" };
            Nodo<string> bar = new Nodo<string>() { Valore = "Bar" };
            parco.Prossimi.Add(supermercato);
            parco.Prossimi.Add(bar);
            bar.Prossimi.Add(new Nodo<string>() { Valore = "Pizzeria" });
            supermercato.Prossimi.Add(new Nodo<string>() { Valore = "Paninoteca" });
            Nodo<string> cinema = new Nodo<string>() { Valore = "Cinema" };
            biblioteca.Prossimi.Add(cinema);
            cinema.Prossimi.Add(new Nodo<string>() { Valore = "Sushi" });
            return casa;
        }
        public static void Visita(Nodo<string> nodo, int livello = 0)
        {
            string indentazione = "";
            for (int i = 0; i < livello; i++)
            {
                indentazione += "    ";
            }
            Console.WriteLine(indentazione + nodo.Valore);
            foreach (var prossimo in nodo.Prossimi)
            {
                Visita(prossimo, livello + 1);
            }
        }
        public static Nodo<string> RicercaStradaCorta(Nodo<string> nodo)
        {
            if (nodo.Valore == "Pizzeria" || nodo.Valore == "Paninoteca" || nodo.Valore == "Sushi" || nodo.Valore == null)
            {
                return nodo;
            }
            foreach (var prossimo in nodo.Prossimi)
            {
                Nodo<string> trovato = RicercaStradaCorta(prossimo);
                if (trovato != null)
                    return trovato;
            }
            return null;
        }
    }
}
