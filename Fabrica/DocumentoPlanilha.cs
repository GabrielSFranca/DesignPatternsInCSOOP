// concrete product
public class DocumentoPlanilha : IDocumento
{
    public string Nome {get;set;}
    private string _conteudo=string.Empty;

    public DocumentoPlanilha(string nome){
        Nome=nome + ".xlsx";
    }

    public void Abrir()
    {
        Console.WriteLine($"Abrindo documento: {Nome}");
        Console.WriteLine($"|----CONTEUDO----|\n{_conteudo}\n---------");
    }

    public void Editar(string conteudo) => _conteudo=conteudo;

    public void Salvar()
    {
        Console.WriteLine($"Planilha salva como: {Nome}");
    }
}