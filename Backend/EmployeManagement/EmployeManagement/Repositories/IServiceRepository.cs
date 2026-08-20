using EmployeManagement.DTOs;
using EmployeManagement.Models;

namespace EmployeManagement.Repositories
{
    public interface IServiceRepository
    {
        public Task<IEnumerable<ServiceRequestDto?>> GetAllServiceRequests();
        public Task<ServiceRequest> CreateRequest(ServiceRequest request);
        public Task<bool> AssignRequest(int requestId, int assignedToId);
        public Task<bool> UpdateRequest(ServiceRequest request);
        public Task<bool> DeleteRequest(int id);
        public Task<CatUsers> GetCatUsers();

        public Task<Users?> Login(Login login);
    }
}
