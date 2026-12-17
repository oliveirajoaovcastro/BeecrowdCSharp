using System;
using System.Collections.Generic;
using BeecrowdCSharp.Solutions.Iniciante;

namespace BeecrowdCSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            var central = new CentralDeSolucoes(new Dictionary<string, Action>()
            {
                { "1000 - Hello World!", P1000HelloWorld.Executar },
                { "1001 - Extremamente Básico", P1001ExtremamenteBasico.Executar },
                { "1002 - Área do Círculo", P1002AreaDoCirculo.Executar },
                { "1003 - Soma Simples", P1003SomaSimples.Executar },
                { "1004 - Soma Simples", P1004ProdutoSimples.Executar },
                { "1005 - Média 1", P1005Media1.Executar },
                { "1006 - Média 2", P1006Media2.Executar },
            });

            central.SelecionarEExecutar();
        }
    }
}