namespace ChainOfResponsibility.Processors;
public class Processador1Real : ProcessadorMoeda {
    public Processador1Real(int estoqueInicial) : 
        base(1.00m, 100) {
            ContadorMoedaEstoque=estoqueInicial;
    }
}