using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioCelular.models
{
    public class Iphone : Smartphone
    {
        public Iphone(
            string numero, string modelo,
            string imei, int memoria
        ) : base(numero, modelo, imei, memoria)
        { }

        public override void InstalarAplicativo(string nome)
        {
            Console.WriteLine("Baixando aplicativo da loja. . .");
            Thread.Sleep(1000);
            Console.WriteLine("Copiando arquivos. . .");
            Thread.Sleep(500);
            Console.WriteLine("Configurando o sistema. . .");
            Thread.Sleep(400);
            Console.WriteLine("Apagando arquivos temporários. . .");
            Thread.Sleep(700);
            Console.WriteLine($"Aplicativo {nome} instalado com sucesso!");
        }
    }
}