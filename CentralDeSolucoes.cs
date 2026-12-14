using System;
using System.Collections.Generic;
using System.Linq;

namespace BeecrowdCSharp
{
    public class CentralDeSolucoes
    {
        Dictionary<string, Action> Solucoes;

        public CentralDeSolucoes(Dictionary<string, Action> solucoes)
        {
            Solucoes = solucoes;
        }

        public void SelecionarEExecutar()
        {
            int i = 1;

            foreach (var solucao in Solucoes)
            {
                Console.WriteLine("{0}) {1}", i, solucao.Key);
                i++;
            }

            Console.Write("Digite o número (ou vazio para o último)? ");

            int.TryParse(Console.ReadLine(), out int num);
            bool numValido = num > 0 && num <= Solucoes.Count;
            num = numValido ? num - 1 : Solucoes.Count - 1;

            string nomeDaSolucao = Solucoes.ElementAt(num).Key;

            Console.Write("\nExecutando solução ");
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine(nomeDaSolucao);
            Console.ResetColor();

            Console.WriteLine(String.Concat(
                Enumerable.Repeat("=", nomeDaSolucao.Length + 19)) + "\n");

            Action executar = Solucoes.ElementAt(num).Value;
            try
            {
                executar();
            }
            catch (Exception e)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Ocorreu um erro: {0}", e.Message);
                Console.ResetColor();

                Console.WriteLine(e.StackTrace);
            }
        }
    }
}