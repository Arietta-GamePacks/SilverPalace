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

            ["home.title"] = "Silver Palace",
            ["home.subtitle"] = "Detektiv-Dossier · Launcher",
            ["home.launch"] = "Spiel starten",
            ["home.launching"] = "Wird gestartet…",
            ["home.running"] = "Spiel läuft",
            ["home.playtime"] = "Spielzeit",
            ["home.playtime.session"] = "Diese Sitzung",
            ["home.playtime.total"] = "Gesamt",
            ["home.playtime.footer"] = "Die Spielzeit zählt nur über diesen Launcher gestartete Sitzungen.",
            ["home.launch.failed"] = "Start fehlgeschlagen",
            ["home.launch.failedFallback"] = "Direkter Start fehlgeschlagen, wechsle zum offiziellen Launcher…",
            ["home.launch.noPath"] = "Kein Spielpfad festgelegt — lokalisiere das Spiel zuerst in den Einstellungen.",
            ["home.gacha.title"] = "Ziehungshistorie",
            ["home.gacha.hint"] = "Synchronisiere deine Historie und prüfe 5★ sowie den Pity-Fortschritt.",
            ["home.gacha.empty"] = "Noch keine Historie synchronisiert",
            ["home.gacha.open"] = "Historie ansehen",
            ["home.status.ready"] = "Bereit",
            ["home.status.notInstalled"] = "Nicht installiert",

            ["provider.error.noGameDir"] = "Kein Spielpfad festgelegt — lokalisiere das Spiel in den Einstellungen.",
            ["provider.error.exeMissing"] = "Spiel-Exe nicht gefunden — prüfe, ob das Spiel korrekt installiert ist.",
            ["provider.error.memName"] = "Start-Shared-Memory konnte nicht erstellt werden.",
            ["provider.error.payload"] = "Startdaten zu groß für den Shared Memory.",
            ["provider.error.launchFailed"] = "Spiel konnte nicht gestartet werden.",
            ["menu.home"] = "Start",
            ["menu.gacha"] = "Ziehungshistorie",
            ["notice.group.announcements"] = "Ankündigungen",
            ["notice.group.news"] = "Neuigkeiten",
            ["notice.group.events"] = "Events",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.de"] = "Wähle unten einen Server, um ins Spiel zu gelangen.",
        });
}
