namespace Decorator;

class Program  // client program
{
    static void Main()
    {
        // texto simples inicial
        string texto="Olá, Mundo!!";
        ITexto simples=new TextoSimples(texto);
        Console.WriteLine("Texto simples: " + simples.Exibir());

        ITexto negrito=new NegritoDecorator(new TextoSimples(texto));
        Console.WriteLine("c/ negrito: " + negrito.Exibir());

        ITexto caixaAltaNegrito=new NegritoDecorator(
            new CaixaAltaDecorator(
                new TextoSimples(texto)));

        Console.WriteLine("CaixAlta+Negrito: " + caixaAltaNegrito.Exibir());

    }
}