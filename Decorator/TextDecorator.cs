namespace Decorator;
// decorador abstrato
public abstract class TextDecorator : ITexto
{
    protected ITexto _texto;
    protected TextDecorator(ITexto texto)
    {
        _texto=texto;
    }

    public virtual string Exibir()
    {
        return _texto.Exibir();
    }
}