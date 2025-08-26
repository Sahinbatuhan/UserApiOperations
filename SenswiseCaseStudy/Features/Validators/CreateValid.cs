using FluentValidation;
using static SenswiseCaseStudy.Features.Commands.CreateUser;

namespace SenswiseCaseStudy.Features.Validators
{
    public class CreateValid : AbstractValidator<CreateUserCommand>
    {
        public CreateValid()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("FirstName is required");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("LastName is required");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid Email is required");
        }
    }
}
