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
    public static JsonNode ConnecterWifi(string ssid, string motDePasse)
    {
        if (!Config.SsidAutorises.Contains(ssid))
        {
            return Erreur("SSID non autorisé");
        }
        var reseau = TrouverReseau(ssid);
        if (reseau == null)
        {
            return Erreur("Réseau non trouvé");
        }
        if ((string?)reseau["mot_de_passe"] != motDePasse)
        {
            return Erreur("Mot de passe incorrect");
        }
        Ssid = ssid;
        return new JsonObject { ["ok"] = true, ["ssid"] = Ssid };
    }
    // TODO 2 : si aucun réseau n'est connecté, retourner Erreur("...").
    // Retour : { "ip_poste": ..., "sous_reseau": ... }
    public static JsonNode ObtenirSousReseau()
    {
        if(Ssid == null)
        {
            return Erreur("Aucun réseau connecté");
        }
        return new JsonObject
        {
            ["ip_poste"] = ChargerSimulation()["ip_poste"]?.DeepClone(),
            ["sous_reseau"] = ChargerSimulation()["sous_reseau"]?.DeepClone()
        };
    }
    // TODO 3 : exiger une connexion, valider le CIDR (IPNetwork.TryParse),
    // refuser toute plage hors Config.ReseauxAutorises.
    // Retour : tableau de { "ip", "mac", "nom" } du scénario courant.
    // Attention : un JsonNode n'a qu'un seul parent, utilisez DeepClone().
    public static JsonNode ScannerReseau(string cidr)
    {
        ConnecterWifi(Config.SsidAutorises[0],ChargerSimulation()["mot_de_passe"]?.ToString() ?? "");
        cidr = cidr.Trim();
        if(!IPNetwork.TryParse(cidr, out var plage))
        {
            return Erreur("Plage invalide");
        }
        if(!Config.ReseauxAutorises.Contains(cidr))
        {
            return Erreur("Plage interdite");
        }
        return ChargerSimulation()["scenarios"]![Scenario]!.DeepClone();
    }
    // TODO 4 : chercher les 3 premiers octets de la MAC (en majuscules)
    // dans "fabricants". Retour : { "mac": ..., "fabricant": ... } ("Inconnu" si absent).
    public static JsonNode IdentifierFabricant(string mac)
    {
        string fabricant = "Inconnu";
        string prefixe = string.Join(":", mac.Split(':').Take(3)).ToUpper();
        JsonNode fabricants = ChargerSimulation()["fabricants"]!;
        foreach (var f in fabricants.AsObject())
        {
            if (f.Value.ToString() == prefixe)
            {
                fabricant = f.Value.ToString();
                break;
            }
        }
        return new JsonObject
        {
            ["mac"] = mac,
            ["fabricant"] = fabricant
        };
    }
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
    public static JsonNode ComparerInventaire()
    {
        JsonArray ancienInventaire =
        (JsonArray)ChargerSimulation()["scenarios"]![Scenario]!.DeepClone();
        ScannerReseau(Config.ReseauxAutorises[0]);
        JsonNode nouveauInventaire = (JsonArray)ChargerSimulation()["scenarios"]![Scenario]!.DeepClone();
        var nouveaux = new JsonArray();
        var disparus = new JsonArray();
        var ancienMacs = new HashSet<string>(ancienInventaire.AsArray().Select(a => (string?)a!["mac"] ?? ""));
        var nouveauMacs = new HashSet<string>(nouveauInventaire.AsArray().Select(a => (string?)a!["mac"] ?? ""));
        foreach (var mac in nouveauMacs)
        {
            if (!ancienMacs.Contains(mac))
            {
                nouveaux.Add(mac);
            }
        }
        foreach (var mac in ancienMacs)
        {
            if (!nouveauMacs.Contains(mac))
            {
                disparus.Add(mac);
            }
        }
        return new JsonObject{
            ["nouveaux"] = nouveaux,
            ["disparus"] = disparus
        };
    }
}