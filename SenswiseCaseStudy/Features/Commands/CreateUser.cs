using MediatR;

namespace SenswiseCaseStudy.Features.Commands
{
    public static class CreateUser
    {
        public record CreateUserCommand(string FirstName, string LastName, string Email, string? Address) : IRequest<int>;
    }
}
