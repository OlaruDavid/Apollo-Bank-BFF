using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface ITemplateService
{
    Task<List<TemplateResponse>> GetAll(Guid userId);
    Task<TemplateResponse?> GetById(Guid userId, Guid id);
    Task<Guid> Create(Guid userId, CreateTemplateRequest request);
    Task Delete(Guid userId, Guid id);
}
