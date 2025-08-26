using MediatR;
using SenswiseCaseStudy.Entities;

namespace SenswiseCaseStudy.Features.Queries
{
    public class GetAllUsers
    {
        public record GetAllUsersQuery() : IRequest<List<User>>;
    }
}
