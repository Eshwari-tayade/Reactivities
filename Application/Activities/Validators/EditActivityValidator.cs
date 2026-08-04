using System;
using System.Security.Cryptography.X509Certificates;
using Application.Activities.Command;
using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

public class EditActivityValidators : BaseActivityValidator<EditActivity.Command, EditActivityDto>
{
    public EditActivityValidators() : base(x => x.ActivityDto)
    {
        RuleFor(x => x.ActivityDto.Id)
                .NotEmpty().WithMessage("ID is required.");
    }
}