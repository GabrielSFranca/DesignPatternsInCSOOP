// concrete product
public class DocumentoTexto : IDocumento
{
    public string Nome {get;set;}
    private string _conteudo=string.Empty;

    public DocumentoTexto(string nome){
        Nome=nome + ".txt";
    }

    public void Abrir()
    {
        Console.WriteLine($"Abrindo documento: {Nome}");
        Console.WriteLine($"|----CONTEUDO----|\n{_conteudo}\n---------");
    }

    public void Editar(string conteudo) => _conteudo=conteudo;

    public void Salvar()
    {
        Console.WriteLine($"Texto salvo como: {Nome}");
    }
}