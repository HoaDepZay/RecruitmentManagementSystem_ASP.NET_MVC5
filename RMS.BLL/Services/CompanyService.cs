using System.Linq;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // BR-E01: Phải có Company Profile được duyệt mới đăng tin
        public bool CanPostJob(int companyId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var company = _unitOfWork.Companies.GetById(companyId);
            
            if (company == null)
            {
                errorMessage = "Không tìm thấy hồ sơ công ty.";
                return false;
            }

            if (company.Status != "APPROVED")
            {
                errorMessage = "Công ty của bạn chưa được phê duyệt. Vui lòng chờ Admin kiểm duyệt để có thể đăng tin.";
                return false;
            }

            return true;
        }
    }
}
