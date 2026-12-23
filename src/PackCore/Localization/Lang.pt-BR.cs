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

            ["home.title"] = "Silver Palace",
            ["home.subtitle"] = "Dossiê do detetive · Launcher",
            ["home.launch"] = "Iniciar jogo",
            ["home.launching"] = "Iniciando…",
            ["home.running"] = "Jogo em execução",
            ["home.playtime"] = "Tempo de jogo",
            ["home.playtime.session"] = "Esta sessão",
            ["home.playtime.total"] = "Total",
            ["home.playtime.footer"] = "O tempo de jogo conta apenas sessões iniciadas por este launcher.",
            ["home.launch.failed"] = "Falha ao iniciar",
            ["home.launch.failedFallback"] = "Início direto falhou, alternando para o launcher oficial…",
            ["home.launch.noPath"] = "Nenhum caminho do jogo definido — localize o jogo nas configurações primeiro.",
            ["home.gacha.title"] = "Histórico de sorteios",
            ["home.gacha.hint"] = "Sincronize seu histórico e veja os 5★ e o progresso do pity.",
            ["home.gacha.empty"] = "Nenhum histórico sincronizado ainda",
            ["home.gacha.open"] = "Ver histórico",
            ["home.status.ready"] = "Pronto",
            ["home.status.notInstalled"] = "Não instalado",

            ["provider.error.noGameDir"] = "Nenhum caminho do jogo definido — localize o jogo nas configurações.",
            ["provider.error.exeMissing"] = "Executável do jogo não encontrado — verifique se está instalado corretamente.",
            ["provider.error.memName"] = "Falha ao criar a memória compartilhada de inicialização.",
            ["provider.error.payload"] = "Dados de inicialização grandes demais para a memória compartilhada.",
            ["provider.error.launchFailed"] = "Falha ao iniciar o jogo.",
            ["menu.home"] = "Início",
            ["menu.gacha"] = "Histórico de sorteios",
            ["notice.group.announcements"] = "Anúncios",
            ["notice.group.news"] = "Notícias",
            ["notice.group.events"] = "Eventos",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.pt-BR"] = "Escolha um servidor abaixo para entrar no jogo.",
        });
}
