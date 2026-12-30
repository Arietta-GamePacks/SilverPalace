using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry De = new(
        "de",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "Silver Palace",
            ["pack.intro"] = "Silver Palace ist ein urbanes Action-RPG im Detektiv-Genre. Untersuche die Wahrheit hinter diesem fatalen Schuss in Silvernia und wähle zwischen Diplomatie, Deduktion, Instinkt und Stahl — eine Entscheidung, die nicht nur dein Schicksal prägt, sondern das vieler anderer.",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "Global",
            ["pack.server.cn"] = "China",

            ["provider.error.noGameDir"] = "Kein Spielpfad festgelegt — lokalisiere das Spiel in den Einstellungen.",
            ["provider.error.exeMissing"] = "Spiel-Exe nicht gefunden — prüfe, ob das Spiel korrekt installiert ist.",
            ["provider.error.memName"] = "Start-Shared-Memory konnte nicht erstellt werden.",
            ["provider.error.payload"] = "Startdaten zu groß für den Shared Memory.",
            ["provider.error.launchFailed"] = "Spiel konnte nicht gestartet werden.",
            ["provider.error.accountNotFound"] = "Konto nicht gefunden. Es wurde möglicherweise entfernt.",
            ["provider.error.gameRunning"] = "Das Spiel läuft. Bitte zuerst beenden, bevor Konten gewechselt werden.",
            ["provider.error.noActiveAccount"] = "Keine aktive Spielanmeldung gefunden. Bitte zuerst im Spiel anmelden.",
            ["provider.error.badSnapshot"] = "Kontosicherung beschädigt oder unvollständig. Bitte aktuelles Konto erneut speichern.",
            ["provider.error.cacheChanging"] = "Die Spieldateien haben sich beim Speichern des Kontos geändert. Beende das Spiel und versuche es erneut.",
            ["gacha.pool.2001"] = "Limitiertes Repertoire",
            ["gacha.pool.1001"] = "Standard-Repertoire",
            ["gacha.pool.3001"] = "Limitierter Monolog",
            ["gacha.pool.1002"] = "Standard-Monolog",
            ["gacha.pool.4001"] = "Debüt-Repertoire",
            ["gacha.label.pity"] = "Aktueller Pity",
            ["gacha.label.avgFive"] = "Ø 5★",
            ["gacha.label.five"] = "5★",
            ["gacha.label.four"] = "4★",
            ["gacha.label.upFive"] = "Limitiert UP",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "Standard",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "Ungültige Daten",
            ["gacha.pity.lowerBound"] = "≥{0} (frühere Einträge fehlen)",
            ["gacha.pity.debutLimit"] = "{0} (Limit erreicht)",
            ["gacha.sync.hint"] = "「Aktualisieren」 synchronisiert die lokale Sitzung automatisch, oder Link einfügen / JSON importieren.",
            ["gacha.sync.hint.gl"] = "Global kann die lokale Sitzung nicht automatisch lesen: Ziehungsaufzeichnung im Spiel öffnen, Link kopieren und「Ziehungs-Link einfügen」nutzen. Ein Link = ein Banner; UGF-JSON-Import funktioniert ebenfalls.",
            ["gacha.sync.paste.help.gl"] = "Global-Tickets sind einmalig und verfallen nach ~90 s. Domain per Proxy unerreichbar machen, Aufzeichnung im Spiel öffnen, vollständigen https-Link aus der Browser-Fehlermeldung kopieren und hier einfügen. Ein Link = ein Banner.",
            ["gacha.sync.glGuide"] = "Kein Link gefunden. Bitte [Aufzeichnung] im Spiel erneut öffnen.",
            ["gacha.sync.paste.label"] = "Ziehungs-Link einfügen",
            ["gacha.sync.paste.help"] = "Auf dem CN-Server genügt「Aktualisieren」. Für den manuellen Import den Redirect-Link beim Öffnen der Ziehungsaufzeichnung kopieren und hier einfügen.",
            ["provider.error.gachaExportEmpty"] = "Keine Einträge zum Exportieren.",
            ["provider.error.gachaUidMismatch"] = "Importierte UID ({0}) passt nicht zum Konto ({1}).",
            ["provider.ok.gachaImport"] = "{0} neue Einträge importiert ({1} gesamt).",
            ["provider.ok.gachaCacheCleared"] = "Ziehungsverlauf-Cache für dieses Konto gelöscht.",
            ["gacha.sync.partialError"] = "Sync abgeschlossen, {0} Banner fehlgeschlagen.",
            ["notice.group.announcements"] = "Ankündigungen",
            ["notice.group.news"] = "Neuigkeiten",
            ["notice.group.events"] = "Events",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.de"] = "Wähle unten einen Server, um ins Spiel zu gelangen.",
        });
}
