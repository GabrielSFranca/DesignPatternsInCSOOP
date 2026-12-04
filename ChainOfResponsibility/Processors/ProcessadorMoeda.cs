using ChainOfResponsibility.Models;
namespace ChainOfResponsibility.Processors;

public abstract class ProcessadorMoeda(decimal valor, int denominacao) : IProcessadorMoeda {
    private readonly decimal _valorResponsavel = valor;
    private readonly int _denominacao = denominacao;
    private IProcessadorMoeda? _proximo;
    protected int ContadorMoedaEstoque;

    public void DefinirProximo(IProcessadorMoeda? proximo) {
        _proximo=proximo;
    }

    public void IncrementaUmaUnidadeMoeda() { ContadorMoedaEstoque++; }

    public bool Processar(decimal valor, Transaction compra)
    {
        if(valor == _valorResponsavel)
        {
            IncrementaUmaUnidadeMoeda();
            System.Console.WriteLine($" Handler Moeda {_denominacao}, {_valorResponsavel}, prox {_proximo} ");
            return true;
        }
        return _proximo?.Processar(valor, compra) ?? false;
    }

    public bool ProcessarMoeda(int valorCentavos)
    {
        if(valorCentavos == _denominacao)
        {
            IncrementaUmaUnidadeMoeda();
            return true;
        }

        return _proximo?.ProcessarMoeda(valorCentavos) ?? false;
    }

}
        // int contador=0;
        // foreach(int moeda in moedas)
        // {
        //     if(moeda == _denominacao)
        //     {
        //         contador++;
        //         IncrementaUmaUnidadeMoeda();
        //     }
        // }

        // if (contador > 0) return true;

        // return _proximo?.ProcessarMoeda(moedas) ?? false;



    // protected ProcessadorMoeda proximo;
    // protected abstract bool Aceitar(decimal valor);
    // public void DefinirProximo(ProcessadorMoeda processador)
    // {
    //     proximo=processador;
    // }
    // public void Processar(decimal valor)
    // {
        
    // }
