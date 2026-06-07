using System;
using System.Collections.Generic;
using GLMS_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS_Backend.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Contract> Contracts => Set<Contract>();

    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    


    
}
