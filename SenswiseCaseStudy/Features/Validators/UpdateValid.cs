using FluentValidation;
using static SenswiseCaseStudy.Features.Commands.UpdateUser;

namespace SenswiseCaseStudy.Features.Validators
{
    public class UpdateValid : AbstractValidator<UpdateUserCommand>
    {
        public UpdateValid()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}
