using System;

namespace DesafioCelular.models
{
    public abstract class Smartphone
    {
        public Smartphone() { }
        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            Numero = numero;
            Modelo = modelo;
            Imei = imei;
            Memoria = memoria;
        }
        private string _modelo;
        private string _imei;
        private int _memoria;

        // essas properties precisam de muita validação,
        // mas como o foco da atividade não é esse, vou deixá-las
        // como estão. O que eu faria, se fosse necessário,
        // é validar o formato do número e do IMEI, garantir
        // que o modelo não seja vazio e também garantir que a
        // memória tem um valor válido, ou seja, pertence ao conjunto
        // gerado pela progressão geométrica an = 2^n
        public string Numero { get; set; }
        public string Modelo { get => _modelo; set => _modelo = value; }
        public string Imei { get => _imei; set => _imei = value; }
        public int Memoria { get => _memoria; set => _memoria = value; }

        public void Ligar()
        {
            Console.WriteLine("Ligando. . .");
        }
        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação. . .");
        }
        public abstract void InstalarAplicativo(string nome);
    }
}