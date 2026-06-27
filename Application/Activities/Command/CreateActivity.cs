using System;
using System.Formats.Asn1;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class CreateActivity
{
    public class Command : IRequest<string>
    {
        public required Activity Activity { get; set; }

    }

    public class Handler(AppDBContextClass context) : IRequestHandler<Command, string>
    {
        public async Task<string> Handle(Command command, CancellationToken cancellationToken)
        {
            context.Activities.Add(command.Activity);
            await context.SaveChangesAsync(cancellationToken);
            return command.Activity.Id;
        }
    }
}