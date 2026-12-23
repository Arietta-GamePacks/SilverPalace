using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry Fr = new(
        "fr",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "Silver Palace",
            ["pack.intro"] = "Silver Palace est un RPG d'action urbain sur le thème du détective. Enquêtez sur la vérité derrière ce coup fatal à Silvernia, en arbitrant entre diplomatie, déduction, instinct et acier — un choix qui façonne non seulement votre destin, mais celui de bien des gens.",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "Global",
            ["pack.server.cn"] = "Chine",

            ["home.title"] = "Silver Palace",
            ["home.subtitle"] = "Carnet du détective · Lanceur",
            ["home.launch"] = "Lancer le jeu",
            ["home.launching"] = "Lancement…",
            ["home.running"] = "Jeu en cours",
            ["home.playtime"] = "Temps de jeu",
            ["home.playtime.session"] = "Cette session",
            ["home.playtime.total"] = "Total",
            ["home.playtime.footer"] = "Le temps de jeu ne compte que les sessions lancées via ce lanceur.",
            ["home.launch.failed"] = "Échec du lancement",
            ["home.launch.failedFallback"] = "Lancement direct échoué, bascule vers le lanceur officiel…",
            ["home.launch.noPath"] = "Aucun chemin de jeu défini — localisez le jeu dans les paramètres.",
            ["home.gacha.title"] = "Historique de tirages",
            ["home.gacha.hint"] = "Synchronisez votre historique et consultez les 5★ et la progression de la garantie.",
            ["home.gacha.empty"] = "Aucun historique synchronisé",
            ["home.gacha.open"] = "Voir l'historique",
            ["home.status.ready"] = "Prêt",
            ["home.status.notInstalled"] = "Non installé",

            ["provider.error.noGameDir"] = "Aucun chemin de jeu défini — localisez le jeu dans les paramètres.",
            ["provider.error.exeMissing"] = "Exécutable du jeu introuvable — vérifiez que le jeu est bien installé.",
            ["provider.error.memName"] = "Échec de création de la mémoire partagée de lancement.",
            ["provider.error.payload"] = "Données de lancement trop volumineuses pour la mémoire partagée.",
            ["provider.error.launchFailed"] = "Échec du lancement du jeu.",
            ["menu.home"] = "Accueil",
            ["menu.gacha"] = "Historique de tirages",
            ["notice.group.announcements"] = "Annonces",
            ["notice.group.news"] = "Actualités",
            ["notice.group.events"] = "Événements",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.fr"] = "Choisissez un serveur ci-dessous pour entrer dans le jeu.",
        });
}
