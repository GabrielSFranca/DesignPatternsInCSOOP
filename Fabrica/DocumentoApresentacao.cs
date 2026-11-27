// concrete product
public class DocumentoApresentacao : IDocumento
{
    public string Nome {get;set;}
    private string _conteudo=string.Empty;

    public DocumentoApresentacao(string nome){
        Nome=nome + ".ppt";
    }

    public void Abrir()
    {
        Console.WriteLine($"Abrindo documento: {Nome}");
        Console.WriteLine($"|----CONTEUDO----|\n{_conteudo}\n---------");
    }

    public void Editar(string conteudo) => _conteudo=conteudo;

    public void Salvar()
    {
        Console.WriteLine($"Apresentacao salva como: {Nome}");
    }
}