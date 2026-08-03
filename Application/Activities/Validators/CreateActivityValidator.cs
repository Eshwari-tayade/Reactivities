using System;
using System.Security.Cryptography.X509Certificates;
using Application.Activities.Command;
using FluentValidation;

namespace Application.Activities.Validators;

public class CreateActivityValidators : AbstractValidator<CreateActivity.Command>
{
    public CreateActivityValidators()
    {
        RuleFor(x => x.ActivityDto.Title)
        .NotEmpty().WithMessage("Title is required man.")
        .MaximumLength(100).WithMessage("Title Length must be upto 100.");

        RuleFor(x => x.ActivityDto.Description)
        .NotEmpty().WithMessage("Description is required man.");

        RuleFor(x => x.ActivityDto.Date)
        .NotEmpty().WithMessage("Date is required man.")
        .GreaterThan(DateTime.UtcNow).WithMessage("Should be greater than today.");

        RuleFor(x => x.ActivityDto.Category)
        .NotEmpty().WithMessage("Category is required man.");

        RuleFor(x => x.ActivityDto.City)
        .NotEmpty().WithMessage("City is required man.");

        RuleFor(x => x.ActivityDto.Venue)
        .NotEmpty().WithMessage("Venue is required man.");

        RuleFor(x => x.ActivityDto.Latitude)
        .NotEmpty().WithMessage("Latitude is required man.")
        .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.ActivityDto.Longitude)
        .NotEmpty().WithMessage("Longitude is required man.")
        .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
    }
}