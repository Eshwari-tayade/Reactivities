using System;
using Application.Core;
using AutoMapper;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class EditActivity
{
    public class Command : IRequest<Results<Unit>>
    {
        public required Activity activity { get; set; }
    }

    public class Handler(AppDBContextClass context, IMapper mapper) : IRequestHandler<Command, Results<Unit>>
    {
        public async Task<Results<Unit>> Handle(Command command, CancellationToken cancellationToken)
        {
            var activity = await context.Activities
            .FindAsync(command.activity.Id, cancellationToken);


            if (activity == null)
                return Results<Unit>.Failure("Activity not found.", 404);

            //activity.Title = command.activity.Title; manuall mapping
            mapper.Map(command.activity, activity);//Automapper


            var result = await context.SaveChangesAsync(cancellationToken) >= 1;

            if (result != true)
                return Results<Unit>.Failure("Failure to update the activity", 400);

            return Results<Unit>.Success(Unit.Value);
        }
    }
}