namespace Decorator;
// component concreto
public class TextoSimples : ITexto
{
    private readonly string _conteudo;
    public TextoSimples(string conteudo)
    {
        _conteudo=conteudo;
    }

    public string Exibir()
    {
        return _conteudo;
    }
}
