using System;
using System.Data.Common;
using Application.Core;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Activities.Queries;

public class GetActivitiy
{
    public class Query : IRequest<Results<Activity>>
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDBContextClass context) : IRequestHandler<Query, Results<Activity>>
    {
        public async Task<Results<Activity>> Handle(Query request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([request.Id], cancellationToken);

            if (activity == null)
                return Results<Activity>.Failure("Activity not found.", 404);
            else
                return Results<Activity>.Success(activity);
        }
    }
}