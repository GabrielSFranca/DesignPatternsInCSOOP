public class FabricaDocumentoTexto : IFabricaDocumento
{
    public IDocumento CriarDocumento(string nome) { return new DocumentoTexto(nome);}
    
}