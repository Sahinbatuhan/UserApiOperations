using MediatR;

namespace SenswiseCaseStudy.Features.Commands
{
    public static class UpdateUser 
    {
        public record UpdateUserCommand(int Id, string FirstName, string LastName, string Email, string? Address) : IRequest<Unit>;
    }
}
