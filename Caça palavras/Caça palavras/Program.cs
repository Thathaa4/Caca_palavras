using System;

using System.Text.RegularExpressions;

class CacaPalavrasNatal
{
    //---Variáveis---
    static readonly 
        Random rnd = new Random();
    static readonly int linhas = 10;
    static readonly int colunas = 10;

    static char[,] grade = new char [linhas, colunas];

    static List<string> Palavras_originais = new List<string>
    {
        "NATAL",
        "RENA",
        "ARVORE",
        "PRESENTE",
        "CEIA",
        "ESTRELA"
    };

    //---Anuláveis necessarios---
    static List<string>? PalavrasP_Inserir;
    static bool[]? encontradas;

    static int pontuacao = 0;

    //---Void main--
    static void Main()
    {
        PalavrasP_Inserir = Palavras_originais.Select(p => SanitizeParaInsercao(p)).ToList();
        encontradas = new bool[Palavras_originais.Count];

        Console.WriteLine("  o *.... Caça Palavras: Tema Natalino ^_^ ....* o\n");

        GerarGrade();
        InserirPalavras();
        PreencherVazios();
        Jogar();
        MostrarFim();
    }

    // ---Funçoes---

    static void GerarGrade()
    {
        for (int i = 0; i < linhas; i++)
            for (int j = 0; j < colunas; j++)
                grade[i, j] = ' ';
    }

    static void InserirPalavras()
    {
        for (int idx = 0; idx < PalavrasP_Inserir!.Count; idx++)
        {
            string palavra = PalavrasP_Inserir[idx];
            bool colocada = false;
            int tentativas = 0;

            while (!colocada && tentativas < 300)
            {
                tentativas++;
                bool horizontal = rnd.Next(2) == 0;

                if (horizontal)
                {
                    int linha = rnd.Next(0, linhas);
                    int maxStart = colunas - palavra.Length;
                    if (maxStart < 0) continue;

                    int colStart = rnd.Next(0, maxStart + 1);

                    if (PodeColocarHorizontal(linha, colStart, palavra))
                    {
                        ColocarHorizontal(linha, colStart, palavra);
                        colocada = true;
                    }
                }

                else

                {
                    int coluna = rnd.Next(0, colunas);
                    int maxStart = linhas - palavra.Length;
                    if (maxStart < 0) continue;

                    int linhaStart = rnd.Next(0, maxStart + 1);

                    if (PodeColocarVertical(linhaStart, coluna, palavra))
                    {
                        ColocarVertical(linhaStart, coluna, palavra);

                        colocada = true;
                    }
                }
            }
        }
    }
    //---Grade---
    static void MostrarGrade()
    {
        Console.WriteLine("\nGrade gerada:");

        for (int i = 0; i < linhas; i++)
        {
            for (int j = 0; j < colunas; j++)
            {
                Console.Write(grade[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
    //---Leitura de entrada---
    static string LerEntrada()
    {
        while (true)
        {
            try
            {
                Console.Write("\nDigite uma palavra encontrada ou sair: ");
                string? entrada = Console.ReadLine();

                if (entrada == null)
                    throw new ArgumentException("Entrada vazia!");

                entrada = entrada.Trim();

                if (entrada == "")
                    throw new ArgumentException("Digite uma palavra <3");
                if (entrada.Equals("sair", StringComparison.OrdinalIgnoreCase))
                    return null!;
                if (!Regex.IsMatch(entrada, @"^[A-Za-zÀ-ÖØ-öø-ÿ]+$"))
                    throw new ArgumentException("Use somente letras :/");

                return entrada.ToUpper();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }
    }

    static bool VerificarEncontrada(string entrada)
    {
        string entradaSan = SanitizeParaInsercao(entrada);

        for (int i = 0; i < Palavras_originais.Count; i++)
        {
            string original = Palavras_originais[i];
            string san = SanitizeParaInsercao(original);

            if (entradaSan == san)
            {
                if (encontradas![i])
                {
                    Console.WriteLine($"Você já encontrou '{original}'.");
                    return false;
                }

                encontradas[i] = true;
                pontuacao++;
                Console.WriteLine($" Parabéns! Você encontrou: {original}:-D");
                return true;
            }
        }

        Console.WriteLine(" Palavra não está na lista :(");
        return false;
    }

    static string SanitizeParaInsercao(string s)
    {
        string upper = s.ToUpperInvariant();
        return Regex.Replace(upper, "[^A-Z]", "");
    }

    static bool PodeColocarHorizontal(int linha, int col, string palavra)
    {
        for (int i = 0; i < palavra.Length; i++)
            if (grade[linha, col + i] != ' ' && grade[linha, col + i] != palavra[i])
                return false;
        return true;
    }

    static void ColocarHorizontal
        (int linha, int col, string palavra)
    {
        for (int i = 0; i < palavra.Length; i++)
            grade[linha, col + i] = palavra[i];
    }

    static bool PodeColocarVertical
        (int linha, int col, string palavra)
    {
        for (int i = 0; i < palavra.Length; i++)
            if (grade[linha + i, col] != ' ' && grade[linha + i, col] != palavra[i])
                return false;
        return true;
    }

    static void ColocarVertical
        (int linha, int col, string palavra)
    {
        for (int i = 0; i < palavra.Length; i++)
            grade[linha + i, col] = palavra[i];
    }

    static void PreencherVazios()
    {
        for (int i = 0; i < linhas; i++)
            for (int j = 0; j < colunas; j++)
                if (grade[i, j] == ' ')
                    grade[i, j] = (char)('A' + rnd.Next(0, 26));
    }

    //---Jogar---
    static void Jogar()
    {
        MostrarGrade();
        Console.WriteLine("\nPalavras escondidas:");
        Console.WriteLine(string.Join(", ", Palavras_originais));

        while (pontuacao < Palavras_originais.Count)
        {
            string entrada = LerEntrada();

            if (entrada == null)
            {
                Console.WriteLine("Saindo do jogo...");
                return;
            }

            VerificarEncontrada(entrada);
            Console.WriteLine($"Pontuação: {pontuacao}/{Palavras_originais.Count}");
        }
    }
    //---Fim---
    static void MostrarFim()
    {
        Console.WriteLine("\n FIM DE JOGO >.<");
        Console.WriteLine($"Você encontrou {pontuacao} palavras!");
        Console.WriteLine("Palavras:");
        Console.WriteLine(string.Join(", ", Palavras_originais));
    }
}
