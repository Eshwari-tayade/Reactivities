using System;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class DeleteActivity
{
    public class Command : IRequest
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDBContextClass context) : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities
             .FindAsync(request.Id, cancellationToken) ?? throw new Exception("Activity now found.");

            context.Activities.Remove(activity);

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}