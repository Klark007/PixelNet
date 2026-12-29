using Microsoft.EntityFrameworkCore;
using PixelNet.Shared;

class PixelDB : DbContext
{
    public PixelDB(DbContextOptions<PixelDB> options)
        : base(options) { }

    public DbSet<ImageData> Images => Set<ImageData>();
}