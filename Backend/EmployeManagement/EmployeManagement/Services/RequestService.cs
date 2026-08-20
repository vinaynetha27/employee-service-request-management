using Azure.Core;
using EmployeManagement.DTOs;
using EmployeManagement.Models;
using EmployeManagement.Repositories;

namespace EmployeManagement.Services
{
    public class RequestService : IRequestService
    {
        private readonly IServiceRepository serviceRepository;

        public RequestService(IServiceRepository _serviceRepository)
        {
            serviceRepository = _serviceRepository;
        }
        public async Task<bool> AssignRequest(int requestId, int assignedToId)
        {
            try
            {
                return await serviceRepository.AssignRequest(requestId, assignedToId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async  Task<ServiceRequest> CreateRequest(ServiceRequestDto request)
        {
            try
            {
                ServiceRequest r = new ServiceRequest
                {
                    Id= request.Id,
                    CategoryId = request.CategoryId,
                    Description = request.Description,
                    CreatedById = request.CreatedById,
                    AssingedToId = request.AssingedToId,
                    Priority = request.Priority,
                    Status = request.Status,
                    Title = request.Title
                };
                return await serviceRepository.CreateRequest(r);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<bool> DeleteRequest(int id)
        {
            try
            {
                return await serviceRepository.DeleteRequest(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<IEnumerable<ServiceRequestDto?>> GetAllServiceRequests()
        {
            try
            {
                return await serviceRepository.GetAllServiceRequests();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public Task<CatUsers> GetCatUsers()
        {
            try
            {
                return serviceRepository.GetCatUsers();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<Users?> Login(Login login)
        {
            try
            {
                return await serviceRepository.Login(login);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<bool> UpdateRequest(ServiceRequestDto request)
        {
            try
            {
                ServiceRequest r = new ServiceRequest
                {
                    Id = request.Id,
                    CategoryId = request.CategoryId,
                    Description = request.Description,
                    CreatedById = request.CreatedById,
                    AssingedToId = request.AssingedToId,
                    Priority = request.Priority,
                    Status = request.Status,
                    Title = request.Title
                };
                return await serviceRepository.UpdateRequest(r);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

    }
}
