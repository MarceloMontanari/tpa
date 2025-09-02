using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite seu nome: ");
        string nomeJogador = Console.ReadLine();
        string nomeComputador = "Computador";

        int vitoriasJogador = 0, vitoriasComputador = 0, empates = 0;
        bool jogarNovamente = true;

        while (jogarNovamente)
        {
            char[] pos = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            int jogadas = 0;
            Random rnd = new Random();

            while (true)
            {
                Console.Clear();
                MostrarTabuleiro(pos);

                Console.Write($"\n{nomeJogador} (X), escolha uma posição (1-9): ");
                int escolha = int.Parse(Console.ReadLine()) - 1;
                if (pos[escolha] == 'X' || pos[escolha] == 'O') continue;
                pos[escolha] = 'X';
                jogadas++;

                if (Venceu(pos, 'X'))
                {
                    Console.Clear(); MostrarTabuleiro(pos);
                    Console.WriteLine($"\n{nomeJogador} venceu!");
                    vitoriasJogador++;
                    break;
                }
                if (jogadas == 9) { Console.Clear(); MostrarTabuleiro(pos); Console.WriteLine("\nEmpate!"); empates++; break; }

                int escolhaPC;
                do { escolhaPC = rnd.Next(0, 9); } while (pos[escolhaPC] == 'X' || pos[escolhaPC] == 'O');
                pos[escolhaPC] = 'O';
                jogadas++;

                if (Venceu(pos, 'O'))
                {
                    Console.Clear(); MostrarTabuleiro(pos);
                    Console.WriteLine($"\n{nomeComputador} venceu!");
                    vitoriasComputador++;
                    break;
                }
                if (jogadas == 9) { Console.Clear(); MostrarTabuleiro(pos); Console.WriteLine("\nEmpate!"); empates++; break; }
            }

            Console.WriteLine("\n===== RANKING =====");
            Console.WriteLine($"{nomeJogador} (X) - Vitórias: {vitoriasJogador}, Derrotas: {vitoriasComputador}, Empates: {empates}");
            Console.WriteLine($"{nomeComputador} (O) - Vitórias: {vitoriasComputador}, Derrotas: {vitoriasJogador}, Empates: {empates}");

            Console.Write("\nDeseja jogar novamente? (s/n): ");
            jogarNovamente = Console.ReadLine().ToLower() == "s";
        }
    }

    static void MostrarTabuleiro(char[] p)
    {
        Console.WriteLine($" {p[0]} | {p[1]} | {p[2]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {p[3]} | {p[4]} | {p[5]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {p[6]} | {p[7]} | {p[8]} ");
    }

    static bool Venceu(char[] p, char s)
    {
        return (p[0] == s && p[1] == s && p[2] == s) || (p[3] == s && p[4] == s && p[5] == s) ||
               (p[6] == s && p[7] == s && p[8] == s) || (p[0] == s && p[3] == s && p[6] == s) ||
               (p[1] == s && p[4] == s && p[7] == s) || (p[2] == s && p[5] == s && p[8] == s) ||
               (p[0] == s && p[4] == s && p[8] == s) || (p[2] == s && p[4] == s && p[6] == s);
    }
}