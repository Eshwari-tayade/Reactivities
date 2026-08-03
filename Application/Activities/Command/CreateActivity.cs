using System;
using System.Formats.Asn1;
using Application.Activities.DTOs;
using Application.Core;
using AutoMapper;
using Domain;
using FluentValidation;
using MediatR;
using Persistence;

namespace Application.Activities.Command;

public class CreateActivity
{
    public class Command : IRequest<Results<string>>
    {
        public required CreateActivityDto ActivityDto { get; set; }

    }

    public class Handler(AppDBContextClass context, IMapper mapper, IValidator<Command> validator) : IRequestHandler<Command, Results<string>>
    {
        public async Task<Results<string>> Handle(Command command, CancellationToken cancellationToken)
        {
            var activity = mapper.Map<Activity>(command.ActivityDto);

            context.Activities.Add(activity);
            var result = await context.SaveChangesAsync(cancellationToken) >= 1;

            if (result != true)
                return Results<string>.Failure("Failure to Add the Activity", 400);

            return Results<string>.Success(activity.Id);
        }
    }
}