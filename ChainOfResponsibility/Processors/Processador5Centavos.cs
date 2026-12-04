namespace ChainOfResponsibility.Processors;
public class Processador5Centavos : ProcessadorMoeda {
    public Processador5Centavos(int estoqueInicial) : 
        base(0.05m, 5){
            ContadorMoedaEstoque=estoqueInicial;
    }
}