using System.Security.Cryptography;
using Carter;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VSA.Data;
using VSA.Entities;

namespace VSA.Features.Users;

public static class RegisterUser
{
    public record Command(string Name, string Email, string Password) : IRequest<Result>;

    public record Result(Guid Id, string Name, string Email);

    public class Handler(VsaDbContext context) : IRequestHandler<Command, Result>
    {
        public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
        {
            var emailTaken = await context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
            if (emailTaken)
            {
                throw new InvalidOperationException("Email already registered.");
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = HashPassword(request.Password),
            };

            context.Users.Add(user);
            await context.SaveChangesAsync(cancellationToken);

            return new Result(user.Id, user.Name, user.Email);
        }

        private static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("users/register", async (ISender sender, Command command) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/users/{result.Id}", result);
            })
            .Produces<Result>(StatusCodes.Status201Created);
        }
    }
}
