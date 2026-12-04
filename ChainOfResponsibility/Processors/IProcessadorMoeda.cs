using ChainOfResponsibility.Models;
namespace ChainOfResponsibility.Processors;
public interface IProcessadorMoeda {
    void DefinirProximo(IProcessadorMoeda? prox);
    bool Processar(decimal valor, Transaction compra);
    bool ProcessarMoeda(int valorCentavos);
}