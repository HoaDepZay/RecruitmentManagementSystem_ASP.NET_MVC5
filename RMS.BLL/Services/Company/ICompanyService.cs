namespace RMS.BLL.Services
{
    public interface ICompanyService
    {
        bool CanPostJob(int companyId, out string errorMessage);
    }
}
