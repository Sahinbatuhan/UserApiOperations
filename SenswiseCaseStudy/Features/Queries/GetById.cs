using MediatR;
using SenswiseCaseStudy.Entities;

namespace SenswiseCaseStudy.Features.Queries
{
    public class GetById
    {        
    public record GetUserByIdQuery(int Id) : IRequest<User?>;
    
    }
}
