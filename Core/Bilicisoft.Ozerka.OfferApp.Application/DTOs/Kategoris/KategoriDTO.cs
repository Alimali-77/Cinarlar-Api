namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;

public class KategoriCreateModel
{
    public long? UstKategoriId { get; set; }
    public string Ad { get; set; }
    public string Aciklama { get; set; } = "";
    public bool IsUstKategori { get; set; }
}

public class KategoriUpdateModel
{
    public long Id { get; set; }
    public long? UstKategoriId { get; set; }
    public string Ad { get; set; }
    public string Aciklama { get; set; } = "";
    public bool IsUstKategori { get; set; }
}

public class KategoriDropdownModel
{
    public long Id { get; set; }
    public string Ad { get; set; }
    public bool Disabled { get; set; } = false;
    public bool Checked { get; set; } = false;
    public List<KategoriDropdownModel>? Kategoris { get; set; }
}

public class KategoriDropdownVM
{
    public List<KategoriDropdownModel> Kategoris { get; set; }
    public bool IsUstKategori { get; set; }
    //public long UstKategoriId { get; set; }
}


public class KategoriFilterSearchVM
{
    public string? Ad { get; set; }
    public string? Adres { get; set; }
    public List<long>? Kategoris { get; set; }
}