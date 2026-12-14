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
            });

            central.SelecionarEExecutar();
        }
    }
}