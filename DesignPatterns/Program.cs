using System;
// interface component
public interface ITexto
{
    string Exibir();
}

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

// decorador concreto negrito
public class NegritoDecorator : TextDecorator
{
    public NegritoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        // envolve o texto exibido anteriormente com a formatacao negrito
        return $"<b>{_texto.Exibir}</b>";
    }
}

public class ItalicoDecorator : TextDecorator
{
    public ItalicoDecorator(ITexto texto): base(texto){}

    public override string Exibir()
    {
        return $"<i>{_texto.Exibir}</i>";
    }
}

class Program
{
    static void Main()
    {
        // texto simples inicial
        ITexto meuTexto=new TextoSimples("Olá, Mundo!!!");
        Console.WriteLine("Texto simples: " + meuTexto.Exibir());

        ITexto textoNegrito=new NegritoDecorator(meuTexto);
        Console.WriteLine("c/ negrito: " + textoNegrito.Exibir());
        
        ITexto textoNegritoItalico=new ItalicoDecorator(new NegritoDecorator(meuTexto));
        Console.WriteLine("Negrito + Italico: " + textoNegritoItalico.Exibir());
    }
}





// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
