using apbd09.Data;
using apbd09.DTOs;
using apbd09.Exceptions;
using apbd09.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd09.Services;

public class SubmissionService : ISubmissionService
{
    private readonly UniversityTasksDbContext _context;
    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }
    
    public async Task PostSubmissionAsync(CreateSubmissionDto submission)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == submission.StudentId);
        if (student is null)
        {
            throw new NotFoundException($"Student with id {submission.StudentId} not found");
        }
        if (!student.IsActive)
        {
            throw new BadRequestException("Student is not active");
        }
        var assignment = await _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == submission.AssignmentId);
        if (assignment is null)
        {
            throw new NotFoundException($"Assignment with id {submission.AssignmentId} not found");
        }
        if (!assignment.IsPublished)
        {
            throw new BadRequestException("Assignment is not published");
        }
        var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == submission.StudentId && e.CourseId == assignment.CourseId);
        if (enrollment is null)
        {
            throw new BadRequestException("Student is not enrolled in the course");
        }
        if (enrollment.Status != "Active" && enrollment.Status != "Completed")
        {
            throw new BadRequestException("Enrollment is not active or completed");
        }

        var sub = await _context.Submissions.FirstOrDefaultAsync(s => s.StudentId == submission.StudentId && s.AssignmentId == submission.AssignmentId);
        if (sub is not null)
        {
            throw new ConflictException("Submission already exists");
        }
        
        if (string.IsNullOrWhiteSpace(submission.RepositoryUrl) || !submission.RepositoryUrl.StartsWith("https://"))
            throw new BadRequestException("RepositoryUrl cannot be blank and must start with https://");

        var newSubmission = new Submission
        {
            AssignmentId = submission.AssignmentId,
            StudentId = submission.StudentId,
            RepositoryUrl = submission.RepositoryUrl,
            SubmittedAt = DateTime.UtcNow,
            Status = assignment.DueDate > DateTime.UtcNow ? "Submitted" : "Late"
        };
        _context.Submissions.Add(newSubmission);
        await _context.SaveChangesAsync();
    }

    public async Task GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);
        
        if (submission is null)
        {
            throw new NotFoundException($"Submission with id {idSubmission} not found");
        }

        if (submission.Assignment.MaxPoints < dto.Score)
        {
            throw new BadRequestException($"Score cannot be higher than {submission.Assignment.MaxPoints}");
        }

        if (dto.Score < 0)
        {
            throw new BadRequestException("Score cannot be negative");
        }
        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSubmissionAsync(int idSubmission)
    {
        var submission = await _context.Submissions.FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);
        if (submission is null)
        {
            throw new NotFoundException($"Submission with id {idSubmission} not found");
        }
        if (submission.Score is not null)
        {
            throw new BadRequestException("Cannot delete graded submission");
        }
        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
    }
}