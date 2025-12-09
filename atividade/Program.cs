using System.Linq.Expressions;
using atividade;

Mercado mercado = new Mercado();

        Console.WriteLine("Faça a sua compra");

        Console.WriteLine("Digite seu nome:");
        string nome = Console.ReadLine();

        Console.WriteLine("Qual fruta ou legume você deseja comprar?");
        string produtoCompra = Console.ReadLine();

        Console.WriteLine("Quantas unidades você deseja comprar?");
        int quantidadeCompra = int.Parse(Console.ReadLine());

        Console.WriteLine("\nConfirme a compra (sim/nao):");
        string confirmar = Console.ReadLine();

        if (confirmar.ToLower() == "sim")
        {
            Console.WriteLine("\nCompra confirmada!");
            Console.WriteLine($"{nome} comprou {quantidadeCompra} unidade(s) de {produtoCompra}.");
        }
        else
        {
            Console.WriteLine("\nCompra cancelada.");
        }

        Console.WriteLine("\nObrigado por usar o sistema!");


        // ------------------------------
        // Área de cadastro de produtos
        // ------------------------------

        List<string> produtos = new List<string>();
        List<int> estoque = new List<int>();

        Console.WriteLine("\n=== Cadastro de produtos ===");
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("Nome do produto:");
            string produto = Console.ReadLine();

            Console.WriteLine("Quantidade em estoque:");
            int qtp = int.Parse(Console.ReadLine());

            produtos.Add(produto);
            estoque.Add(qtp);

            Console.WriteLine("Deseja cadastrar outro produto? (sim/nao):");
            string resp = Console.ReadLine().ToLower();

            if (resp != "sim")
            {
                continuar = false;
            }

            Console.WriteLine();
        }

        Console.WriteLine("\n=== Produtos cadastrados ===");
        for (int i = 0; i < produtos.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {produtos[i]}  | Estoque: {estoque[i]}");
        }

        Console.WriteLine("\nCadastro Finalizado!");
    


