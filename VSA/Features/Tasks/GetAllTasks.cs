using Carter;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VSA.Data;

namespace VSA.Features.Tasks;

public static class GetAllTasks
{
    public record Query :  IRequest<IEnumerable<Response>>;
    
    public record Response(string Name, string Description, bool IsCompleted);

    public class Handler(VsaDbContext context) : IRequestHandler<Query, IEnumerable<Response>>
    {
        public async Task<IEnumerable<Response>> Handle(Query request, CancellationToken cancellationToken)
        {
            var tasks = await context.Tasks.ToListAsync(cancellationToken);
            return tasks.Select(x => new Response(x.Name, x.Description, x.IsCompleted));
        }
    }
    
    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("tasks", async (ISender sender) => 
                await sender.Send(new Query()))
                .Produces<IEnumerable<Response>>();
        }
    }
}