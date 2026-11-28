namespace ChainOfResponsibility;

interface IManipuladorMoeda
{
    // IManipuladorMoeda proximo;
    public bool DefinirProximo();
    public bool Processar(decimal moeda);
    protected bool PodeProcessar(decimal moeda);
    
}