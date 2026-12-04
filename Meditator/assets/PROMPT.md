# Implementação da Etapa 2 — Atividade Prática 09: Padrão Mediator

Atue como um desenvolvedor de software especializado em C#, orientação a objetos e padrões de projeto GoF.

Desenvolva uma aplicação de console em C# para implementar a **Etapa 2 da Atividade Prática 09 — Padrão de Projeto Mediator**, da disciplina de Análise e Projeto de Sistemas OO.

Siga rigorosamente os requisitos descritos abaixo. Priorize uma implementação simples, organizada, didática e compatível com a modelagem UML da Etapa 1.

## 1. Objetivo

Desenvolver um sistema de negociação de produtos entre compradores e um vendedor de diferentes países.

O sistema possui:

- Um comprador brasileiro, que realiza ofertas em reais (BRL).
- Um comprador francês, que realiza ofertas em euros (EUR).
- Um vendedor americano, que cadastra produtos e define seus preços em dólares (USD).
- Um conversor responsável por converter as ofertas para dólares.
- Um objeto Mediator, responsável por centralizar e coordenar a comunicação entre os participantes.

A aplicação deverá permitir que diferentes compradores realizem ofertas, que serão convertidas para dólares e avaliadas pelo vendedor.

## 2. Aplicação do padrão Mediator

Implemente efetivamente o padrão Mediator. Não confunda esse padrão com Chain of Responsibility.

A arquitetura deverá contemplar os seguintes papéis:

- **Mediator:** interface que define as operações de comunicação entre os participantes.
- **ConcreteMediator:** classe `Mediator`, responsável por implementar a comunicação centralizada.
- **Colleague:** classe abstrata que representa a estrutura comum dos participantes da negociação.
- **ConcreteColleague:** classes concretas `CompradorBrasil`, `CompradorFranca` e `VendedorEUA`.

O conversor de moedas deverá ser um serviço auxiliar utilizado pelo Mediator, não sendo necessário representá-lo como um Colleague.

Os compradores, o vendedor e o conversor não devem manter referências diretas uns aos outros para realizar a negociação. Os participantes deverão utilizar o Mediator como intermediário.

## 3. Classes obrigatórias

Implemente, no mínimo, as seguintes classes:

### `IMediator`
Interface que define as operações de comunicação e registro dos participantes.

### `Mediator`
Implementa `IMediator`.

Deve:
- Manter referências para `CompradorBrasil`, `CompradorFranca`, `VendedorEUA` e `ConversorDolar`.
- Disponibilizar métodos para registrar esses participantes.
- Receber propostas dos compradores.
- Identificar a moeda utilizada.
- Solicitar a conversão para dólares.
- Encaminhar a oferta convertida ao vendedor.
- Receber a decisão do vendedor.
- Retornar o resultado ao comprador que realizou a proposta.

O Mediator deve coordenar a negociação, mas não deve assumir as responsabilidades específicas do conversor ou do vendedor.

### `Colleague`
Classe abstrata que representa os participantes da negociação.

Deve manter uma referência ao Mediator e disponibilizar um método para definir essa referência.

### `CompradorBrasil`
Representa o comprador brasileiro.

Deve permitir a realização de ofertas em reais e encaminhar as solicitações ao Mediator.

### `CompradorFranca`
Representa o comprador francês.

Deve permitir a realização de ofertas em euros e encaminhar as solicitações ao Mediator.

### `VendedorEUA`
Representa o vendedor americano.

Deve:
- Permitir o cadastro de produtos.
- Definir os preços dos produtos em dólares.
- Receber ofertas convertidas para dólares.
- Comparar o valor ofertado com o preço solicitado.
- Informar se a oferta foi aceita ou rejeitada.

### `ConversorDolar`
Responsável exclusivamente pela conversão monetária.

Deve:
- Receber uma quantia e sua moeda de origem.
- Converter reais para dólares.
- Converter euros para dólares.
- Retornar o valor convertido.

Não utilizar uma API externa de câmbio. Defina taxas de conversão configuráveis para testes e identifique claramente que são valores hipotéticos, não cotações reais.

### `Aplicativo`
Classe responsável por iniciar o sistema.

Deve:
- Instanciar os objetos.
- Registrar os participantes no Mediator.
- Cadastrar os produtos do vendedor.
- Apresentar o menu de interação.
- Permitir que o usuário escolha um comprador.
- Permitir a seleção de um produto.
- Receber o valor da oferta.
- Apresentar o resultado da negociação.

## 4. Funcionamento da negociação

O método `ProporOferta` do Mediator deverá receber, obrigatoriamente, a quantia ofertada e a unidade monetária utilizada.

Também poderá receber informações adicionais, como o comprador que realizou a proposta e o produto negociado, quando necessárias para identificar corretamente a solicitação e avaliar a oferta.

Implemente o seguinte fluxo:

1. O comprador seleciona um produto e informa o valor que deseja oferecer.
2. O comprador encaminha a solicitação ao Mediator.
3. O Mediator identifica a moeda utilizada.
4. O Mediator solicita ao `ConversorDolar` a conversão para dólares.
5. O Mediator encaminha o valor convertido e o produto negociado ao `VendedorEUA`.
6. O vendedor compara a oferta com o preço cadastrado.
7. O vendedor retorna uma decisão de aceitação ou rejeição.
8. O Mediator recebe essa resposta e a retorna ao comprador.
9. A aplicação apresenta o resultado da negociação.

