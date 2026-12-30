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

            ["provider.error.noGameDir"] = "No hay ruta del juego — localiza el juego en los ajustes.",
            ["provider.error.exeMissing"] = "No se encontró el ejecutable del juego — verifica que esté bien instalado.",
            ["provider.error.memName"] = "No se pudo crear la memoria compartida de inicio.",
            ["provider.error.payload"] = "Datos de inicio demasiado grandes para la memoria compartida.",
            ["provider.error.launchFailed"] = "No se pudo iniciar el juego.",
            ["provider.error.accountNotFound"] = "No se encontró la cuenta. Puede que se haya eliminado.",
            ["provider.error.gameRunning"] = "El juego está en ejecución. Ciérralo antes de cambiar de cuenta.",
            ["provider.error.noActiveAccount"] = "No se encontró una sesión activa. Inicia sesión en el juego primero.",
            ["provider.error.badSnapshot"] = "La copia de la cuenta está dañada o incompleta. Guarda la cuenta actual de nuevo.",
            ["provider.error.cacheChanging"] = "Los archivos del juego cambiaron al guardar la cuenta. Cierra el juego e inténtalo de nuevo.",
            ["gacha.pool.2001"] = "Repertorio limitado",
            ["gacha.pool.1001"] = "Repertorio estándar",
            ["gacha.pool.3001"] = "Monólogo limitado",
            ["gacha.pool.1002"] = "Monólogo estándar",
            ["gacha.pool.4001"] = "Repertorio de estreno",
            ["gacha.label.pity"] = "Pity actual",
            ["gacha.label.avgFive"] = "Media 5★",
            ["gacha.label.five"] = "5★",
            ["gacha.label.four"] = "4★",
            ["gacha.label.upFive"] = "UP limitado",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "Estándar",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "Registros inválidos",
            ["gacha.pity.lowerBound"] = "≥{0} (faltan registros anteriores)",
            ["gacha.pity.debutLimit"] = "{0} (límite alcanzado)",
            ["gacha.sync.hint"] = "Pulsa «Actualizar» para sincronizar la sesión local, o pega un enlace / importa JSON.",
            ["gacha.sync.hint.gl"] = "Global no puede leer la sesión local automáticamente: abre los registros en el juego, copia el enlace y usa «Pegar enlace de registros». Un enlace = un banner; también sirve importar UGF JSON.",
            ["gacha.sync.paste.help.gl"] = "Los tickets de Global son de un solo uso y caducan en ~90 s. Bloquea el dominio mediante proxy, abre los registros en el juego, copia el enlace https completo de la página de error del navegador y pégalo aquí. Un enlace = un banner.",
            ["gacha.sync.glGuide"] = "No se encontró el enlace. Vuelve a abrir [Registros] en el juego.",
            ["gacha.sync.paste.label"] = "Pegar enlace de registros",
            ["gacha.sync.paste.help"] = "En el servidor CN basta «Actualizar». Para importar a mano, copia el enlace al abrir los registros en el juego y pégalo aquí.",
            ["provider.error.gachaExportEmpty"] = "No hay registros para exportar.",
            ["provider.error.gachaUidMismatch"] = "La UID importada ({0}) no coincide con la cuenta ({1}).",
            ["provider.ok.gachaImport"] = "{0} registros nuevos importados ({1} en total).",
            ["provider.ok.gachaCacheCleared"] = "Caché de registros borrado para esta cuenta.",
            ["gacha.sync.partialError"] = "Sincronización completada, {0} banner(s) fallidos.",
            ["notice.group.announcements"] = "Anuncios",
            ["notice.group.news"] = "Noticias",
            ["notice.group.events"] = "Eventos",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.es"] = "Elige un servidor abajo para entrar al juego.",
        });
}
