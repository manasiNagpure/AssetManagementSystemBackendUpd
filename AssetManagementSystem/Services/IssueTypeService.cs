using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class IssueTypeService : IIssueTypeService
    {
        private readonly IRepository<int, IssueType> _repo;

        public IssueTypeService(IRepository<int, IssueType> repo)
        {
            _repo = repo;
        }

        public async Task<IssueType> AddIssueType(IssueType issueType)
        {
            var all = await _repo.GetAll();
            if (all.Any(i => i.IssueTypeName == issueType.IssueTypeName))
                throw new DuplicateRequestException("Issue type name already exists.");

            return await _repo.Add(issueType);
        }

        public async Task<IssueType> DeleteIssueType(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException("Issue type not found.");
            return await _repo.Delete(id);
        }

        public async Task<IssueType> GetIssueTypeById(int id)
        {
            var issueType = await _repo.GetById(id);
            if (issueType == null)
                throw new NotFoundException("Issue type not found.");
            return issueType;
        }

        public async Task<IEnumerable<IssueType>> GetIssueTypes(int pageNumber, int pageSize)
        {
            var list = await _repo.GetPaged(pageNumber, pageSize);
            if (!list.Any())
                throw new NoEntriesException("No issue types found.");
            return list;
        }

        public async Task<IssueType> UpdateIssueType(int id, IssueType issueType)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException("Issue type not found.");
            // Update fields
            existing.IssueTypeName = issueType.IssueTypeName;
            return await _repo.Update(id, existing);
        }
    }
}
