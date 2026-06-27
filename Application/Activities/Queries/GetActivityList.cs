using System;
using Domain;
using Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Activities.Queries;

public class GetActivitiesList
{
    public class Query : IRequest<List<Activity>> { }
    public class Handler(AppDBContextClass context, ILogger<GetActivitiesList> logger) : IRequestHandler<Query, List<Activity>>
    {
        public async Task<List<Activity>> Handle(Query request, CancellationToken cancellationToken)
        {

            // try
            // {
            //     for (int i = 0; i < 10; i++)
            //     {
            //         cancellationToken.ThrowIfCancellationRequested();
            //         await Task.Delay(1000);
            //         logger.LogInformation($"Task {i} is completed.");
            //     }
            // }
            // catch
            // {
            //     logger.LogInformation($"Task is not completed.");
            // }
            return await context.Activities.ToListAsync(cancellationToken);
        }
    }
}