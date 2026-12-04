using ChainOfResponsibility.Models;
using ChainOfResponsibility.Processors;

namespace ChainOfResponsibility;

public class VendingMachine
{
    private readonly List<Produto> _produtos = new();
    private readonly IProcessadorMoeda _inicioCadeia;
    public List<int> ListaMoedas=new();
    public Transaction? CompraAtual { get; private set; }
    
    public VendingMachine() {
        _inicioCadeia = CriarCadeiaDeProcessadores();
        CadastrarProduto(new Produto("Coca-Cola", "refrigerante 400ml", 2.99m, 12));
        CadastrarProduto(new Produto("Nestlè", "barra chocolate", 2.75m, 10));
        CadastrarProduto(new Produto("Kapo", "suco cx laranja", 1.38m, 9));
    }

    /// <summary>Adiciona um produto ao catálogo da máquina.</summary>
    public void CadastrarProduto(Produto produto) {
        ArgumentNullException.ThrowIfNull(produto);
        if (_produtos.Any(p => p.Id == produto.Id))
            throw new InvalidOperationException("Já existe um produto com esse identificador.");
        _produtos.Add(produto);
    }

    /// <summary>Retorna os produtos cadastrados.</summary>
    public IReadOnlyList<Produto> ListarProdutos()
    {
        return _produtos.AsReadOnly();
    }

    /// <summary>Seleciona um produto e inicia uma nova compra.</summary>
    public bool CriarCompraESelecProdPorID(int idProduto)
    {
        return CriarCompraESelecProdPorID(idProduto, out _);
    }

    public bool CriarCompraESelecProdPorID(int idProduto, out Produto? produtoSelecionado)
    {
        produtoSelecionado = _produtos.Find(prod => prod.Id == idProduto);
        if (produtoSelecionado is null || produtoSelecionado.QuantidadeEstoque <= 0)
            return false;

        CompraAtual = new Transaction(produtoSelecionado.Preco);
        return true;
    }


    public Produto? SelectProdPorID(int idProduto)
    {
        var produto = _produtos.Find(prod => prod.Id == idProduto);
        if (produto is null || produto.QuantidadeEstoque <= 0)
            return null;
        return produto;
    }


    public void CriarCompra(int idProduto) {
        var produto=SelectProdPorID(idProduto);
        if(produto is not null)
            CompraAtual= new Transaction(produto.Preco);
    }

    public void InserirMoeda(int centavos) {
        if(CompraAtual is null) return;

        CompraAtual.AdicionarMoeda(centavos);

        if(!_inicioCadeia.Processar(centavos / 100m, CompraAtual))
            throw new InvalidOperationException("cadeia nao reconheceu moeda");
    }

    public static IProcessadorMoeda CriarCadeiaDeProcessadores() {
        var real1=new Processador1Real(90);
        var cent50=new Processador50Centavos(90);
        var cent25=new Processador25Centavos(90);
        var cent10=new Processador10Centavos(90);
        var cent5=new Processador5Centavos(90);

        real1.DefinirProximo(cent50);
        cent50.DefinirProximo(cent25);
        cent25.DefinirProximo(cent10);
        cent10.DefinirProximo(cent5);

        return real1;
    }
}



    // /// <summary>Envia uma moeda ao primeiro responsável da cadeia.</summary>
    // public bool InserirMoeda(decimal valor)
    // {
    //     if (CompraAtual is null)
    //         throw new InvalidOperationException("Selecione um produto antes de inserir moedas.");
    //     if (CompraAtual.Finalizada)
    //         throw new InvalidOperationException("A compra atual já foi finalizada.");

    //     return _inicioCadeia.Processar(valor, CompraAtual);
    // }

    // /// <summary>Finaliza a compra quando o pagamento é suficiente e retorna o troco devido.</summary>
    // public decimal FinalizarCompra()
    // {
    //     if (CompraAtual is null)
    //         throw new InvalidOperationException("Não há uma compra em andamento.");

    //     return CompraAtual.Finalizar();
    // }

    /// <summary>Cria e encadeia os cinco responsáveis exigidos na Etapa 2.</summary>
    // private static IProcessadorMoeda CriarCadeiaDeProcessadores()
    // {
    //     var cincoCentavos = new ProcessadorCincoCentavos();
    //     var dezCentavos = new ProcessadorDezCentavos();
    //     var vinteECincoCentavos = new ProcessadorVinteECincoCentavos();
    //     var cinquentaCentavos = new ProcessadorCinquentaCentavos();
    //     var umReal = new ProcessadorUmReal();

    //     cincoCentavos.DefinirProximo(dezCentavos);
    //     dezCentavos.DefinirProximo(vinteECincoCentavos);
    //     vinteECincoCentavos.DefinirProximo(cinquentaCentavos);
    //     cinquentaCentavos.DefinirProximo(umReal);

    //     return cincoCentavos;
    // }