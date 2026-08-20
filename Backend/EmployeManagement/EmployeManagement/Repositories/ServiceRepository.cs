using EmployeManagement.Data;
using EmployeManagement.DTOs;
using EmployeManagement.Migrations;
using EmployeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeManagement.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly AppDbContext appDbContext;
        public ServiceRepository(AppDbContext _appDbContext)
        {
            appDbContext = _appDbContext;
        }
        public async Task<bool> AssignRequest(int requestId, int assignedToId)
        {
            try
            {
                var item = await appDbContext.serviceRequests.FirstOrDefaultAsync(x => x.Id == requestId);
                if (item == null)
                {
                    return false;
                }
                item.AssingedToId = assignedToId;
                await appDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("error", ex);
            }
        }

        public async Task<ServiceRequest> CreateRequest(ServiceRequest request)
        {
            try
            {
                var result = await appDbContext.serviceRequests.AddAsync(request);
                await appDbContext.SaveChangesAsync();
                return result.Entity;
            }
            catch (Exception ex)
            {
                throw new Exception("error", ex);
            }
        }

        public async Task<bool> DeleteRequest(int id)
        {
            try
            {
                var item = await appDbContext.serviceRequests.FirstOrDefaultAsync(x => x.Id == id);
                if (item == null)
                {
                    return false;
                }
                appDbContext.serviceRequests.Remove(item);
                await appDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("error", ex);
            }
        }

        public async Task<IEnumerable<ServiceRequestDto?>> GetAllServiceRequests()
        {
            try
            {
                var result = await (from request in appDbContext.serviceRequests
                             join category in appDbContext.categories
                             on request.CategoryId equals category.Id
                             join creator in appDbContext.Users
                             on request.CreatedById equals creator.Id
                             join assginee in appDbContext.Users
                             on request.AssingedToId equals assginee.Id
                             into assingedUsers
                             from assginee in assingedUsers.DefaultIfEmpty()

                             select new ServiceRequestDto
                             {
                                 Id = request.Id,
                                 Title = request.Title,
                                 Description = request.Description,
                                 Priority = request.Priority,
                                 Status = request.Status,
                                 CategoryName = category.CategoryName,
                                 AssingedTo = assginee.Name,
                                 CreatedBy = creator.Name,
                                 CreatedDate = request.CreatedDate
                             }).ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("error", ex);
            }
        }

        public async Task<CatUsers> GetCatUsers()
        {
            try
            {
                var users = await appDbContext.Users.ToListAsync();
                var categories = await appDbContext.categories.ToListAsync();

                return new CatUsers
                {
                    Users = users,
                    Category = categories,
                };
            }catch(Exception ex) { throw new Exception("error", ex); }
        }

        public async Task<Users?> Login(Login login)
        {
            try
            {
                var result = await appDbContext.Users.FirstOrDefaultAsync(x => x.Email == login.email);
                
                return result;
            }catch(Exception ex)
            {
                throw new Exception("error", ex);
            }
        }

        public async Task<bool> UpdateRequest(ServiceRequest request)
        {
            try
            {
                var item = await appDbContext.serviceRequests.FirstOrDefaultAsync(x => x.Id == request.Id);
                if (item == null)
                {
                    return false;
                }
                item.Title = request.Title;
                item.Description = request.Description;
                item.Priority = request.Priority;
                item.Status = request.Status;
                item.CategoryId = request.CategoryId;
                item.CreatedById = request.CreatedById;
                await appDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("error", ex);
            }
        }
    }
}
