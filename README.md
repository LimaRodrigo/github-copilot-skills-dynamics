# GitHub Copilot Skills para Dynamics 365

Este repositório reúne Skills para o GitHub Copilot com foco em desenvolvimento Dynamics 365 / Dataverse. A ideia é transformar padrões técnicos, checklists e boas práticas em instruções reutilizáveis para que o Copilot consiga trabalhar com mais contexto, consistência e segurança.

## O que é uma Skill no GitHub Copilot

Uma Skill é um pacote de instruções que o Copilot pode carregar quando a tarefa do usuário combina com um cenário específico. Ela normalmente fica em uma pasta própria e contém um arquivo obrigatório chamado `SKILL.md`, além de arquivos opcionais como templates, scripts, exemplos e referências.

No GitHub Copilot, uma Skill pode ser usada para especializar o comportamento do agente em tarefas como:

- gerar plugins seguindo um padrão da equipe;
- revisar código com uma checklist específica;
- aplicar regras de segurança, performance e arquitetura;
- executar scripts auxiliares;
- consultar exemplos e materiais de referência sem depender de prompts longos a cada uso.

Quando o Copilot decide usar uma Skill, ele injeta o conteúdo do `SKILL.md` no contexto do agente e disponibiliza os arquivos da pasta da Skill. Por isso, o `SKILL.md` deve explicar claramente quando a Skill deve ser usada e qual processo o Copilot deve seguir.

## Estrutura recomendada

Para Skills específicas de um repositório, use a pasta `.github/skills`:

```text
.github/
+-- skills/
    +-- nome-da-skill/
        +-- SKILL.md
        +-- assets/
        |   +-- template-ou-checklist.md
        +-- references/
            +-- boas-praticas.md
```

Cada Skill deve ter sua própria pasta. O nome da pasta e o campo `name` do `SKILL.md` devem ser em minúsculas e usar hífens no lugar de espaços.

Exemplo de frontmatter:

```yaml
---
name: d365-plugin-generator
description: Generate, review, and refactor Dynamics 365 / Dataverse plugins. Use when creating new plugins, reviewing plugin code, or refactoring existing plugins.
---
```

## Skill disponível neste repositório

### `d365-plugin-generator`

Local: `.github/skills/d365-plugin-generator/SKILL.md`

Skill para criação, revisão e refatoração de plugins Dynamics 365 / Dataverse. Ela orienta o Copilot a:

- validar contexto do projeto antes de gerar código;
- implementar plugins com `IPlugin`;
- obter serviços do Dataverse corretamente;
- validar `Target`, profundidade de execução e atributos antes do acesso;
- preferir tipos early-bound quando disponíveis;
- gerar checklist de registro do plugin;
- revisar riscos de segurança, performance, tracing e loops infinitos.

Arquivos de apoio:

- `.github/skills/d365-plugin-generator/assets/plugin-template.cs`
- `.github/skills/d365-plugin-generator/assets/registration-checklist.md`
- `.github/skills/d365-plugin-generator/references/best-practices.md`

## Boas práticas para criar Skills

### 1. Defina um objetivo estreito

Uma Skill deve resolver uma família clara de tarefas. Evite Skills genéricas como "ajude com C#". Prefira algo acionável, por exemplo:

- "Gerar plugin Dataverse com checklist de registro";
- "Revisar plugin contra riscos de recursão";
- "Criar testes unitários para regras de negócio Dynamics".

Quanto mais específico for o escopo, maior a chance de o Copilot escolher a Skill no momento certo e seguir um processo previsível.

### 2. Escreva uma descrição orientada a gatilhos

O campo `description` é usado para decidir quando a Skill é relevante. Inclua:

- o que a Skill faz;
- quando deve ser usada;
- palavras-chave do domínio;
- tipos de tarefa esperados, como `create`, `review`, `refactor`, `debug` ou `test`.

Boa descrição:

```yaml
description: Generate, review, and refactor Dynamics 365 / Dataverse plugins. Use when creating plugins, reviewing plugin code for security and performance, or refactoring existing IPlugin implementations.
```

Descrição fraca:

```yaml
description: Helps with code.
```

### 3. Faça o `SKILL.md` ser procedural

O Copilot trabalha melhor quando a Skill descreve um fluxo claro:

1. analisar contexto;
2. localizar arquivos relevantes;
3. aplicar regras;
4. gerar ou alterar código;
5. validar resultado;
6. entregar checklist ou resumo.

