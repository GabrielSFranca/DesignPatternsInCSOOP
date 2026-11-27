// concrete product
public class DocumentoImagem : IDocumento
{
    public string Nome {get;set;}
    private string _conteudo=string.Empty;

    public DocumentoImagem(string nome){
        Nome=nome + ".png";
    }

    public void Abrir()
    {
        Console.WriteLine($"Abrindo imagem: {Nome}");
        Console.WriteLine($"|----DESCRICAO----|\n{_conteudo}\n---------");
    }

    public void Editar(string conteudo) => _conteudo=conteudo;

    public void Salvar()
    {
        Console.WriteLine($"Imagem salva como: {Nome}");
    }
}