using Carter;
using MediatR;
using VSA.Data;
using Task = VSA.Entities.Task;

namespace VSA.Features.Tasks;

public static class CreateTask
{
    public record Command(string Name, string Description, DateTime Start, DateTime? End, Guid AssigneeId) : IRequest<Result>;

    public record Result(Guid Id, string Name,  string Description, DateTime Start, DateTime? End);
    
    public class Handler(VsaDbContext context) : IRequestHandler<Command, Result>
    {
        public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
        {
            var task = new Task
            {
                Name = request.Name,
                Description = request.Description,
                AssigneeId = request.AssigneeId,
                Start = request.Start,
                End = request.End,
            };
            context.Tasks.Add(task);
            await context.SaveChangesAsync(cancellationToken);
            return new Result(task.Id, task.Name, task.Description, task.Start, task.End);
        }
    }
    
    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("tasks", async (ISender sender, Command command) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/tasks/{result.Id}", result);
            })
            .Produces<Result>(StatusCodes.Status201Created);
        }
    }
}