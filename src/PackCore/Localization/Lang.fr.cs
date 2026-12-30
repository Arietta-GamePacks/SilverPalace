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

            ["provider.error.noGameDir"] = "Aucun chemin de jeu défini — localisez le jeu dans les paramètres.",
            ["provider.error.exeMissing"] = "Exécutable du jeu introuvable — vérifiez que le jeu est bien installé.",
            ["provider.error.memName"] = "Échec de création de la mémoire partagée de lancement.",
            ["provider.error.payload"] = "Données de lancement trop volumineuses pour la mémoire partagée.",
            ["provider.error.launchFailed"] = "Échec du lancement du jeu.",
            ["provider.error.accountNotFound"] = "Compte introuvable. Il a peut-être été supprimé.",
            ["provider.error.gameRunning"] = "Le jeu est en cours. Fermez-le avant de changer de compte.",
            ["provider.error.noActiveAccount"] = "Aucune connexion au jeu détectée. Connectez-vous d'abord au jeu.",
            ["provider.error.badSnapshot"] = "Sauvegarde de compte endommagée ou incomplète. Réenregistrez le compte actuel.",
            ["provider.error.cacheChanging"] = "Les fichiers du jeu ont changé pendant l'enregistrement du compte. Quittez le jeu puis réessayez.",
            ["gacha.pool.2001"] = "Répertoire limité",
            ["gacha.pool.1001"] = "Répertoire standard",
            ["gacha.pool.3001"] = "Monologue limité",
            ["gacha.pool.1002"] = "Monologue standard",
            ["gacha.pool.4001"] = "Répertoire d début",
            ["gacha.label.pity"] = "Pity actuelle",
            ["gacha.label.avgFive"] = "Moy. 5★",
            ["gacha.label.five"] = "5★",
            ["gacha.label.four"] = "4★",
            ["gacha.label.upFive"] = "UP limité",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "Standard",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "Historique invalide",
            ["gacha.pity.lowerBound"] = "≥{0} (historique antérieur manquant)",
            ["gacha.pity.debutLimit"] = "{0} (plafond atteint)",
            ["gacha.sync.hint"] = "Cliquez sur « Mettre à jour » pour synchroniser la session locale, ou collez un lien / importez un JSON.",
            ["gacha.sync.hint.gl"] = "Le serveur Global ne peut pas lire la session locale automatiquement : ouvrez l’historique en jeu, copiez le lien et utilisez « Coller le lien des tirages ». Un lien = une bannière ; l’import UGF JSON reste possible.",
            ["gacha.sync.paste.help.gl"] = "Les tickets Global sont à usage unique et expirent en ~90 s. Rendez le domaine inaccessible via un proxy, ouvrez l’historique en jeu, copiez le lien https complet depuis la page d’erreur du navigateur, puis collez-le ici. Un lien = une bannière.",
            ["gacha.sync.glGuide"] = "Lien introuvable. Veuillez rouvrir [Revelation Records] dans le jeu.",
            ["gacha.sync.paste.label"] = "Coller le lien des tirages",
            ["gacha.sync.paste.help"] = "Sur le serveur CN, « Mettre à jour » suffit. Pour un import manuel, copiez le lien de redirection en ouvrant l’historique en jeu et collez-le ici.",
            ["provider.error.gachaExportEmpty"] = "Aucun historique à exporter.",
            ["provider.error.gachaUidMismatch"] = "UID importé ({0}) différent du compte actuel ({1}).",
            ["provider.ok.gachaImport"] = "{0} nouveaux tirages importés ({1} au total).",
            ["provider.ok.gachaCacheCleared"] = "Cache des tirages effacé pour ce compte.",
            ["gacha.sync.partialError"] = "Synchro terminée, {0} bannière(s) en échec.",
            ["notice.group.announcements"] = "Annonces",
            ["notice.group.news"] = "Actualités",
            ["notice.group.events"] = "Événements",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.fr"] = "Choisissez un serveur ci-dessous pour entrer dans le jeu.",
        });
}
