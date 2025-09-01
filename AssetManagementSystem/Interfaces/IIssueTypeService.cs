using AssetManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IIssueTypeService
    {
        Task<IEnumerable<IssueType>> GetIssueTypes(int pageNumber, int pageSize);
        Task<IssueType> GetIssueTypeById(int id);
        Task<IssueType> AddIssueType(IssueType issueType);
        Task<IssueType> UpdateIssueType(int id, IssueType issueType);
        Task<IssueType> DeleteIssueType(int id);
    }
}
