using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;
using ELearning.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Represents the service responsible for managing course enrollments. 
/// </summary>
public class EnrollmentService : GenericService<Enrollment, EnrollmentDto, int>, IEnrollmentService
{
    public EnrollmentService(IUnitOfWork uow, IMapper mapper)
        : base(uow, mapper)
    {
    }

    protected override IRepository<Enrollment, int> Repository => Uow.Enrollments;

    public async Task<EnrollmentDto> EnrollAsync(int courseId, string studentEmail, CancellationToken ct = default)
    {
        var studentId = await Uow.Users.GetQueryable()
            .AsNoTracking()
            .Where(u => u.Email.ToLower().Equals(studentEmail.ToLower()) && u.IsActive)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Your user account could not be found.");

        var course = await Uow.Courses.GetQueryable()
            .AsNoTracking()
            .Where(c => c.Id == courseId)
            .Select(c => new
            {
                c.Status,
                c.MaxStudents,
                ActiveCount = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Active)
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException("Course not found.");

        if (course.Status != CourseStatus.Published)
            throw new InvalidOperationException("This course is not open for enrollment.");

        if (course.MaxStudents.HasValue && course.ActiveCount >= course.MaxStudents.Value)
            throw new InvalidOperationException("This course is full.");

        var alreadyEnrolled = await Query.AnyAsync(e =>
            e.CourseId == courseId && e.StudentId == studentId && e.Status != EnrollmentStatus.Dropped, ct);

        if (alreadyEnrolled)
            throw new InvalidOperationException("You are already enrolled in this course.");

        return await AddCoreAsync(new CreateEnrollmentDto { CourseId = courseId },
            e => e.StudentId = studentId, ct);
    }

    public async Task<EnrollmentDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<EnrollmentDetailDto>(Query.Where(e => e.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlySet<int>> GetEnrolledCourseIdsAsync(string studentEmail, CancellationToken ct = default)
    {
        var ids = await Query
            .Where(e => e.Student!.Email == studentEmail && e.Status != EnrollmentStatus.Dropped)
            .Select(e => e.CourseId)
            .ToListAsync(ct);

        return ids.ToHashSet();
    }

    public async Task<IReadOnlyList<EnrollmentDto>> GetForStudentAsync(string studentEmail, CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<EnrollmentDto>(
            Query.Where(e => e.Student!.Email.ToLower().Equals(studentEmail.ToLower()))
            .OrderByDescending(e => e.EnrolledAt))
            .ToListAsync(ct);
    }
}
