using MediatR;
using Microsoft.EntityFrameworkCore;
using SenswiseCaseStudy.Entities;
using static SenswiseCaseStudy.Features.Commands.CreateUser;
using static SenswiseCaseStudy.Features.Commands.DeleteUser;
using static SenswiseCaseStudy.Features.Commands.UpdateUser;
using static SenswiseCaseStudy.Features.Queries.GetAllUsers;
using static SenswiseCaseStudy.Features.Queries.GetById;

namespace SenswiseCaseStudy.Features
{
    public class Handlers : IRequestHandler<CreateUserCommand, int>,
        IRequestHandler<UpdateUserCommand, Unit>,
        IRequestHandler<DeleteUserCommand, Unit>,
        IRequestHandler<GetAllUsersQuery, List<User>>,
        IRequestHandler<GetUserByIdQuery, User?>
    {
        private readonly AppDbContext _context;

        public Handlers(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Address = request.Address
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user.Id;
        }

        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) throw new Exception("User not found");

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.Address = request.Address;

            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) throw new Exception("User not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }

        public async Task<List<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.ToListAsync(cancellationToken);
        }
        public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
        }
    }

}
