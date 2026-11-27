# ATIVIDADE PRÁTICA 07: PADRÕES DE PROJETO (DECORATOR) 
# Padrão de projeto: Decorator

## ETAPA 2
Não foi utilizado IA

## ETAPA 3
- Foram criadas duas classes, uma para cada funcionalidade
- 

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

## Como a formatação é representada no console?
Um terminal não renderiza tags HTML como `<b>` e `<i>` por conta própria. Por isso, este exemplo usa sequências de escape ANSI para os estilos visuais:

| Formatação | Código ANSI de início | Código ANSI para encerrar o estilo |
|---|---|---|
| Negrito | `ESC[1m` | `ESC[22m` |
| Itálico | `ESC[3m` | `ESC[23m` |
| Sublinhado | `ESC[4m` | `ESC[24m` |
| Tachado | `ESC[9m` | `ESC[29m` |
| Caixa alta | Converte as letras para maiúsculas | Não precisa de código visual |

`ESC` representa o caractere de escape `\u001b`, não as letras E-S-C. A classe `FormatacaoConsole` centraliza esses códigos. Os encerramentos desligam o estilo específico, ajudando a permitir combinações.

`CaixaAltaDecorator` transforma somente o texto em maiúsculas e preserva as sequências ANSI dos outros decoradores, permitindo combiná-lo antes ou depois das demais formatações.

Se o terminal não suportar uma sequência ANSI, poderá não exibir aquele estilo corretamente. Nesse caso, a alternativa é mostrar marcadores textuais, como `[NEGRITO]texto[/NEGRITO]`, ou usar uma interface gráfica/HTML para renderização real.

## Papéis do padrão Decorator
- `ITexto`: Component.
- `TextoSimples`: ConcreteComponent.
- `DecoradorTexto`: Decorator abstrato.
- `NegritoDecorator`, `ItalicoDecorator`, `SublinhadoDecorator`, `TachadoDecorator` e `CaixaAltaDecorator`: ConcreteDecorators.

Cada decorador recebe um `ITexto`, portanto pode envolver `TextoSimples` ou outro decorador e criar combinações sem uma classe para cada combinação possível.








