using BackgroundWorkersSamle.Entities;
using Microsoft.EntityFrameworkCore;

namespace BackgroundWorkersSamle.Data;

internal class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();
}