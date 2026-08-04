using System;

namespace Application.Activities.DTOs;

public class BaseActivityDto
{
    //[Required]//Annotation
    public string Title { get; set; } = "";
    //[Required]
    public string Description { get; set; } = "";
    //[Required]
    public string Category { get; set; } = "";
    //[Required]
    public DateTime Date { get; set; }

    //Location Prop
    //[Required]
    public string City { get; set; } = "";
    // [Required]
    public string Venue { get; set; } = "";
    //[Required]
    public double Latitude { get; set; } = 0;
    //[Required]
    public double Longitude { get; set; } = 0;
}