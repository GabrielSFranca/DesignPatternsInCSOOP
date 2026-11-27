// using GerenciadorDocumentos;

// // Cliente do padrão. A única parte que conhece as fábricas concretas é este
// // "mapa de fábricas". Depois de escolhida a fábrica, tudo o que o programa faz
// // usa apenas as interfaces FabricaDocumento e Documento.
// var fabricas = new Dictionary<string, (string Rotulo, FabricaDocumento Fabrica)>
// {
//     ["1"] = ("Texto", new FabricaDocumentoTexto()),
//     ["2"] = ("Planilha", new FabricaDocumentoPlanilha()),
//     ["3"] = ("Apresentação", new FabricaDocumentoApresentacao()),
// };

// while (true)
// {
//     Console.WriteLine();
//     Console.WriteLine("=== Gerenciador de Documentos ===");
//     Console.WriteLine("1 - Criar novo documento");
//     Console.WriteLine("2 - Abrir documento existente");
//     Console.WriteLine("0 - Sair");

//     var opcao = Ler("Opção: ");
//     if (opcao == "0") break;
//     if (opcao != "1" && opcao != "2")
//     {
//         Console.WriteLine("Opção inválida.");
//         continue;
//     }

//     Console.WriteLine("Tipo de documento:");
//     foreach (var (chave, item) in fabricas)
//         Console.WriteLine($"{chave} - {item.Rotulo}");

//     var tipo = Ler("Tipo: ");
//     if (!fabricas.TryGetValue(tipo, out var escolhida))
//     {
//         Console.WriteLine("Tipo inválido.");
//         continue;
//     }

//     var nome = Ler("Nome do documento: ");

//     try
//     {
//         // Chamada do Factory Method: o cliente não usa "new" em nenhum documento concreto.
//         Documento documento = escolhida.Fabrica.CriarDocumento(nome);

//         if (opcao == "2") documento.Abrir();
//         MenuDocumento(documento);
//     }
//     catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
//     {
//         Console.WriteLine($"Erro: {ex.Message}");
//     }
// }

// static void MenuDocumento(Documento documento)
// {
//     while (true)
//     {
//         Console.WriteLine();
//         Console.WriteLine("1 - Abrir (carregar e exibir)");
//         Console.WriteLine("2 - Editar");
//         Console.WriteLine("3 - Salvar");
//         Console.WriteLine("0 - Voltar");

//         switch (Ler("Opção: "))
//         {
//             case "1":
//                 documento.Abrir();
//                 break;
//             case "2":
//                 documento.Editar(Ler("Novo conteúdo: "));
//                 Console.WriteLine("Conteúdo atualizado (ainda não salvo).");
//                 break;
//             case "3":
//                 documento.Salvar();
//                 break;
//             case "0":
//                 return;
//             default:
//                 Console.WriteLine("Opção inválida.");
//                 break;
//         }
//     }
// }

// static string Ler(string pergunta)
// {
//     Console.Write(pergunta);
//     var linha = Console.ReadLine();
//     if (linha is null) Environment.Exit(0); // fim da entrada (ex.: Ctrl+D)
//     return linha.Trim();
// }