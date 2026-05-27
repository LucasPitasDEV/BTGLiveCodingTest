using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        IDictionary<int, string> dic1 = new Dictionary<int, string>();
        dic1.Add(1, "Pedra");
        dic1.Add(2, "Tesoura");
        dic1.Add(3, "Papel");
        dic1.Add(4, "Largato");
        dic1.Add(5, "Spock");

        var regras = new Dictionary<int, int[]>
        {
            { 1, new[] { 2, 4 } },
            { 3, new[] { 1, 5 } },
            { 2, new[] { 3, 4 } },
            { 4, new[] { 5, 3 } },
            { 5, new[] { 2, 1 } }
        };

        foreach (KeyValuePair<int, string> item in dic1)
        {
            Console.WriteLine("chave: {0}, valor: {1}", item.Key, item.Value);
        }

        int Jogador1, Jogador2;

        solicitaValores(dic1, out Jogador1, out Jogador2);

        string resultado = motorDoJogo(regras, Jogador1, Jogador2);

        Console.WriteLine(resultado);
    }


    private static void solicitaValores(IDictionary<int, string> dic1, out int Jogador1, out int Jogador2)
    {
        bool JogadorValido = false;
        Jogador1 = 0;
        Jogador2 = 0;
        while (!JogadorValido)
        {
            Console.WriteLine("Jogada do Jogador 1");
            Jogador1 = (int)Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("Aguarde validando..");
            if (dic1.ContainsKey(Jogador1))
            {
                Console.WriteLine("Resultado valido!");
                JogadorValido = true;
            }
            else
            {
                Console.WriteLine("Não foi possível achar a chave especificada.");
            }
        }

        JogadorValido = false;

        while (!JogadorValido)
        {
            Console.WriteLine("Jogada do Jogador 2");
            Jogador2 = (int)Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("Aguarde validando..");
            if (dic1.ContainsKey(Jogador2))
            {
                Console.WriteLine("Resultado valido!");
                JogadorValido = true;
            }
            else
            {
                Console.WriteLine("Não foi possível achar a chave especificada.");
            }
        }
    }

    private static string motorDoJogo(Dictionary<int, int[]> regras, int jogador1, int jogador2)
    {
        if (!regras.ContainsKey(jogador1) || !regras.ContainsKey(jogador2))
            return "Jogada inválida";

        if (jogador1 == jogador2)
            return "Empate";

        int[] quemJogador1Vence = regras[jogador1];

        return Array.Exists(quemJogador1Vence, id => id == jogador2)
            ? "Jogador1 Venceu"
            : "Jogador2 Venceu";
    }
}