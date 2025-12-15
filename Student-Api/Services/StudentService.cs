using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.Identity.Client;
using Student_Api.Models.Entity;

namespace Student_Api.Services
{
    public class StudentService
    {
        private readonly StudentDbContext _studentDbContext;
        public StudentService(StudentDbContext studentDbContext)
        {
            _studentDbContext = studentDbContext;
        }
        public async Task<List<Student>> GetsAsNoTracking()
        //get async list of students without tracking
        {

            return await this._studentDbContext.Students.AsNoTracking().ToListAsync();

        }
        public async Task<Student> GetByIdAsNoTracking(Guid Id)
        {
            return await this._studentDbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == Id);
        }
    }
}
