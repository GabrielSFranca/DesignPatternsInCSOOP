using ChainOfResponsibility.Models;
using System.Collections;
namespace ChainOfResponsibility;
// CLIENT
public class Program {
    public static int LerInteiro(string mensagem){
        while (true) {
            Console.Write(mensagem);
            string? entry=Console.ReadLine();

            if(int.TryParse(entry, out int valor))
                return valor;
            
            System.Console.WriteLine("Digite uma opcao numerica valida");
        }
    }
    public static void Main() {

        var maquinaVendas= new VendingMachine();
        
        int ENTRADA_MOEDA=1;
        
        System.Console.WriteLine("========= MAQUINA de VENDAS =======");
        Console.WriteLine("====================================");
        Console.WriteLine("========= PRODUTOS disponiveis ==============");

        foreach (Produto p in maquinaVendas.ListarProdutos()) {
            Console.WriteLine($"{p.Id} - {p.Marca} {p.Nome}: {p.Preco}");
        }

        int opcaoProduto=LerInteiro("Selecione um produto por ID: ");

        if (!maquinaVendas.CriarCompraESelecProdPorID(opcaoProduto, out Produto? produtoSelecionado)) {
            Console.WriteLine("Produto não encontrado ou sem estoque.");
            return;
        }

        Transaction compraAtual = maquinaVendas.CompraAtual
            ?? throw new InvalidOperationException("A compra não foi iniciada.");
        
        do {
            Console.WriteLine();
            Console.WriteLine("Escolha uma moeda:");
            Console.WriteLine("100 - R$ 1,00");
            Console.WriteLine("50 - R$ 0,50");
            Console.WriteLine("25 - R$ 0,25");
            Console.WriteLine("10 - R$ 0,10");
            Console.WriteLine("5 - R$ 0,05");
            Console.WriteLine("0 - SAIR");

            ENTRADA_MOEDA=LerInteiro("opcao ");

            if (ENTRADA_MOEDA == 0)
                break;

            if (ENTRADA_MOEDA is not (5 or 10 or 25 or 50 or 100)) {
                Console.WriteLine("Moeda inválida. Escolha uma das denominações exibidas.");
                continue;
            }

            maquinaVendas.InserirMoeda(ENTRADA_MOEDA);
        } while (ENTRADA_MOEDA != 0);

        decimal troco=0.0m;
        bool aceita=false;
        if(compraAtual is not null){
            aceita=compraAtual.TransacaoValida();
            troco=compraAtual.CalcularTroco();
        }

        System.Console.Write("TROCO: ");
        if (aceita)
        {
            if(troco > 0){ 
                Console.WriteLine(troco); 
            }
            Console.WriteLine($"Produto liberado: {produtoSelecionado}");
        } 
    }
}


    // private static readonly List<Produto> _estoqueProdutos=[]; 
    // private static decimal _saldoDisponivelCaixa;
    // public Transaction? CompraAtual {get; set;}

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