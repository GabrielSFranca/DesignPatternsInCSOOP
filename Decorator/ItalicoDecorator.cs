namespace Decorator;
public class ItalicoDecorator : TextDecorator
{
    public ItalicoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        return $"<i>{_texto.Exibir()}</i>";
    }
}