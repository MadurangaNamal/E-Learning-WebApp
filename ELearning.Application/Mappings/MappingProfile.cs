using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Domain.Entities;
using ELearning.Domain.Enums;

namespace ELearning.Application.Mappings;

/// <summary>
/// AutoMapper profile for entity to DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<CreateUserDto, User>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // Course mappings
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor != null ? $"{src.Instructor.FirstName} {src.Instructor.LastName}" : ""))
            .ForMember(dest => dest.LessonCount, opt => opt.MapFrom(src => src.Lessons.Count(l => !l.IsDeleted)))
            .ForMember(dest => dest.EnrollmentCount, opt => opt.MapFrom(src => src.Enrollments.Count(e => !e.IsDeleted && e.Status == EnrollmentStatus.Active)))
            .ReverseMap();

        CreateMap<CreateCourseDto, Course>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<Course, CourseDetailDto>()
            .IncludeBase<Course, CourseDto>()
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons.Where(l => !l.IsDeleted)));

        // Lesson mappings
        CreateMap<Lesson, LessonDto>().ReverseMap();
        CreateMap<CreateLessonDto, Lesson>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // Enrollment mappings
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? $"{src.Student.FirstName} {src.Student.LastName}" : ""))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : ""))
            .ReverseMap();

        CreateMap<CreateEnrollmentDto, Enrollment>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<Enrollment, EnrollmentDetailDto>()
            .IncludeBase<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Course!.Lessons.Where(l => !l.IsDeleted).Select(l => new LessonWithProgressDto
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                VideoUrl = l.VideoUrl,
                CourseId = l.CourseId,
                OrderIndex = l.OrderIndex,
                DurationMinutes = l.DurationMinutes,
                IsCompleted = l.StudentProgress.Any(p => p.EnrollmentId == src.Id && p.IsCompleted),
                ViewCount = l.StudentProgress.Where(p => p.EnrollmentId == src.Id).Select(p => p.ViewCount).FirstOrDefault()
            })))
            .ForMember(dest => dest.CompletedLessonCount, opt => opt.MapFrom(src => src.LessonProgress.Count(lp => lp.IsCompleted)))
            .ForMember(dest => dest.TotalLessonCount, opt => opt.MapFrom(src => src.Course!.Lessons.Count(l => !l.IsDeleted)))
            .ForMember(dest => dest.ProgressPercentage, opt => opt.MapFrom(src =>
                src.Course!.Lessons.Count(l => !l.IsDeleted) > 0
                    ? (int)((double)src.LessonProgress.Count(lp => lp.IsCompleted) / src.Course.Lessons.Count(l => !l.IsDeleted) * 100)
                    : 0));
    }
}
