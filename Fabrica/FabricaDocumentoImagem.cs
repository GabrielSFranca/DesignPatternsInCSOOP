public class FabricaDocumentoImagem : IFabricaDocumento
{
    public IDocumento CriarDocumento(string nome) { return new DocumentoImagem(nome);}
    
}