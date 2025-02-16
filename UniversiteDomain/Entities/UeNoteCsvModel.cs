using CsvHelper.Configuration;

public class UeNoteCsvModel
{
    public long NumEtud { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public double Note { get; set; } 
}

public class UeNoteCsvMap : ClassMap<UeNoteCsvModel>
{
    public UeNoteCsvMap()
    {
        Map(m => m.NumEtud).Name("NumEtud");
        Map(m => m.Nom).Name("Nom");
        Map(m => m.Prenom).Name("Prenom");
        Map(m => m.Note).Name("Note");
    }
}