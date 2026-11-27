namespace Decorator;
// decorador concreto negrito
public class NegritoDecorator : TextDecorator
{
    public NegritoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        // envolve o texto exibido anteriormente com a formatacao negrito
        return $"<b>{_texto.Exibir()}</b>";
    }
}