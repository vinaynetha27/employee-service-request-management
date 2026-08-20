using EmployeManagement.DTOs;
using EmployeManagement.Models;

namespace EmployeManagement.Services
{
    public interface IRequestService
    {
        public Task<IEnumerable<ServiceRequestDto?>> GetAllServiceRequests();
        public Task<ServiceRequest> CreateRequest(ServiceRequestDto request);
        public Task<bool> AssignRequest(int requestId, int assignedToId);
        public Task<bool> UpdateRequest(ServiceRequestDto request);
        public Task<bool> DeleteRequest(int id);
        public Task<CatUsers> GetCatUsers();
        public Task<Users?> Login(Login login);
    }
}
