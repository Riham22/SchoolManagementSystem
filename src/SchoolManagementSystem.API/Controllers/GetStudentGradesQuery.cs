using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.API.Controllers
{
    internal class GetStudentGradesQuery : IRequest<Result<object>>
    {
        public int StudentId { get; set; }
        public int? ClassId { get; set; }
    }
}