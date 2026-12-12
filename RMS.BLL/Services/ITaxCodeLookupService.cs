using System.Threading.Tasks;

namespace RMS.BLL.Services
{
    public class TaxCodeLookupResult
    {
        public bool Success { get; set; }
        public string TaxCode { get; set; }
        public string CompanyName { get; set; }
        public string ShortName { get; set; }
        public string InternationalName { get; set; }
        public string Address { get; set; }
        public string MatchStatus { get; set; } // MATCHED, MISMATCH, NOT_FOUND, API_UNAVAILABLE
        public string Message { get; set; }
    }

    public interface ITaxCodeLookupService
    {
        Task<TaxCodeLookupResult> LookupAsync(string taxCode, string declaredCompanyName = null);
    }
}
