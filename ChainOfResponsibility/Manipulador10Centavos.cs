namespace ChainOfResponsibility;

public class Manipulador10Centavos: IManipuladorMoeda {

    public decimal moeda=10.0m;
    public bool Processar(decimal moeda)
    {
        return false;
    }
    protected bool PodeProcessar(decimal moeda)
    {
        return false;
    }
}