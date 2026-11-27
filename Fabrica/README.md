# ATIVIDADE PRÁTICA 04
# Padrão de Projeto Factory Method

## ETAPA 3: adicionando documentos de imagem
O suporte a imagens foi acrescentado com duas classes:

- `DocumentoImagem`: produto concreto que implementa `IDocumento`. Representa uma imagem, usa a extensao `.png` e implementa as operacoes de abrir, editar e salvar previstas pela interface.
- `FabricaDocumentoImagem`: fabrica concreta que implementa `IFabricaDocumento` e cria um `DocumentoImagem`.

Nenhuma classe ou interface preexistente precisou ser alterada. O cliente pode selecionar `FabricaDocumentoImagem` por meio de `IFabricaDocumento` e continuar usando o produto por meio de `IDocumento`.

### Por que o Factory Method permite essa extensao?

O cliente depende das abstracoes (`IFabricaDocumento` e `IDocumento`), nao das implementacoes concretas. Cada novo tipo pode ser acrescentado com seu produto concreto e sua fabrica concreta, mantendo intactas as implementacoes existentes. Isso segue o principio Aberto/Fechado: o sistema fica aberto para extensao e fechado para modificacao do codigo existente.

### Comparacao com uma fabrica unica baseada em condicionais

Uma fabrica unica poderia escolher o produto usando `if/else` (ou `switch`) com base no tipo solicitado. Para adicionar imagens, seria necessario modificar essa fabrica e incluir mais uma condicao e uma construcao de `DocumentoImagem`. Cada novo formato aumentaria esse bloco de decisao, concentrando mudancas em uma classe existente e criando risco de regressao nos casos ja suportados.

Com Factory Method, a escolha da implementacao fica distribuida entre fabricas concretas. A nova fabrica adiciona o caso de imagem sem editar as fabricas existentes; o cliente usa a mesma abstracao e escolhe qual fabrica fornecer.
