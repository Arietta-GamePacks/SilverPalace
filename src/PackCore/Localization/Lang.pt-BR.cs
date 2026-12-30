using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry PtBR = new(
        "pt-BR",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "Silver Palace",
            ["pack.intro"] = "Silver Palace é um RPG de ação urbano com temática detetivesca. Investigue a verdade por trás daquele tiro fatal em Silvernia, escolhendo entre diplomacia, dedução, instinto e aço — uma decisão que molda não apenas o seu destino, mas o de muitos outros.",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "Global",
            ["pack.server.cn"] = "China",

            ["provider.error.noGameDir"] = "Nenhum caminho do jogo definido — localize o jogo nas configurações.",
            ["provider.error.exeMissing"] = "Executável do jogo não encontrado — verifique se está instalado corretamente.",
            ["provider.error.memName"] = "Falha ao criar a memória compartilhada de inicialização.",
            ["provider.error.payload"] = "Dados de inicialização grandes demais para a memória compartilhada.",
            ["provider.error.launchFailed"] = "Falha ao iniciar o jogo.",
            ["provider.error.accountNotFound"] = "Conta não encontrada. Ela pode ter sido removida.",
            ["provider.error.gameRunning"] = "O jogo está em execução. Feche-o antes de trocar de conta.",
            ["provider.error.noActiveAccount"] = "Nenhum login ativo encontrado. Entre no jogo primeiro.",
            ["provider.error.badSnapshot"] = "Snapshot da conta danificado ou incompleto. Salve a conta atual novamente.",
            ["provider.error.cacheChanging"] = "Os arquivos do jogo mudaram ao salvar a conta. Saia do jogo e tente novamente.",
            ["gacha.pool.2001"] = "Repertório limitado",
            ["gacha.pool.1001"] = "Repertório padrão",
            ["gacha.pool.3001"] = "Monólogo limitado",
            ["gacha.pool.1002"] = "Monólogo padrão",
            ["gacha.pool.4001"] = "Repertório de estreia",
            ["gacha.label.pity"] = "Pity atual",
            ["gacha.label.avgFive"] = "Méd. 5★",
            ["gacha.label.five"] = "5★",
            ["gacha.label.four"] = "4★",
            ["gacha.label.upFive"] = "UP limitado",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "Padrão",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "Registros inválidos",
            ["gacha.pity.lowerBound"] = "≥{0} (registros anteriores ausentes)",
            ["gacha.pity.debutLimit"] = "{0} (limite atingido)",
            ["gacha.sync.hint"] = "Clique em \"Atualizar\" para sincronizar a sessão local, ou cole um link / importe JSON.",
            ["gacha.sync.hint.gl"] = "O servidor Global não lê a sessão local automaticamente: abra os registros no jogo, copie o link e use \"Colar link dos registros\". Cada link cobre apenas um banner; importar UGF JSON também funciona.",
            ["gacha.sync.paste.help.gl"] = "Tickets Globais são de uso único e expiram em ~90 s. Bloqueie o domínio via proxy, abra os registros no jogo, copie o link https completo da página de erro do navegador e cole aqui. Um link = um banner.",
            ["gacha.sync.glGuide"] = "Link não encontrado. Reabra [Registros] no jogo.",
            ["gacha.sync.paste.label"] = "Colar link dos registros",
            ["gacha.sync.paste.help"] = "No servidor CN, \"Atualizar\" já sincroniza. Para importar manualmente, copie o link ao abrir os registros no jogo e cole aqui.",
            ["provider.error.gachaExportEmpty"] = "Nenhum registro para exportar.",
            ["provider.error.gachaUidMismatch"] = "UID importado ({0}) não corresponde à conta atual ({1}).",
            ["provider.ok.gachaImport"] = "{0} novos registros importados ({1} no total).",
            ["provider.ok.gachaCacheCleared"] = "Cache de registros limpo para esta conta.",
            ["gacha.sync.partialError"] = "Sincronização concluída, {0} banner(s) falharam.",
            ["notice.group.announcements"] = "Anúncios",
            ["notice.group.news"] = "Notícias",
            ["notice.group.events"] = "Eventos",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.pt-BR"] = "Escolha um servidor abaixo para entrar no jogo.",
        });
}
