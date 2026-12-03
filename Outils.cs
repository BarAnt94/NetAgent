using System.Net;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;
namespace NetAgent;
/// <summary>Outils de l'agent (simulation). Complétez les TODO dans l'ordre.</summary>
public static class Outils
{
    // État de la session : réseau connecté et scénario ("initial" ou "apres")
    public static string? Ssid;
    public static string Scenario = "initial";
    public static JsonObject Erreur(string message) => new() { ["erreur"] = message };
    public static JsonNode ChargerSimulation() =>
    JsonNode.Parse(File.ReadAllText(Config.FichierSimulation))!;
    /// <summary>Retourne le réseau fictif portant ce SSID, ou null.</summary>
    public static JsonNode? TrouverReseau(string ssid) =>
    ChargerSimulation()["reseaux"]!.AsArray()
    .FirstOrDefault(r => (string?)r!["ssid"] == ssid);
    /// <summary>Fourni en exemple : liste les réseaux Wi-Fi visibles.</summary>
    public static JsonNode ListerReseaux() =>
    new JsonArray(ChargerSimulation()["reseaux"]!.AsArray()
    .Select(r => (JsonNode)new JsonObject
    {
        ["ssid"] = (string?)r!["ssid"],
        ["securite"] = (string?)r["securite"]
    }).ToArray());
    // TODO 1 : refuser un SSID hors Config.SsidAutorises, vérifier que le réseau
    // existe et que le mot de passe est correct, puis renseigner Ssid
    // Retour : { "ok": true, "ssid": ... } ou Erreur("...")
    public static JsonNode ConnecterWifi(string ssid, string motDePasse) =>
    throw new NotImplementedException("TODO 1 : ConnecterWifi");
    // TODO 2 : si aucun réseau n'est connecté, retourner Erreur("...").
    // Retour : { "ip_poste": ..., "sous_reseau": ... }
    public static JsonNode ObtenirSousReseau() =>
    throw new NotImplementedException("TODO 2 : ObtenirSousReseau");
    // TODO 3 : exiger une connexion, valider le CIDR (IPNetwork.TryParse),
    // refuser toute plage hors Config.ReseauxAutorises.
    // Retour : tableau de { "ip", "mac", "nom" } du scénario courant.
    // Attention : un JsonNode n'a qu'un seul parent, utilisez DeepClone().
    public static JsonNode ScannerReseau(string cidr) =>
    throw new NotImplementedException("TODO 3 : ScannerReseau");
    // TODO 4 : chercher les 3 premiers octets de la MAC (en majuscules)
    // dans "fabricants". Retour : { "mac": ..., "fabricant": ... } ("Inconnu" si absent).
    public static JsonNode IdentifierFabricant(string mac) =>
    throw new NotImplementedException("TODO 4 : IdentifierFabricant");
    /// <summary>Fourni : ouvre la base et crée la table si nécessaire.</summary>
    public static SqliteConnection OuvrirBase()
    {
        var db = new SqliteConnection($"Data Source={Config.BaseSqlite};Pooling=False");
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS appareil (
        mac TEXT PRIMARY KEY, ip TEXT NOT NULL, nom TEXT,
        vu_le TEXT DEFAULT CURRENT_TIMESTAMP)";
        cmd.ExecuteNonQuery();
        return db;
    }
    // TODO 5 : scanner le réseau, comparer les MAC avec la table appareil, puis
    // remplacer l'inventaire (transaction et requêtes paramétrées obligatoires).
    // Retour : { "nouveaux": [mac, ...], "disparus": [mac, ...] }
    public static JsonNode ComparerInventaire() =>
    throw new NotImplementedException("TODO 5 : ComparerInventaire");
}