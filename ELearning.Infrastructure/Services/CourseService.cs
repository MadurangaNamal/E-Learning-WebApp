using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;
using ELearning.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Service implementation for managing courses
/// </summary>
public class CourseService : GenericService<Course, CourseDto, int>, ICourseService
{
    public CourseService(IUnitOfWork uow, IMapper mapper)
        : base(uow, mapper)
    {
    }

    protected override IRepository<Course, int> Repository => Uow.Courses;

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto, string instructorEmail, CancellationToken ct = default)
    {
        var instructor = await Uow.Users.GetQueryable()
            .AsNoTracking()
            .Where(u => u.IsActive && u.Email.Equals(instructorEmail))
            .Select(u => new
            {
                u.Id,
                u.Role
            }).FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Instructor account not found.");

        if (instructor.Role is not (UserRole.Instructor or UserRole.Admin))
            throw new UnauthorizedAccessException("Only instructors can create courses.");

        return await AddCoreAsync(dto, c =>
        {
            c.InstructorId = instructor.Id;
            c.Status = CourseStatus.Draft;
        }, ct);
    }

    public async Task<IReadOnlyList<CourseDto>> GetPublishedCoursesAsync(CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<CourseDto>(Query
            .Where(c => c.Status == CourseStatus.Published)
            .OrderBy(c => c.Title))
            .ToListAsync(ct);
    }

    public async Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto, CancellationToken ct = default)
    {
        return await base.UpdateAsync(id, dto, ct);
    }

    public async Task<CourseDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<CourseDetailDto>(Query
            .Where(c => c.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task SetStatusAsync(int courseId, CourseStatus status, CancellationToken ct = default)
    {
        var course = await Repository.GetByIdAsync(courseId, ct)
            ?? throw new KeyNotFoundException($"Course {courseId} not found.");

        course.Status = status;
        await Repository.UpdateAsync(course, ct);
        await Uow.SaveChangesAsync(ct);
    }
}
