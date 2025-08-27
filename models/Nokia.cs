using System;
using System.Threading;

namespace DesafioCelular.models
{
    public class Nokia : Smartphone
    {
        public Nokia(
            string numero, string modelo,
            string imei, int memoria
        ) : base(numero, modelo, imei, memoria)
        { }

        public override void InstalarAplicativo(string nome)
        {
            Console.WriteLine("Aguarde. . .");
            Thread.Sleep(2000);
            Console.Beep();
            Console.WriteLine($"Aplicativo {nome} instalado.");
        }
    }
}