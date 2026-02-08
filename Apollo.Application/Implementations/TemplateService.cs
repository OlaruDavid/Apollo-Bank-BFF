using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Implementations;

public class TemplateService(ITemplateRepository repo) : ITemplateService
{
    public async Task<List<TemplateResponse>> GetAll(Guid userId)
    {
        var list = await repo.GetByUserAsync(userId);

        return list.Select(t => new TemplateResponse
        {
            Id = t.Id,
            Name = t.Name,
            Amount = t.Amount,
            ToPhoneNumber = t.ToPhoneNumber,
            ToIban = t.ToIban,
            Description = t.Description
        }).ToList();
    }

    public async Task<TemplateResponse?> GetById(Guid userId, Guid id)
    {
        var t = await repo.GetByIdAsync(id, userId);
        
        if (t == null) 
            return null;

        return new TemplateResponse
        {
            Id = t.Id,
            Name = t.Name,
            Amount = t.Amount,
            ToPhoneNumber = t.ToPhoneNumber,
            ToIban = t.ToIban,
            Description = t.Description
        };
    }

    public async Task<Guid> Create(Guid userId, CreateTemplateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ToPhoneNumber) && string.IsNullOrWhiteSpace(request.ToIban))
            throw new Exception("You must specify either phone number or IBAN.");

        var template = new PaymentTemplate
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name,
            Amount = request.Amount,
            ToPhoneNumber = request.ToPhoneNumber,
            ToIban = request.ToIban,
            Description = request.Description
        };

        await repo.AddAsync(template);
        await repo.SaveChangesAsync();

        return template.Id;
    }

    public async Task Delete(Guid userId, Guid id)
    {
        var template = await repo.GetByIdAsync(id, userId) ?? throw new Exception("Template not found.");

        await repo.DeleteAsync(template);
        await repo.SaveChangesAsync();
    }
}
