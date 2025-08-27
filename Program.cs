using System;
using System.Threading;
using DesafioCelular.models;

Nokia no = new("(01)98765-4321", "3310", "909090-90-909090-9", 2);
Iphone ip = new("(01)12345-6789", "16 Pro Max", "101010-10-101010-1", 16);

Console.Clear();
Console.WriteLine("Instalando o aplicativo Bloco de Notas no Nokia: ");
no.InstalarAplicativo("Bloco de Notas");
Thread.Sleep(2000);

Console.WriteLine("\n\nInstalando aplicativo Dropbox no Iphone: ");
ip.InstalarAplicativo("Dropbox");
Thread.Sleep(2000);

Console.WriteLine("\n\nLigando com Iphone e Nokia: ");
ip.Ligar();
no.Ligar();
Console.WriteLine("Recebendo ligações com Iphone e Nokia: ");
ip.ReceberLigacao();
no.ReceberLigacao();

Console.WriteLine("\n\nFim da execução.");