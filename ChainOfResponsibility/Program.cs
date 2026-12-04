using ChainOfResponsibility.Models;
using System.Collections;
namespace ChainOfResponsibility;

// CLIENT
class Program {
    private static readonly List<Produto> _estoqueProdutos=[]; 
    private static decimal _saldoDisponivelCaixa;

    public Transaction? CompraAtual {get; set;}
    
    public static int LerInteiro(string mensagem){
        while (true) {
            Console.Write(mensagem);
            string? entry=Console.ReadLine();

            if(int.TryParse(entry, out int valor))
                return valor;
            
            System.Console.WriteLine("Digite uma opcao numerica valida");
            // Console.Write(mensagem);
            // string? entrada = Console.ReadLine();

            // if (int.TryParse(entrada, out int valor))
            //     return valor;

            // Console.WriteLine("Digite uma opção numérica válida.");
    }
}



    public static void CadastrarProdutoEstoque(Produto produto)
    {
        _estoqueProdutos.Add(produto);
    }

    public static decimal AdicionarSaldo(decimal saldo){ return _saldoDisponivelCaixa+=saldo; }
    static void Main() {
        var maquinaVendas= new VendingMachine();
        int ENTRADA_MOEDA=1;
        System.Console.WriteLine("========= MAQUINA de VENDAS =======");
        Console.WriteLine("====================================");
        Console.WriteLine("========= PRODUTOS disponiveis ==============");

        foreach (Produto p in maquinaVendas.ListarProdutos()) {
            Console.WriteLine($"{p.Id} - {p.Marca} {p.Nome}: {p.Preco}");
        }

        int opcaoProduto=LerInteiro("Selecione um produto por ID: ");
        Console.WriteLine("0 - Sair");


        Produto produtoSelec=maquinaVendas.SelectProdPorID(opcaoProduto);

        if (maquinaVendas.SelectProdPorID(opcaoProduto) is not null) {
            maquinaVendas.CriarCompra(opcaoProduto);
        }






        do {

        } while (true);
        
        
    }
}



        // var cocaCola400ml=new Produto("Coca-Cola", "refrigerante 400ml", 6.00m, 12);


        // // cocaCola400ml.AdicionarUnidade();
        // // cocaCola400ml.AdicionarUnidade(12);

        // var chocBar=new Produto("Nestlè", "barra chocolate", 7.99m, 10);
        // // chocBar.AdicionarUnidade();

        // var suco=new Produto("Kapo", "suco cx laranja", 1.38m, 9);
        // // suco.AdicionarUnidade(9);


        // CadastrarProdutoEstoque(suco);
        // CadastrarProdutoEstoque(cocaCola400ml);
        // CadastrarProdutoEstoque(chocBar);


        // AdicionarSaldo(230.00m);






        // // List<Produto> estoqueProdutos = [cocaCola400ml, chocBar, suco];

        // // estoqueProdutos = [cocaCola400ml, chocBar, suco];
        // decimal saldo=0.0m;
        // // System.Console.WriteLine(suco);
        // // System.Console.WriteLine(cocaCola400ml);
        // // System.Console.WriteLine(chocBar);