namespace ChainOfResponsibility.Processors;
public class Processador10Centavos : ProcessadorMoeda {
    public Processador10Centavos(int estoqueInicial) : 
        base(0.10m, 10) {
            ContadorMoedaEstoque=estoqueInicial;
    }
}