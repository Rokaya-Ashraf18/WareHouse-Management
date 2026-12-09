using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Context
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // استبدل الـ Connection String بالـ Provider والـ Connection الخاص بمشروعك
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FinalProject;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
