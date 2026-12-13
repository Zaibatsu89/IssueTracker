using System.Globalization;
using System.Text;

namespace EfficiencyTool;

/// <summary>Bouwt het kalibratierapport: schatting versus werkelijke effort per afgerond item en in totaal (alle hoeveelheden in uren).</summary>
public static class Rapport
{
    /// <summary>Maakt de rapporttekst voor de afgeronde items in <paramref name="items"/>; openstaande items worden alleen geteld.</summary>
    /// <param name="items">Alle geregistreerde items (openstaand en afgerond).</param>
    /// <returns>Meerregelige tekst, zonder afsluitende nieuwe regel.</returns>
    public static string Bouw(IReadOnlyList<WerkItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var afgerond = items.Where(i => i.WerkelijkeEffortUren is not null).ToList();
        int open = items.Count - afgerond.Count;

        if (afgerond.Count == 0)
            return open == 0 ? "Geen afgemelde items." : $"Geen afgemelde items ({open} openstaand).";

        var sb = new StringBuilder();
        sb.AppendLine("Schatting vs werkelijk (uren):");
        sb.AppendLine($"  {"Key",-14}{"Schatting",10}{"Werkelijk",11}{"Verschil",10}{"Werkelijk/schatting",21}");

        foreach (WerkItem item in afgerond)
            sb.AppendLine(Regel(item.Key, item.SchattingUren, item.WerkelijkeEffortUren!.Value));

        double totaalSchatting = afgerond.Sum(i => i.SchattingUren);
        double totaalEffort = afgerond.Sum(i => i.WerkelijkeEffortUren!.Value);
        sb.AppendLine(Regel($"Totaal ({afgerond.Count})", totaalSchatting, totaalEffort));

        if (open > 0)
            sb.AppendLine($"Nog openstaand: {open} (niet meegeteld)");
        sb.Append("Let op: bij overlappende items kunnen roosteruren dubbel meetellen in het totaal.");
        return sb.ToString();
    }

    private static string Regel(string label, double schatting, double effort)
    {
        // Eerst afronden: het teken en de weergave moeten van dezelfde (afgeronde) waarde komen, anders ontstaat "-0" of "+0".
        double verschil = Math.Round(effort - schatting, 5, MidpointRounding.AwayFromZero) + 0.0;
        string verhouding = schatting > 0.0
            ? Math.Round(effort / schatting, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture) + "x"
            : "-";
        string tekenVerschil = (verschil > 0.0 ? "+" : "") + F(verschil);
        return $"  {label,-14}{F(schatting),10}{F(effort),11}{tekenVerschil,10}{verhouding,21}";
    }

    private static string F(double waarde) => Math.Round(waarde, 5, MidpointRounding.AwayFromZero).ToString("0.#####", CultureInfo.InvariantCulture);
}