Evite apenas listar conceitos. Transforme conhecimento em passos executáveis.

### 4. Separe instruções, exemplos e referências

Use o `SKILL.md` para o caminho principal. Coloque materiais auxiliares em pastas:

- `assets/` para templates, checklists e scripts;
- `references/` para guias, padrões e documentação de apoio;
- `examples/` para entradas e saídas esperadas.

Isso mantém a Skill legível e permite que o Copilot carregue detalhes somente quando forem úteis.

### 5. Inclua critérios de qualidade

Toda Skill deve dizer o que significa "feito". Para Dynamics 365 / Dataverse, por exemplo:

- validar `context.Depth`;
- confirmar existência de `Target`;
- validar atributos antes de acessar;
- usar `ITracingService`;
- evitar consultas pesadas em execução síncrona;
- gerar checklist de registro;
- preservar padrões do projeto.

### 6. Seja explícito sobre validação

Sempre que possível, diga como validar a saída:

- comando de build;
- comando de teste;
- ferramenta de análise;
- revisão manual esperada;
- checklist de aceite.

Se a validação depender do projeto consumidor, oriente o Copilot a descobrir o framework e não assumir ferramentas.

### 7. Trate segurança como parte da Skill

Skills podem conter scripts e instruções operacionais. Só use `allowed-tools` para pré-aprovar execução de ferramentas quando a Skill e os scripts forem confiáveis e revisados. Para Skills compartilhadas, prefira exigir confirmação explícita antes de rodar comandos de terminal.

Também evite colocar segredos, URLs sensíveis, tokens, nomes de ambientes produtivos ou regras internas que não deveriam sair do contexto da organização.

### 8. Mantenha a Skill pequena e revisável

Uma boa Skill deve ser fácil de revisar por outra pessoa. Se o arquivo crescer demais, mova detalhes para `references/` ou divida o assunto em Skills menores.

Sinais de que uma Skill está grande demais:

- mistura geração, deploy, teste, suporte e arquitetura em um único fluxo;
- tem muitas exceções;
- depende de contexto que não está documentado;
- exige leitura longa antes de executar uma tarefa simples.

## Boas práticas para usar Skills

- Peça a tarefa com palavras do domínio da Skill, por exemplo: "gere um plugin Dataverse para validar Account no pre-operation".
- Informe o objetivo, entidade, mensagem, stage e comportamento esperado quando estiver criando plugins.
- Ao revisar código, aponte o arquivo ou classe e peça uma análise contra a Skill.
- Revise a saída do Copilot, especialmente em código que acessa Dataverse, executa queries ou altera transações.
- Use a checklist gerada pela Skill antes de registrar plugins em ambientes reais.
- Atualize a Skill quando um padrão da equipe mudar, em vez de repetir correções manualmente em prompts.

## Quando criar uma nova Skill

Crie uma nova Skill quando um padrão for repetido com frequência e exigir contexto especializado. Bons candidatos:

- criação de plugins Dataverse;
- revisão de performance de plugins síncronos;
- geração de testes para lógica de negócio;
- padronização de Web Resources;
- criação de Power Platform PCF controls;
- checklist de deploy e registro.

Não crie uma Skill para uma tarefa única, trivial ou muito dependente de um arquivo específico. Nesses casos, um prompt direto ou uma instrução de repositório pode ser suficiente.

## Referências

- [Adding agent skills for GitHub Copilot](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/add-skills)
- [Adding repository custom instructions for GitHub Copilot](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-repository-instructions)


## Pront Utilizado pra gerar a skill
```
/create-skill Crie uma skill chamada d365-plugin-generator para projetos C# Dynamics 365.

Ela deve gerar plugins Dataverse/Dynamics 365 seguindo as regras do projeto, respeitando o arquivo .github/copilot-instructions.md quando existir.

A skill deve ser usada quando eu pedir para criar, revisar ou refatorar plugins Dynamics 365.

Regras:

Usar IPlugin.
Obter IPluginExecutionContext, IOrganizationServiceFactory, IOrganizationService e ITracingService.
Validar Depth para evitar loop.
Validar Target antes de acessar atributos.
Usar early-bound quando existir no projeto.
Não definir framework de teste fixo; seguir o padrão do projeto.
Não sobrescrever regras do copilot-instructions.md.
Gerar também checklist de registro do plugin: Message, Stage, Mode, Primary Entity e Filtering Attributes.
```