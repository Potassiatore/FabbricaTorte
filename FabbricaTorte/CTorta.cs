using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricaTorte
{
    interface IFrigo
    {
        void Raffredda(int tempo);
    }
    interface ICuocibile
    {
        void Cuoci(int tempo);
    }
    interface IFarcibile
    {
        void Farcisci();
    }
    interface IDecorabile
    {
        void Decora();
    }
        public abstract class CTorta
        {
            public string Nome { get; set; }
            public int Peso { get; set; }
            public int Raggio { get; set; }
            public double PrezzoBase { get; set; }

            public CTorta(int peso, int raggio, int prezzoBase, string nome)
            {
                Peso = peso;
                Raggio = raggio;
                PrezzoBase = prezzoBase;
                Nome = nome;
            }

            public virtual double CalcolaPrezzo()
            {
                return PrezzoBase * Peso;
            }
            public virtual void MostraInfo()
            {
                Console.WriteLine($"Torta: {Nome}, Peso: {Peso}kg, Raggio: {Raggio}, Prezzo: {CalcolaPrezzo():C}");
            }

        }
    
}
