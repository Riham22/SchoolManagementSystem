using MediatR;
using SchoolManagementSystem.Application.Features.Attendances.Commands;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Features.Attendance.Commands
{
    public class MarkAttendanceCommandHandler : IRequestHandler<MarkAttendanceCommand, Result<AttendanceDto>>
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IClassRepository _classRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherRepository _teacherRepository;

        public MarkAttendanceCommandHandler(
            IAttendanceRepository attendanceRepository,
            IClassRepository classRepository,
            IStudentRepository studentRepository,
            ITeacherRepository teacherRepository)
        {
            _attendanceRepository = attendanceRepository;
            _classRepository = classRepository;
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository;
        }

        public async Task<Result<AttendanceDto>> Handle(MarkAttendanceCommand request, CancellationToken cancellationToken)
        {

            var classEntity = await _classRepository.GetByIdAsync(request.ClassId, cancellationToken);
            if (classEntity == null)
            {
                return Result<AttendanceDto>.Failure("Class not found.");
            }


            var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
            if (student == null)
            {
                return Result<AttendanceDto>.Failure("Student not found.");
            }

            // Validate student is enrolled in the class
            var isEnrolled = await _classRepository.IsStudentEnrolledAsync(request.StudentId, request.ClassId, cancellationToken);
            if (!isEnrolled)
            {
                return Result<AttendanceDto>.Failure("Student is not enrolled in this class.");
            }


            var teacher = await _teacherRepository.GetByIdAsync(request.MarkedByTeacherId, cancellationToken);
            if (teacher == null)
            {
                return Result<AttendanceDto>.Failure("Teacher not found.");
            }


            var existingAttendance = await _attendanceRepository.GetByStudentAndDateAsync(
                request.StudentId, request.ClassId, request.Date, cancellationToken);

            Domain.Entities.Attendance attendance;

            if (existingAttendance != null)
            {

                existingAttendance.Status = request.Status;
                existingAttendance.MarkedByTeacherId = request.MarkedByTeacherId;
                existingAttendance.UpdatedDate = DateTime.UtcNow;
                attendance = existingAttendance;
                await _attendanceRepository.UpdateAsync(attendance, cancellationToken);
            }
            else
            {

                attendance = new Domain.Entities.Attendance
                {
                    ClassId = request.ClassId,
                    StudentId = request.StudentId,
                    Date = request.Date,
                    Status = request.Status,
                    MarkedByTeacherId = request.MarkedByTeacherId
                };
                await _attendanceRepository.AddAsync(attendance, cancellationToken);
            }


            var attendanceDto = new AttendanceDto(
                attendance.Id,
                attendance.ClassId,
                classEntity.Name,
                attendance.StudentId,
                student.User.Name,
                attendance.Date,
                attendance.Status,
                attendance.MarkedByTeacherId,
                teacher.User.Name,
                attendance.CreatedDate
            );

            return Result<AttendanceDto>.Success(attendanceDto);
        }
    }
}