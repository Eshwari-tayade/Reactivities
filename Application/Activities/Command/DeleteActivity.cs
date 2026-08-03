using System;
using Application.Core;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class DeleteActivity
{
    public class Command : IRequest<Results<Unit>>
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDBContextClass context) : IRequestHandler<Command, Results<Unit>>
    {
        public async Task<Results<Unit>> Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync(request.Id, cancellationToken);

            if (activity == null)
                return Results<Unit>.Failure("Activity not found.", 404);

            context.Activities.Remove(activity);

            var result = await context.SaveChangesAsync(cancellationToken) >= 1;

            if (result != true)
                return Results<Unit>.Failure("Failed to delete activity.", 400);

            return Results<Unit>.Success(Unit.Value);
        }
    }
}