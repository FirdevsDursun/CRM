using AutoMapper;
using Core.Abstracts;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Http;
using System.Data;
using System.Linq.Expressions;
using System.Security.Claims;
using Utilities.Helpers;
using Utilities.Respnses;

namespace Business.Services
{
    public class LeadService : ILeadService
    {
        private readonly IUnitOfWork UnitOfWork;
        private readonly IMapper mapper;

        public LeadService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.UnitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<IResult> AddActivityAsync(ActivityType type, int lead_id, ClaimsPrincipal user)
        {
            try
            {
                var lead = await UnitOfWork.LeadRepository.FindByIdAsync(lead_id);
                if (lead != null && user != null)
                {
                    var activity = new Activity
                    {
                        Subject = $"{type}:{lead.Name}",
                        Type = type,
                        RelatedLeadId = lead_id,
                        AssignedUserId = user.FindFirstValue(ClaimTypes.NameIdentifier),
                        DueDate = DateTime.Now,
                    };
                    await UnitOfWork.ActivityRepository.CreateAsync(activity);
                    await UnitOfWork.ComitAsync();
                    return new SuccessResult();
                }
                return new ErrorResult(["Lead or User not found!"]);

            }
            catch (Exception ex)
            {

                return new ErrorResult(["Operation failed!" + ex.Message]);
            }
        }

        public async Task<IResult> ConvertToCustomer(CustomerCreateDTO model)
        {
            try
            {
                var lead = await UnitOfWork.LeadRepository.FindByIdAsync(model.LeadId);
                if(lead != null)
                {
                    var Customer = mapper.Map<Customer>(model);
                    await UnitOfWork.CustomerRepository.CreateAsync(Customer);
                    await UnitOfWork.ComitAsync();


                    lead.Status = LeadStatus.Converted;
                    lead.CreatedDate = DateTime.Now;
                    lead.ConvertedCustomerId = Customer.Id;
                    await UnitOfWork.LeadRepository.UpdateAsync(lead);
                    await UnitOfWork.ComitAsync();
                    return new SuccessResult();

                }
                return new ErrorResult(["Lead not found!"]);

            }
            catch (Exception ex)
            {

                return new ErrorResult(["Operation failed!", ex.Message]);
            }
        }

        public async Task<IResult> CreateAsync(LeadCreateDTO model)
        {
            try
            {
                var lead = mapper.Map<Lead>(model);
                await UnitOfWork.LeadRepository.CreateAsync(lead);
                await UnitOfWork.ComitAsync();
                return new SuccessResult();
            }
            catch (Exception ex)
            {
                return new ErrorResult([ex.Message]);

            }

        }

        public async Task<IEnumerable<LeadListItemDTO>> GetAllAsync(ClaimsPrincipal user)
        {
            if (user.IsInRole("Admin"))
            {
                var leads = await UnitOfWork.LeadRepository.FindManyAsync(null, "ConvertedCustomer", "AssignedUser");
                return mapper.Map<IEnumerable<LeadListItemDTO>>(leads);
            }
            else
            {
                var leads = await UnitOfWork.LeadRepository.FindManyAsync(
                    x => x.AssignedUserId == user.FindFirstValue(ClaimTypes.NameIdentifier) || x.AssignedUserId == null, "ConvertedCustomer", "AssignedUser");
                return mapper.Map<IEnumerable<LeadListItemDTO>>(leads);
            }

        }
        public async Task<LeadDetailDTO?> GetDetailAsync(int lead_id)
        {
            var leads = await UnitOfWork.LeadRepository.FindManyAsync(x=>x.Id == lead_id, "ConvertedCustomer", "AssignedUser", "Activities");
            var lead = leads.FirstOrDefault();
            return lead != null ? mapper.Map<LeadDetailDTO>(lead) : null;
        }

        public async Task<IResult> ImportFromFileAsync(IFormFile file)
        {
            try
            {
                using var stream = file.OpenReadStream();
                string ext = Path.GetExtension(file.FileName);

                var result = ext switch
                {
                    ".csv" => await DataImporters.ImportCsvAsync<LeadCreateDTO>(stream),
                    ".json" => await DataImporters.ImportJsonAsync<LeadCreateDTO>(stream),
                    ".xlsx" => await DataImporters.ImportExcelAsync<LeadCreateDTO>(stream),
                    _ => null
                };

                if (result == null)
                {
                    return new ErrorResult(["Only .csv, .json and .xlsx files accepted!"]);
                }

                var importedLeads = mapper.Map<IEnumerable<Lead>>(result);
                await UnitOfWork.LeadRepository.CreatManyAsync(importedLeads);
                await UnitOfWork.ComitAsync();

                return new SuccessResult();
            }
            catch (Exception ex)
            {

                return new ErrorResult([ex.Message]);
            }
        }

        public async Task<IResult> PickLeadAsync(int leadId, ClaimsPrincipal user)
        {
            try
            {
                var lead = await UnitOfWork.LeadRepository.FindByIdAsync(leadId);
                if (lead == null)
                {
                    return new ErrorResult(["Lead not found!"]);
                }
                lead.AssignedUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                await UnitOfWork.LeadRepository.UpdateAsync(lead);
                await UnitOfWork.ComitAsync();
                return new SuccessResult();

            }
            catch (Exception ex)
            {

                return new ErrorResult(["Assignment fail!" + ex.Message]);
            }
        }
    }
}
