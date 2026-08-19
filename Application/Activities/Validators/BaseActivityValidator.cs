using System;
using System.Security.Cryptography.X509Certificates;
using Application.Activities.Command;
using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

public class BaseActivityValidator<T, TDto> : AbstractValidator<T> where T : class where TDto : BaseActivityDto
{
    public BaseActivityValidator(Func<T, TDto> selector)
    {
        Console.WriteLine("Entered BaseActivityValidator");
        RuleFor(x => selector(x).Title)
        .NotEmpty().WithMessage("Title is required man.")
        .MaximumLength(100).WithMessage("Title Length must be upto 100.");

        RuleFor(x => selector(x).Description)
        .NotEmpty().WithMessage("Description is required man.");

        RuleFor(x => selector(x).Date)
        .NotEmpty().WithMessage("Date is required man.")
        .GreaterThan(DateTime.UtcNow).WithMessage("Should be greater than today.");

        RuleFor(x => selector(x).Category)
        .NotEmpty().WithMessage("Category is required man.");

        RuleFor(x => selector(x).City)
        .NotEmpty().WithMessage("City is required man.");

        RuleFor(x => selector(x).Venue)
        .NotEmpty().WithMessage("Venue is required man.");

        RuleFor(x => selector(x).Latitude)
        .NotEmpty().WithMessage("Latitude is required man.")
        .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => selector(x).Longitude)
        .NotEmpty().WithMessage("Longitude is required man.")
        .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
    }
}