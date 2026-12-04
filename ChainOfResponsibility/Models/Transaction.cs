using System.Collections;
namespace ChainOfResponsibility.Models;

public class Transaction(decimal valorProduto) {
    public decimal ValorProduto {get;} = valorProduto;
    public List<int> MoedasInseridas=[];
    public decimal ValorInserido => MoedasInseridas.Sum(centavos => centavos / 100m);

    public List<decimal> IntParaCentavos()
    {
        List<decimal> moedasLst=[];

        foreach (int moedaInt in MoedasInseridas)
        {
            if (moedaInt == 100)
            {
                moedasLst.Add(1.0m);
            } else if(moedaInt == 50)
            {
                moedasLst.Add(0.50m);
            } else if(moedaInt == 25)
            {
                moedasLst.Add(0.25m);
            } else if(moedaInt == 10)
            {
                moedasLst.Add(0.10m);
            }else{
                moedasLst.Add(0.5m);
            }
        }
        return moedasLst;
    }
    // retorna a soma da lista
    public static decimal SomarMoedas(List<decimal> moedasCent)
    {
        decimal soma=0.0m;
        foreach (decimal moedaCent in moedasCent)
        {
            soma=soma+moedaCent;
        }
        return soma;
    }

    public static Stack<decimal> OrdenarListaETransformarEmPilha(List<decimal> moedasCent)
    {
        // ordena a lista
        moedasCent.Sort();
        var pilhaMoedas=new Stack<decimal>();
        foreach (decimal moedaCent in moedasCent)
        {
            pilhaMoedas.Push(moedaCent);
        }
        return pilhaMoedas;
    }

    public bool TransacaoValida() { return ValorInserido >= ValorProduto; }

    public decimal CalcularTroco(decimal valorInserido) {
        if (TransacaoValida()) 
            return valorInserido - ValorProduto;

        return 0;
    }

    public void AdicionarMoeda(int centavos) {
        if(centavos is not (5 or 10 or 50 or 100))
            throw new ArgumentOutOfRangeException(nameof(centavos));
        
        MoedasInseridas.Add(centavos);
    }
    // public void ValorInserido()
    // {
    //     return 
    // }









    // public decimal CalcularTroco()
    // {
    //     return ValorInserido-ValorProduto;
    // }


}



    // public Produto ProdutoSelecionado { 
    //     get; 
    //     set; 
    //     }
    // public decimal Troco{get;set;}