using System;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class AppDBContextClass(DbContextOptions Options) : DbContext(Options)
{
    public required DbSet<Activity> Activities { get; set; }
}
