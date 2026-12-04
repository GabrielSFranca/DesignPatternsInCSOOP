
using System.Collections.Generic;
using System.Linq;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

public interface IMediator
{
    void RegistrarVendedor(VendedorEUA vendedor);
    void ProporOferta(decimal quantia, Moeda moeda, Colleage comprador, Produto produto);

}

// Models
public enum Moeda
{
    BRL, // Real brasileiro
    EUR, // Euro
    USD  // Dólar americano
}


public class Produto
{
    public int Id { get; }
    public string Nome { get; }
    public decimal PrecoUSD { get; }

    public Produto(int id, string nome, decimal precoUSD)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(id), "O identificador deve ser positivo.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome do produto é obrigatório.", nameof(nome));

        if (precoUSD <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(precoUSD), "O preço deve ser positivo.");

        Id = id;
        Nome = nome.Trim();
        PrecoUSD = precoUSD;
    }
}


public class MediadorNegociacao : IMediator
{
    public CompradorBrasil? CompBR {get;set;}
    public CompradorFranca? CompFR {get;set;}

    public VendedorEUA? Vendedor {get;set;}
    

    public List<CompradorBrasil> Compradores=[];

    public void RegistrarComprador(CompradorBrasil comprador)
    {
        Compradores.Add(comprador);
    }
    public void RegistrarVendedor(VendedorEUA vendedor)
    {
        Vendedor=vendedor;
        vendedor.DefinirMediator(this)
    }
    public void ProporOferta(decimal quantia, Moeda moeda, Colleage comprador, Produto produto)
    {
        /*
        O método deverá: 
 receber a oferta; 
 identificar a moeda utilizada; 
 solicitar ao ConversorDolar a conversão do valor para dólares; 
 encaminhar o valor convertido ao vendedor; 
 verificar se a oferta é aceita; 
 retornar a resposta correspondente. 
        */
    }
}

public abstract class Colleage
{
    protected IMediator mediator;

    protected Colleage(IMediator mediador)
    {
        mediator=mediador;
    }
}

public class CompradorBrasil : Colleage
{
    public CompradorBrasil(IMediator mediador) : base(mediador)
    {
    }

    public void ProporOferta(decimal valor)
    {
        
    }

    public void ReceberResposta(bool aceita)
    {
        
    }
}

public class CompradorFranca : Colleage
{
    public CompradorFranca(IMediator mediador) : base(mediador)
    {
    }

    public void ProporOferta(decimal valor)
    {
        
    }

    public void ReceberResposta(bool aceita)
    {
        
    }
}


public class ConversorMoedaDollar(decimal dolaresPorReal, decimal dolaresPorEuro)
{

    public decimal DolaresPorReal { get; set; } = dolaresPorReal;
    public decimal DolaresPorEuro { get; set; } = dolaresPorEuro;

    public decimal ConverterParaDollar(decimal valor, Moeda moeda)
    {
        if(moeda == Moeda.BRL)
        {
            return valor*DolaresPorReal;
        }

        return valor*DolaresPorEuro;
    }
}



public class VendedorEUA : Colleage
{
    public List<Produto> Produtos=new();


    public VendedorEUA(IMediator mediador) : base(mediador)
    {
    }


    public Produto? ObterProduto(int id)
    {
        return Produtos.Find(prod => prod.Id == id);
    }

    public bool AvaliarOferta(decimal valorOfertaDollar, Produto produto)
    {
        Produto? prod=ObterProduto(produto.Id);

        if(valorOfertaDollar < produto.PrecoUSD || prod is null)
        {
            return false;
        }

        return true;
    }


}

