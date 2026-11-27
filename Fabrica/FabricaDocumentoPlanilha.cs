public class FabricaDocumentoPlanilha : IFabricaDocumento
{
    public IDocumento CriarDocumento(string nome) { return new DocumentoPlanilha(nome); }
}
