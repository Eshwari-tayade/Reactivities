using System;
using System.Security.Cryptography.X509Certificates;
using Application.Activities.Command;
using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

public class CreateActivityValidators : BaseActivityValidator<CreateActivity.Command, CreateActivityDto>
{
    public CreateActivityValidators() : base(x => x.ActivityDto)
    {
        Console.WriteLine("Entered CreateActivityValidators");
    }
}