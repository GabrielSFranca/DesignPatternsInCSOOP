namespace ChainOfResponsibility.Models;
public class Produto(string marca, string nome, decimal preco, int qtdInit = 1)
{
    private static int _ultimoId;
    public int Id { get; } = Interlocked.Increment(ref _ultimoId);
    public string Nome { get; } = nome;
    public string Marca { get; } = marca;
    public decimal Preco { get; } = preco;
    public int QuantidadeEstoque { get; private set; } = qtdInit;
    public void AdicionarUnidade(int quantidade=1)
    {
        QuantidadeEstoque+=quantidade;         // acumulador
    }

    public override string ToString() {
        return $"[{QuantidadeEstoque}] {Nome} {Marca} - R${Preco}";
    }

}