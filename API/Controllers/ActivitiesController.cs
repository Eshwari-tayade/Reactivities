using System;
using System.Diagnostics;
using Application.Activities.Command;
using Application.Activities.Queries;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class ActivitiesController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<Domain.Activity>>> GetActivities()
    {
        //return await context.Activities.ToListAsync();
        return await Mediator.Send(new GetActivitiesList.Query());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Domain.Activity>> GetActivity(string id)
    {
        // var activity = await context.Activities.FindAsync(id);

        // if (activity == null)
        //     return NotFound();

        // return Ok(activity);

        return await Mediator.Send(new GetActivitiy.Query { Id = id });

    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Domain.Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command { Activity = activity });
    }

    [HttpPut]
    public async Task<ActionResult> EditActivity(Domain.Activity activity)
    {
        await Mediator.Send(new EditActivity.Command { activity = activity });

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActivity(string id)
    {
        await Mediator.Send(new DeleteActivity.Command { Id = id });
        return Ok();
    }
}
