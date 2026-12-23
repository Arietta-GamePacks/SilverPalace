using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry Es = new(
        "es",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "Silver Palace",
            ["pack.intro"] = "Silver Palace es un RPG de acción urbano con temática detectivesca. Investiga la verdad tras ese disparo fatal en Silvernia, eligiendo entre diplomacia, deducción, instinto y acero — una decisión que marca no solo tu destino, sino el de muchos otros.",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "Global",
            ["pack.server.cn"] = "China",

            ["home.title"] = "Silver Palace",
            ["home.subtitle"] = "Expediente del detective · Lanzador",
            ["home.launch"] = "Iniciar juego",
            ["home.launching"] = "Iniciando…",
            ["home.running"] = "Juego en ejecución",
            ["home.playtime"] = "Tiempo de juego",
            ["home.playtime.session"] = "Esta sesión",
            ["home.playtime.total"] = "Total",
            ["home.playtime.footer"] = "El tiempo de juego solo cuenta las sesiones iniciadas desde este lanzador.",
            ["home.launch.failed"] = "Error al iniciar",
            ["home.launch.failedFallback"] = "Inicio directo fallido, cambiando al lanzador oficial…",
            ["home.launch.noPath"] = "Aún no hay ruta del juego — localiza el juego en los ajustes.",
            ["home.gacha.title"] = "Historial de tiradas",
            ["home.gacha.hint"] = "Sincroniza tu historial y revisa los 5★ y el progreso del pity.",
            ["home.gacha.empty"] = "Aún no hay historial sincronizado",
            ["home.gacha.open"] = "Ver historial",
            ["home.status.ready"] = "Listo",
            ["home.status.notInstalled"] = "No instalado",

            ["provider.error.noGameDir"] = "No hay ruta del juego — localiza el juego en los ajustes.",
            ["provider.error.exeMissing"] = "No se encontró el ejecutable del juego — verifica que esté bien instalado.",
            ["provider.error.memName"] = "No se pudo crear la memoria compartida de inicio.",
            ["provider.error.payload"] = "Datos de inicio demasiado grandes para la memoria compartida.",
            ["provider.error.launchFailed"] = "No se pudo iniciar el juego.",
            ["menu.home"] = "Inicio",
            ["menu.gacha"] = "Historial de tiradas",
            ["notice.group.announcements"] = "Anuncios",
            ["notice.group.news"] = "Noticias",
            ["notice.group.events"] = "Eventos",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.es"] = "Elige un servidor abajo para entrar al juego.",
        });
}
