using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Allocations;

public class AllocationService : IAllocationService
{
    private readonly IAllocationRepository _allocationRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AllocationService(
        IAllocationRepository allocationRepository,
        IEmployeeRepository employeeRepository,
        IProjectRepository projectRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _allocationRepository = allocationRepository;
        _employeeRepository = employeeRepository;
        _projectRepository = projectRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AllocationResult> CreateAllocationAsync(
        CreateAllocationRequest request, int requestingManagerId)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);
        if (employee == null)
            throw new NotFoundException("Employee", request.EmployeeId);

        if (!employee.IsActive)
            throw new BusinessRuleException("Cannot allocate a deactivated employee.");

        var project = await _projectRepository.GetByIdAsync(request.ProjectId);
        if (project == null)
            throw new NotFoundException("Project", request.ProjectId);

        if (project.Status == ProjectStatus.Completed)
            throw new BusinessRuleException("Cannot allocate to a completed project.");

        // Managers can only allocate to their own projects
        if (requestingManagerId > 0 && project.ManagerId != requestingManagerId)
            throw new UnauthorizedAccessException("You can only allocate resources to your own projects.");

        if (request.ToDate <= request.FromDate)
            throw new BusinessRuleException("End date must be after start date.");

        if (request.UtilisationPercent is < 1 or > 100)
            throw new BusinessRuleException("Utilisation must be between 1% and 100%.");

        var currentTotal = await _allocationRepository.GetTotalUtilisationInRangeAsync(
            request.EmployeeId, request.FromDate, request.ToDate);

        if (currentTotal + request.UtilisationPercent > 100)
            throw new AllocationConflictException(currentTotal, request.UtilisationPercent);

        var now = _dateTimeProvider.UtcNow;

        var allocation = new Allocation
        {
            EmployeeId = request.EmployeeId,
            ProjectId = request.ProjectId,
            UtilisationPercent = request.UtilisationPercent,
            FromDate = request.FromDate,
            ToDate = request.ToDate,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _allocationRepository.AddAsync(allocation);

        // Update employee status to Allocated
        employee.Status = EmployeeStatus.Allocated;
        employee.UpdatedAt = now;
        await _employeeRepository.UpdateAsync(employee);

        // Both repos share the same DbContext, one save commits everything
        await _allocationRepository.SaveChangesAsync();

        return new AllocationResult(allocation.Id, employee.FullName, project.Name,
            request.UtilisationPercent, request.FromDate, request.ToDate);
    }

    public async Task EndAllocationAsync(int allocationId, int requestingManagerId)
    {
        var allocation = await _allocationRepository.GetByIdAsync(allocationId);
        if (allocation == null)
            throw new NotFoundException("Allocation", allocationId);

        if (!allocation.IsActive)
            throw new BusinessRuleException("This allocation is already ended.");

        // Managers can only end allocations for their own projects
        if (requestingManagerId > 0)
        {
            var project = await _projectRepository.GetByIdAsync(allocation.ProjectId);
            if (project != null && project.ManagerId != requestingManagerId)
                throw new UnauthorizedAccessException("You can only end allocations for your own projects.");
        }

        var now = _dateTimeProvider.UtcNow;

        allocation.IsActive = false;
        allocation.UpdatedAt = now;
        await _allocationRepository.UpdateAsync(allocation);
        await _allocationRepository.SaveChangesAsync();

        // Revert employee to Bench if they have no more active allocations
        var hasMore = await _allocationRepository.HasActiveAllocationsAsync(allocation.EmployeeId);
        if (!hasMore)
        {
            var employee = await _employeeRepository.GetByIdAsync(allocation.EmployeeId);
            if (employee != null && employee.IsActive)
            {
                employee.Status = EmployeeStatus.Bench;
                employee.UpdatedAt = now;
                await _employeeRepository.UpdateAsync(employee);
                await _employeeRepository.SaveChangesAsync();
            }
        }
    }

    public async Task<IEnumerable<AllocationSummary>> GetAllAllocationsAsync()
    {
        var allocations = await _allocationRepository.GetAllActiveAsync();
        return allocations.Select(ToSummary).OrderBy(a => a.EmployeeName);
    }

    public async Task<IEnumerable<AllocationSummary>> GetProjectAllocationsAsync(int projectId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new NotFoundException("Project", projectId);

        var allocations = await _allocationRepository.GetActiveByProjectIdAsync(projectId);
        return allocations.Select(ToSummary).OrderBy(a => a.EmployeeName);
    }

    public async Task<IEnumerable<AllocationSummary>> GetEmployeeAllocationsAsync(int employeeId)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        if (employee == null)
            throw new NotFoundException("Employee", employeeId);

        var allocations = await _allocationRepository.GetActiveByEmployeeIdAsync(employeeId);
        return allocations.Select(ToSummary).OrderBy(a => a.FromDate);
    }

    private static AllocationSummary ToSummary(Allocation a) =>
        new(a.Id, a.ProjectId, a.Employee?.FullName ?? "—", a.Project?.Name ?? "—",
            a.UtilisationPercent, a.FromDate, a.ToDate);
}
