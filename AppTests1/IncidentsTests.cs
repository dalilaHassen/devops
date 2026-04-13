using Microsoft.EntityFrameworkCore;
using System;

using System.Collections.Generic;
using System.Text;
using WebApplication1.Models;

namespace AppTests1
{
    public class IncidentsTests
    {
        private IncidentsDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<IncidentsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
            return new IncidentsDbContext(options);
        } 
    }
}
