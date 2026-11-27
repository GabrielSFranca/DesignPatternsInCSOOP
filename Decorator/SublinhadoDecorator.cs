namespace Decorator;
public class SublinhadoDecorator : TextDecorator
{
    public SublinhadoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        return $"<u>{_texto.Exibir()}</u>";
    }
}
