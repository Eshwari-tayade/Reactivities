using System;
using AutoMapper;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class EditActivity
{
    public class Command : IRequest
    {
        public required Activity activity { get; set; }
    }

    public class Handler(AppDBContextClass context, IMapper mapper) : IRequestHandler<Command>
    {
        public async Task Handle(Command command, CancellationToken cancellationToken)
        {
                    var activity = await context.Activities
                    .FindAsync(command.activity.Id, cancellationToken) ?? throw new Exception("Activity now found.");

            //activity.Title = command.activity.Title; manuall mapping
            mapper.Map(command.activity, activity);//Automapper


            await context.SaveChangesAsync(cancellationToken);
        }
    }
}