Considere que uma oferta é aceita quando seu valor convertido para dólares é igual ou superior ao preço definido pelo vendedor.

**Atenção à interpretação do enunciado:** o vendedor é responsável por avaliar as ofertas. Portanto, a oferta convertida deve ser encaminhada ao vendedor, e a resposta de aceitação ou rejeição deve retornar ao comprador.

## 5. Requisitos técnicos

- Utilizar C# e orientação a objetos.
- Utilizar o padrão Mediator de maneira efetiva.
- Utilizar `decimal` para valores monetários, evitando `float` e `double`.
- Utilizar uma enumeração `Moeda` para representar as unidades monetárias.
- Manter cada classe com uma responsabilidade bem definida.
- Utilizar interfaces e classes abstratas quando fizer sentido para a modelagem.
- Evitar dependências desnecessárias.
- Evitar duplicação de código.
- Validar os valores informados pelo usuário.
- Tratar situações em que os objetos necessários ainda não foram registrados no Mediator.
- Não concentrar toda a lógica na classe `Aplicativo` ou na classe `Mediator`.
- Não utilizar bibliotecas externas sem necessidade.

Caso seja necessário, crie classes auxiliares como `Produto` e `ResultadoOferta` para representar os produtos cadastrados e os resultados das negociações.

## 6. Interface de console

Implemente um menu simples e intuitivo.

O usuário deverá poder:

1. Visualizar os produtos cadastrados e seus preços em dólares.
2. Escolher o comprador brasileiro ou francês.
3. Selecionar um produto.
4. Informar o valor da oferta na moeda correspondente ao comprador.
5. Visualizar o valor convertido para dólares.
6. Visualizar se a oferta foi aceita ou rejeitada.
7. Realizar novas negociações sem precisar reiniciar a aplicação.

A interface deverá ser simples, sem necessidade de recursos gráficos.

## 7. Testes de funcionamento

Demonstre o funcionamento do sistema por meio de pelo menos quatro situações:

1. Comprador brasileiro realiza uma oferta aceita.
2. Comprador brasileiro realiza uma oferta rejeitada.
3. Comprador francês realiza uma oferta aceita.
4. Comprador francês realiza uma oferta rejeitada.

Apresente os valores utilizados, as taxas hipotéticas de conversão, os valores convertidos para dólares e os resultados esperados.

## 8. Organização do projeto

Organize o código em arquivos separados, seguindo uma estrutura de pastas coerente.

Apresente:
- A estrutura completa de diretórios.
- O conteúdo integral de cada arquivo.
- Uma breve explicação da responsabilidade de cada classe.
- As instruções necessárias para executar o projeto.

Não omita arquivos nem apresente trechos incompletos de código.

## 9. Revisão crítica da solução

A atividade exige uma revisão crítica da implementação produzida com auxílio de IA.

Após desenvolver o sistema, faça uma análise crítica contemplando:

**O que está correto e por quê?**
- Verifique se o padrão Mediator foi aplicado corretamente.
- Verifique se os papéis Mediator, ConcreteMediator, Colleague e ConcreteColleague estão representados.
- Verifique se a comunicação está centralizada.
- Verifique se as responsabilidades estão distribuídas adequadamente.

**O que está incorreto, inadequado ou incompleto e por quê?**
- Identifique eventuais problemas de arquitetura.
- Identifique dependências desnecessárias.
- Identifique problemas de validação ou conversão monetária.
- Identifique possíveis limitações da solução.

**Quais alterações foram realizadas?**
- Descreva os ajustes feitos durante a implementação e a revisão.
- Explique o que foi modificado e por qual motivo.

**Qual é a justificativa para cada alteração?**
- Relacione as alterações aos conceitos de orientação a objetos e ao padrão Mediator.

A revisão deverá relacionar o código à modelagem UML da Etapa 1, à comunicação centralizada, à redução do acoplamento e às responsabilidades de cada participante.

Não invente alterações que não foram realizadas. Diferencie os ajustes efetivamente feitos dos problemas que ainda precisam ser corrigidos ou validados.

## 10. Formato da resposta

Organize a resposta final nas seguintes seções:

1. Visão geral da solução.
2. Arquitetura e responsabilidades das classes.
3. Estrutura de diretórios.
4. Código-fonte completo de todos os arquivos.
5. Explicação do funcionamento da negociação.
6. Exemplos de execução e testes.
7. Prompt utilizado.
8. Revisão crítica da implementação.
9. Instruções para executar o projeto.

Apresente o código em português sempre que possível, utilizando nomes de classes e métodos coerentes com o enunciado.

Explique os conceitos técnicos importantes de maneira didática, sem introduzir complexidade desnecessária.

## 11. Restrições de escopo

Implemente somente a Etapa 2 da atividade.

Não implemente a extensão da Etapa 3, não adicione um terceiro comprador e não responda às questões teóricas da Etapa 4.

Priorize a conformidade com o enunciado e com o diagrama UML da Etapa 1.

Antes de finalizar, confira todos os requisitos, verifique a consistência entre as classes e, caso tenha acesso ao ambiente de execução, compile e teste o projeto. Informe com transparência quais verificações foram efetivamente realizadas e quais ainda precisam ser feitas.