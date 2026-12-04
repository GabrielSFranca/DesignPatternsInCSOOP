namespace ChainOfResponsibility.Processors;
public class Processador50Centavos : ProcessadorMoeda {
    public Processador50Centavos(int estoqueInicial) : 
        base(0.50m, 50){
            ContadorMoedaEstoque=estoqueInicial;
    }
}