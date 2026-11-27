namespace Decorator;
public class CaixaAltaDecorator : TextDecorator
{
    public CaixaAltaDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        return _texto.Exibir().ToUpper();
    }
}
