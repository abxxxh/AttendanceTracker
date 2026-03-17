using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceTracker.Infrastructure.DbContext
{
    public class AttendanceTrackerDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public AttendanceTrackerDbContext(DbContextOptions<AttendanceTrackerDbContext> options):base(options)
        {
            
        }
    }
}
