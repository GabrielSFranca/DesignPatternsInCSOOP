class Program
{
    // client program
    static void Main()
    {
        IFabricaDocumento fabrica;
        
        fabrica=new FabricaDocumentoTexto();
        IDocumento docTxt=fabrica.CriarDocumento("novo");
        
        docTxt.Editar("conteúdo editado");
        docTxt.Abrir();
        docTxt.Salvar();

        fabrica= new FabricaDocumentoApresentacao();
        IDocumento docPpt=fabrica.CriarDocumento("apres");
        
        docPpt.Abrir();
        docPpt.Editar("Apresentação editada");
        docPpt.Abrir();
        docPpt.Salvar();


    }
        // TestarDocumento(new FabricaDocumentoTexto(), "relatorio", "Conteudo do relatorio.");
        // TestarDocumento(new FabricaDocumentoPlanilha(), "orcamento", "Dados do orcamento.");
        // TestarDocumento(new FabricaDocumentoApresentacao(), "proposta", "Conteudo da proposta.");

    // private static void TestarDocumento(IFabricaDocumento fabrica, string nome, string conteudo)
    // {
    //     IDocumento documento = fabrica.CriarDocumento(nome);
    //     documento.Abrir();
    //     documento.Editar(conteudo);
    //     documento.Salvar();
    //     Console.WriteLine();
    // }
}
