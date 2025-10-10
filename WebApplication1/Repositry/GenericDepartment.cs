using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.GenericRepo;
using WebApplication1.Models;

namespace WebApplication1.Repositry
{
    public class GenericDepartment : GenericRepository<Department>
    {
        public GenericDepartment(MVCLabs_CenterContext context) : base(context) { }

    }
}
