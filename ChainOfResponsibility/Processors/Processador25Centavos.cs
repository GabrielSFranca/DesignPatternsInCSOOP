namespace ChainOfResponsibility.Processors;
public class Processador25Centavos : ProcessadorMoeda {
    public Processador25Centavos(int estoqueInicial) : 
        base(0.25m, 25) {
            ContadorMoedaEstoque=estoqueInicial;
    }
}