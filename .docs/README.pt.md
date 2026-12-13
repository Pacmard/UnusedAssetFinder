# Unused Asset Finder

[English](../README.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · [简体中文](README.zh-Hans.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Português**

*Esta é uma tradução automática. Se ela divergir da [versão em inglês](../README.md), vale a versão em inglês.*

> [!CAUTION]
> # ⚠️ FAÇA BACKUP DO SEU PROJETO ANTES DE USAR ⚠️
>
> Esta ferramenta move arquivos para fora do seu projeto. Copie a pasta inteira do projeto para um lugar seguro (ou faça commit dela no controle de versão) **antes** de remover qualquer coisa com ela.

> [!WARNING]
> **Este projeto foi escrito com ajuda muito intensa de IA** (Claude). O autor não garante a qualidade do código e fez a ferramenta apenas para as próprias necessidades, portanto o suporte não é garantido.
>
> - **A IA escreveu código e texto, nada mais.** Não há modelos, texturas, imagens nem qualquer outro asset gerado neste projeto.
> - **A ferramenta em si não usa IA e não envia nada para lugar nenhum.** Ela roda inteiramente no seu computador e não faz requisições de rede; seus assets nunca saem dele.
> - **As traduções da interface são automáticas** e não foram revisadas por falantes nativos. Correções são bem-vindas.
> - **Seus arquivos não são apagados de imediato.** Por padrão, o que você remove é movido para uma pasta de backup ao lado de `Assets` e pode ser devolvido pelo menu *Backups…*; os dois relatórios não alteram nada. Ainda assim, use por sua conta e risco e mantenha um backup do projeto.
> - **É gratuita e continuará gratuita.** O autor nunca cobrará por esta ferramenta, e a licença impede que outra pessoa a feche e a venda: veja [Licença](#licença).
> - Este aviso está no topo de propósito: se você evita projetos feitos com IA, este é o lugar para decidir que este não é para você.

Ferramentas de editor para limpar projetos Unity que acumularam assets importados (pacotes do Booth, bibliotecas de shaders, versões antigas de avatares):

- **Unused Assets** — encontra arquivos de assets que nada usa e os move para fora do projeto, para uma pasta de backup de onde podem ser restaurados;
- **Duplicate Files** — lista arquivos com conteúdo idêntico;
- **Texture Report** — mostra quais texturas ocupam mais memória de vídeo e mais espaço em disco.

Funciona no Unity **2022.3** (VRChat) e no **Unity 6**. Não depende de VRChat SDK, VRCFury nem Modular Avatar: os componentes deles são lidos como quaisquer outros.

Idiomas da interface: English, Русский, 日本語, 简体中文, 한국어, Deutsch, Español, Português. O idioma segue o do sistema; a lista no topo de cada janela permite trocá-lo.

## Instalação

**VRChat Creator Companion.** Abra <https://pacmard.github.io/UnusedAssetFinder/> e clique em *Add to VRChat Creator Companion*, ou adicione o repositório manualmente no VCC (Settings → Packages → Add Repository):

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

Depois adicione **Unused Asset Finder** ao projeto em *Manage Project*.

**Package Manager, URL do git.** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage.** Baixe `com.pacmard.unused-asset-finder-<versão>.unitypackage` da [versão mais recente](https://github.com/Pacmard/UnusedAssetFinder/releases/latest) e abra-o (ou Assets → Import Package → Custom Package…). Ele é instalado em `Assets/UnusedAssetFinder`; importar uma versão mais nova substitui a anterior.

**Manual.** Copie a pasta `Editor` para qualquer lugar dentro de `Assets`.

Use uma forma de instalação, não duas ao mesmo tempo: duas cópias da ferramenta em um projeto entram em conflito.

As três ferramentas ficam em `Tools → Unused Asset Finder`.

## Unused Assets — assets não usados

`Tools → Unused Asset Finder → Unused Assets`

Lista os arquivos de assets que nada no projeto usa e move para fora do projeto os que você selecionar.

Um asset conta como **usado** quando é alcançável a partir de:

- qualquer cena dentro de `Assets` — objetos, componentes (incluindo campos ocultos e componentes de terceiros), materiais e as texturas que eles guardam de shaders usados anteriormente, texturas padrão dos shaders, animator controllers, camadas sincronizadas, override controllers, clipes que trocam materiais, ScriptableObjects, instâncias de prefabs e os prefabs de onde vêm, iluminação pré-calculada;
- configurações do projeto — ícones, logotipos da tela de abertura, cursor, assets do render pipeline, assets pré-carregados;
- um asset em uma pasta `Resources` ou atribuído a um AssetBundle;
- qualquer prefab, colocado em uma cena ou não (opção, ligada por padrão);
- texto: um campo que contém o GUID de um asset ou o caminho dele (`Assets/…`), inclusive dentro de um texto mais longo, como JSON. É assim que o Addressables e muitas ferramentas fazem referência a assets;
- as configurações do Addressables (`Assets/AddressableAssetsData`): cada entrada de cada grupo, incluindo pastas inteiras.

Por padrão ela verifica materiais e texturas; modelos, malhas, animações (clipes, controllers, máscaras de avatar), áudio e prefabs podem ser ativados nas configurações.

**Não rastreado:** referências feitas a partir de código (`Resources.Load("name")`, caminhos montados em tempo de execução). Coloque essas pastas na lista de exclusão.

### Como usar

1. Adicione a *Pastas excluídas* as pastas que nunca devem ser tocadas (bibliotecas de shaders, por exemplo).
2. **Analisar projeto**. Antes, a ferramenta oferece salvar as cenas não salvas; a análise abre cada cena e depois reabre as que estavam abertas.
3. Revise a lista — por tipo ou **Por pasta**, que mostra quanto de cada pasta não é usado (“nenhum arquivo verificado está em uso (214)” é típico de um pacote do Booth abandonado). **Maiores primeiro** ordena por tamanho de arquivo.

   Roupas importadas vêm com prefabs, e esses prefabs mantêm os materiais e as texturas da roupa como “usados” mesmo quando ela não está em nenhum avatar. Depois de uma análise, a janela informa quantos arquivos, e quanto espaço em disco, **são necessários apenas para prefabs que não estão em nenhuma cena**. **Listar também** os adiciona à lista sem analisar de novo (isso desliga a opção dos prefabs). Os prefabs em si permanecem; excluir o que eles usam os deixa sem materiais, então faça isso com roupas que você não quer mais.
4. Marque o que deve sair. *Selecionar tudo* pula o grupo **Podem ser usados por scripts** (assets em `Resources`, `Editor`, `Gizmos`, `Editor Default Resources`); marque-os manualmente se tiver certeza.
5. **Mover os selecionados para a pasta de backup**.

Quer saber por que algo *não* está na lista? Arraste-o para **Por que é usado?** para ver a cadeia de referências que o mantém.

**Exportar** copia a lista para a área de transferência ou a salva como CSV.

### Segurança

- Os arquivos excluídos são movidos para `UnusedAssets_Backup/<data>/`, ao lado de `Assets`, com a estrutura de pastas e os arquivos `.meta`. **Backups…** lista os backups com seus tamanhos; *Restaurar* devolve um deles — os GUIDs são preservados, então todas as referências voltam a funcionar. Adicione a pasta ao `.gitignore` se o projeto estiver sob controle de versão. (A Lixeira pode ser usada no lugar.)
- Os backups ocupam espaço em disco até você excluí-los: **Backups… → Excluir permanentemente…**, ou *Excluir todos os backups*. A janela avisa quando eles chegam a 1 GB.
- A exclusão fica desativada quando uma cena não pôde ser analisada (arquivo danificado, conflito de merge não resolvido), quando a análise foi cancelada e depois que o projeto mudou desde a análise.
- Componentes com **script ausente** não podem ser lidos, então o que só eles referenciam parece não usado. Em geral isso significa que VRChat SDK / VRCFury / Modular Avatar não está instalado no projeto. A ferramenta avisa e pede uma confirmação explícita antes de excluir.

### Recuperar o espaço em disco

O Unity mantém os caches de importação dos assets excluídos em `Library/Artifacts` até o editor reiniciar. **Limpar cache de importação…** reinicia o editor para que ele os descarte ou (Windows) exclui o cache inteiro e deixa o Unity reimportar o projeto.

## Duplicate Files — arquivos duplicados

`Tools → Unused Asset Finder → Duplicate Files`

Lista os arquivos dentro de `Assets` cujo conteúdo é idêntico byte a byte — a mesma textura distribuída com vários pacotes, por exemplo — com o espaço que as cópias extras ocupam. Os conjuntos cujas cópias são importadas com configurações diferentes ficam marcados.

É um relatório e não altera nada. As cópias que nada usa aparecem em *Unused Assets* e podem ser removidas lá. Para se livrar de uma cópia em uso, primeiro aponte o que a usa para outra cópia.

## Texture Report — relatório de texturas

`Tools → Unused Asset Finder → Texture Report`

Lista as texturas pela memória de vídeo que ocupam do jeito que estão importadas para a plataforma de build atual, com tamanho, formato, mipmaps e o tamanho da imagem de origem; texturas sem compressão ficam marcadas. *Só usadas* oculta as texturas que nada usa (essas são removidas pelo *Unused Assets*).

É um relatório e não altera nada. A memória de vídeo é uma estimativa a partir do tamanho e do formato importados.

## Problemas conhecidos

- O Unity 6 pode registrar de vez em quando `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'` enquanto uma janela desenha texto em um idioma não latino. Isso vem do cache de fontes do próprio editor e é inofensivo.

## Desenvolvimento

Os testes EditMode ficam em `Tests/Editor`. Para executá-los, adicione o pacote a um projeto e liste-o em `testables` no `Packages/manifest.json`:

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

Eles criam dados temporários em `Assets/__UnusedAssetFinderTests*` e os removem depois.

O texto da interface é escrito em inglês no código (`L.T("…")`); os outros idiomas ficam em `Editor/Localization/Translations*.cs`. Um teste falha quando um texto não tem tradução.

As traduções deste README ficam em `.docs` (uma pasta que o Unity não importa). Elas são automáticas; quando o README em inglês muda, precisam ser atualizadas manualmente.

**Publicar uma versão.** Aumente `version` em `package.json`, faça push e então execute o workflow *Release* (Actions → Release → Run workflow) ou publique uma release na página Releases com a versão como tag (`0.3.1` ou `v0.3.1`). Nos dois casos o workflow gera o zip do pacote e o `.unitypackage`, anexa-os à release e republica a listagem do VCC no GitHub Pages. O Pages precisa ser configurado uma vez: Settings → Pages → Source: *GitHub Actions* (não *Deploy from a branch*).

## Licença

Copyright (C) 2026 Pacmard

Este programa é software livre: você pode redistribuí-lo e/ou modificá-lo sob os termos da [GNU General Public License](../LICENSE.txt), conforme publicada pela Free Software Foundation, seja a versão 3 da licença ou (a seu critério) qualquer versão posterior.

**Permissão adicional conforme a seção 7 da GNU GPL versão 3.** Somente o texto em inglês desta permissão tem validade:

> **Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with the libraries and packages that Unity Technologies distributes with them (or modified versions of those), containing parts covered by the terms of their own licenses, the licensors of this Program grant you additional permission to convey the resulting work. This permission covers only those parts: the Program itself and every work based on it stay under the GNU General Public License.

Em resumo: o programa pode ser combinado com o Unity Editor, o Unity Engine e as bibliotecas e pacotes que a Unity Technologies distribui com eles, e o resultado pode ser distribuído. A permissão cobre apenas essas partes: o programa em si e toda obra baseada nele continuam sob a GNU General Public License.

Outro software no mesmo projeto Unity que não contém código deste programa nem é usado por ele — o VRChat SDK, outras ferramentas, seus assets — é uma obra separada, e esta licença não se aplica a ele.

Em poucas palavras: você pode usar, alterar e compartilhar, mas quem distribui o programa ou uma versão baseada nele — de graça ou por dinheiro — precisa repassar o código-fonte completo sob esta mesma licença.

**Por que a GPL e não uma licença de domínio público como a Unlicense.** Uma licença de domínio público deixaria qualquer pessoa pegar este código, fechar o código-fonte e vender o resultado como produto próprio. A GPL impede isso: todo fork publicado precisa continuar open source nos mesmos termos, de modo que o que for construído sobre esta ferramenta continue disponível para todos.

**O autor nunca cobrará por esta ferramenta.** Ela é gratuita aqui e continuará gratuita. Se você a vir sendo vendida em algum lugar, não é o autor — e o vendedor ainda lhe deve o código-fonte completo conforme a GPL.

Este programa é distribuído na esperança de que seja útil, mas SEM NENHUMA GARANTIA; sem sequer a garantia implícita de COMERCIALIZAÇÃO ou de ADEQUAÇÃO A UM PROPÓSITO ESPECÍFICO. Consulte a GNU General Public License para mais detalhes.
