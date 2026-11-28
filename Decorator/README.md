# ATIVIDADE PRÁTICA 07: PADRÕES DE PROJETO (DECORATOR) 
# Padrão de projeto: Decorator

Exemplo de aplicação do padrão Decorator usando texto simples e cinco funcionalidades combináveis:

- `NegritoDecorator`
- `ItalicoDecorator`
- `SublinhadoDecorator`
- `TachadoDecorator`
- `CaixaAltaDecorator`

## Requisitos
- .NET 8 SDK
- Terminal que suporte sequências ANSI para exibir negrito, itálico, sublinhado e tachado. O terminal integrado do VS Code e o Windows Terminal normalmente oferecem esse suporte.

## Executar
No terminal, dentro desta pasta:

```bash
dotnet run
```

## ETAPA 2
Não foi utilizado IA

## ETAPA 3
1. Quais classes você criou e por quê? Foram criadas duas classes, uma para cada decorador de texto.

2. Por que o padrão Decorator permitiu adicionar essas funcionalidades sem modificar as classes existentes?

Porque o padrão Decorator permite adicionar comportamentos a um objeto por meio de classes que o envolvem (wrappers).

Os novos decoradores implementam a mesma interface do componente original e recebem outro objeto ITexto em seus construtores.

Dessa forma, foi possível adicionar novas funcionalidades sem alterar o editor básico, a interface ou os decoradores existentes. Isso demonstra o princípio de extensão do padrão Decorator.

3. Como o encadeamento dos decoradores funciona?

O encadeamento acontece quando um decorador recebe outro decorador como parâmetro.

Cada decorador aplica sua própria funcionalidade e pode delegar a obtenção do texto ao componente que está envolvendo.

Por exemplo:
ITexto texto = new SublinhadoDecorator(
    new NegritoDecorator(
        new CaixaAltaDecorator(
            new TextoSimples("Olá, mundo!")
        )
    )
);


O funcionamento ocorre de dentro para fora:
1. TextoSimples fornece o texto original.
2. CaixaAltaDecorator transforma o texto em maiúsculas.
3. NegritoDecorator adiciona a tag <strong>.
4. SublinhadoDecorator adiciona a tag \<u\>\.\
O resultado é um texto com três funcionalidades combinadas.

4. Qual é a diferença entre criar um único decorador responsável por todas as formatações e criar um decorador separado para cada funcionalidade?

Um único decorador responsável por todas as formatações precisaria controlar diferentes funcionalidades, provavelmente utilizando atributos e condicionais. Isso concentraria várias responsabilidades em uma classe.

Já a criação de um decorador para cada funcionalidade permite separar as responsabilidades. Cada classe implementa apenas uma formatação, facilitando a combinação, a reutilização e a manutenção do código.

5. O que aconteceria se o sistema tivesse sido implementado criando uma classe para cada combinação possível?

A quantidade de classes cresceria rapidamente conforme novas formatações fossem adicionadas.

Por exemplo, considerando três funcionalidades — negrito, itálico e sublinhado — já existem sete combinações possíveis de uma ou mais formatações:
- TextoNegrito
- TextoItalico
- TextoSublinhado
- TextoNegritoItalico
- TextoNegritoSublinhado
- TextoItalicoSublinhado
- TextoNegritoItalicoSublinhado
Com a adição de novas funcionalidades, o número de combinações aumentaria ainda mais. Isso provocaria a criação de muitas classes, dificultando a organização, a reutilização e a manutenção do sistema.

6. Compare essa abordagem com a solução baseada em Decorator.
Critério	Classe para cada combinação	Padrão Decorator
Quantidade de classes	Cresce conforme as combinações aumentam.	Uma classe para cada funcionalidade.
Possibilidade de combinação	Depende de classes previamente implementadas.	Permite combinar decoradores dinamicamente.
Facilidade de extensão	Novas funcionalidades podem exigir várias classes adicionais.	Basta criar um novo decorador.
Manutenção	Pode se tornar difícil devido à quantidade de classes e duplicação de código.	Mais simples, pois cada decorador possui uma responsabilidade específica.

O padrão Decorator oferece maior flexibilidade porque permite combinar funcionalidades sem precisar criar uma classe para cada combinação possível.

## ETAPA 4
1. Qual é o principal problema dessa abordagem à medida que novas funcionalidades são adicionadas? O principal problema é o aumento da complexidade da classe EditorDeTexto. Como todas as formatações são controladas pela mesma classe, cada nova funcionalidade exige a inclusão de novos atributos, condicionais e regras de formatação. Consequentemente, a classe passa a concentrar muitas responsabilidades, tornando o código mais complexo e difícil de manter.

2. O que tende a acontecer com a classe EditorDeTexto quando novas formatações são solicitadas?

A classe tende a crescer continuamente, acumulando mais atributos, métodos e estruturas condicionais (if).
Além disso, a interação entre as diferentes formatações pode gerar condições cada vez mais complexas. Alterações em uma funcionalidade também podem afetar o comportamento de outras, aumentando o risco de erros.

3. Essa abordagem viola algum princípio de projeto discutido em aula? Justifique.

Sim. Principalmente o Princípio Aberto/Fechado (Open/Closed Principle — OCP).
Esse princípio estabelece que uma classe deve estar aberta para extensão, mas fechada para modificação.
Na solução alternativa, sempre que uma nova formatação é solicitada, a classe EditorDeTexto precisa ser modificada para incluir novos atributos e condicionais.
Portanto, a implementação não segue adequadamente esse princípio, pois a adição de funcionalidades depende de alterações na classe existente.

4. Como o padrão Decorator modifica essa estrutura?
O padrão Decorator distribui as funcionalidades de formatação em classes separadas.
Em vez de concentrar todas as regras em EditorDeTexto, cada decorador é responsável por uma funcionalidade específica, como negrito, itálico, sublinhado, tachado ou caixa alta.
Esses decoradores envolvem um objeto que implementa a interface ITexto, permitindo combinar diferentes funcionalidades dinamicamente.
Assim, novas formatações podem ser adicionadas por meio da criação de novos decoradores, sem modificar as classes existentes.

5. Em que situação uma solução mais simples, sem Decorator, poderia ser suficiente?
Uma solução mais simples poderia ser suficiente quando o sistema possui poucas funcionalidades de formatação, requisitos bem definidos e pouca possibilidade de expansão.
Por exemplo, se o editor precisasse oferecer apenas negrito e itálico, sem necessidade de novas funcionalidades ou combinações complexas, uma implementação direta com atributos e condicionais poderia atender ao problema sem introduzir a estrutura adicional do padrão Decorator.
O uso de um padrão de projeto deve ser justificado pelas necessidades do sistema, evitando complexidade desnecessária.







