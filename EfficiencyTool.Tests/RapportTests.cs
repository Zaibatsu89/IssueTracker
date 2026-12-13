using Xunit;

namespace EfficiencyTool.Tests;

/// <summary>Controleert het kalibratierapport (schatting versus werkelijk).</summary>
[Collection("ConsoleEnExitCode")]
public class RapportTests
{
    private static readonly DateTime Start = new(2026, 1, 5, 9, 0, 0, DateTimeKind.Unspecified);

    private static WerkItem Afgerond(string key, double schatting, double effort) =>
        new(key, schatting, Start, Start.AddHours(effort), effort, effort, 0.0, 1.0, 1.0);

    [Fact]
    public void Bouw_zonder_items_meldt_geen_afgemelde_items()
    {
        Assert.Equal("Geen afgemelde items.", Rapport.Bouw([]));
    }

    [Fact]
    public void Bouw_met_alleen_open_items_telt_ze()
    {
        Assert.Equal("Geen afgemelde items (1 openstaand).", Rapport.Bouw([new WerkItem("A-1", 2.0, Start)]));
    }

    [Fact]
    public void Bouw_toont_per_item_en_totaal()
    {
        string tekst = Rapport.Bouw([Afgerond("ABC-1", 2.0, 3.0), Afgerond("ABC-2", 4.0, 3.0), new WerkItem("ABC-3", 1.0, Start)]);

        Assert.Contains("ABC-1", tekst);
        Assert.Contains("+1", tekst);
        Assert.Contains("1.50x", tekst);
        Assert.Contains("-1", tekst);
        Assert.Contains("0.75x", tekst);
        Assert.Contains("Totaal (2)", tekst);
        Assert.Contains("1.00x", tekst);
        Assert.Contains("Nog openstaand: 1", tekst);
    }

    [Theory]
    [InlineData(2.000001, 2.0)]
    [InlineData(1.999999, 2.0)]
    public void Bouw_toont_nul_zonder_teken_bij_verschil_dat_naar_nul_afrondt(double schatting, double effort)
    {
        string tekst = Rapport.Bouw([Afgerond("ABC-1", schatting, effort)]);

        Assert.DoesNotContain("-0 ", tekst);
        Assert.DoesNotContain("+0 ", tekst);
    }

    [Fact]
    public void VoerRapportUit_leest_opslag_en_toont_totaal()
    {
        string map = Path.Combine(Path.GetTempPath(), "EfficiencyRapport-" + Guid.NewGuid().ToString("N"));
        string pad = Path.Combine(map, "items.json");
        var oudeUitvoer = Console.Out;
        using var uitvoer = new StringWriter();
        try
        {
            ItemRegistratie.RegistreerStart(pad, "ABC-1", 2.0, Start);
            ItemRegistratie.RegistreerAfmelding(pad, "ABC-1", Start.AddHours(3), 3.0, 0.0);
            Console.SetOut(uitvoer);
            Program.VoerRapportUit(pad);
        }
        finally
        {
            Console.SetOut(oudeUitvoer);
            if (Directory.Exists(map))
                Directory.Delete(map, true);
        }
        Assert.Contains("Totaal (1)", uitvoer.ToString());
    }
}
