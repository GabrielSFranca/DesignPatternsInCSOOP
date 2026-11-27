namespace Decorator;
public class TachadoDecorator : TextDecorator
{
    public TachadoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        return $"<s>{_texto.Exibir()}</s>";
    }
}
