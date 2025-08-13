namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;

public class RoleCreateModel
{
    public string Name { get; set; }
}

public class RoleUpdateModel
{
    public long Id { get; set; }
    public string Name { get; set; }
}

public class RoleSingleVM
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string? Ad { get; set; }
    public List<string> Claims { get; set; }
}
