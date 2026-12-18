namespace NetAgent;
using System.Net;
using System.Text.Json.Nodes;
/// <summary>Configuration. Les règles de sécurité sont ici, jamais dans le prompt.</summary>
public static class Config
{
    public static readonly string[] SsidAutorises = { "LAB-NetAgent" };
    public static readonly string[] ReseauxAutorises = { "192.168.50.0/24" };
    public static string FichierSimulation =
    Path.Combine(AppContext.BaseDirectory, "reseau_fictif.json");
    public static string BaseSqlite = "inventaire.db";
    public const string OllamaUrl = "http://localhost:11434/api/chat";
    public const string Modele = "qwen2.5:7b"; // modèle compatible avec l'appel d'outils
}