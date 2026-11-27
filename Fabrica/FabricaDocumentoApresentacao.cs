public class FabricaDocumentoApresentacao : IFabricaDocumento
{
    public IDocumento CriarDocumento(string nome) { return new DocumentoApresentacao(nome); }
}
