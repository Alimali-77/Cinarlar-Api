namespace Bilicisoft.External.SPK.Application.Utility
{
    public interface IClientUtility
    {
        (long id, string userName) GetAdminUser();
    }
}
