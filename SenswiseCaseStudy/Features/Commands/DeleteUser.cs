using MediatR;

namespace SenswiseCaseStudy.Features.Commands
{
    public static class DeleteUser
    {
    public record DeleteUserCommand(int Id) : IRequest<Unit>;
    }
}
