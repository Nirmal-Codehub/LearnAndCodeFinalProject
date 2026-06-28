using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Employees;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IUserRepository userRepository,
        IAllocationRepository allocationRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _employeeRepository = employeeRepository;
        _userRepository = userRepository;
        _allocationRepository = allocationRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<EmployeeSummary> CreateEmployeeAsync(CreateEmployeeRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);

        if (user == null)
            throw new NotFoundException("User", request.UserId);

        var existing = await _employeeRepository.GetByUserIdAsync(request.UserId);
        if (existing != null)
            throw new BusinessRuleException($"User '{user.Username}' already has an employee profile.");

        var now = _dateTimeProvider.UtcNow;

        var employee = new Employee
        {
            UserId = request.UserId,
            FullName = user.FullName,
            Department = request.Department,
            Status = EmployeeStatus.Bench,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _employeeRepository.AddAsync(employee);
        await _employeeRepository.SaveChangesAsync();

        return new EmployeeSummary(employee.Id, employee.FullName, employee.Department,
            employee.Status.ToString(), user.Role.ToString(), null, null, 0);
    }

    public async Task<IEnumerable<EmployeeSummary>> GetAllEmployeesAsync(
        EmployeeStatus? status = null, string? department = null)
    {
        var employees = await _employeeRepository.GetFilteredAsync(status, department, managerId: null);
        var utilisationMap = await BuildUtilisationMapAsync();

        return employees
            .OrderBy(e => e.FullName)
            .Select(e => new EmployeeSummary(
                e.Id,
                e.FullName,
                e.Department,
                e.Status.ToString(),
                e.User.Role.ToString(),
                e.ManagerId,
                e.Manager?.FullName,
                utilisationMap.GetValueOrDefault(e.Id, 0)
            ));
    }

    public async Task<IEnumerable<EmployeeSummary>> GetTeamByManagerIdAsync(int managerId)
    {
        var employees = await _employeeRepository.GetByManagerIdAsync(managerId);
        var utilisationMap = await BuildUtilisationMapAsync();

        return employees
            .OrderBy(e => e.FullName)
            .Select(e => new EmployeeSummary(
                e.Id,
                e.FullName,
                e.Department,
                e.Status.ToString(),
                e.User.Role.ToString(),
                e.ManagerId,
                e.Manager?.FullName,
                utilisationMap.GetValueOrDefault(e.Id, 0)
            ));
    }

    public async Task<EmployeeSummary?> GetByUserIdAsync(int userId)
    {
        var employee = await _employeeRepository.GetByUserIdAsync(userId);
        if (employee == null) return null;

        var activeAllocs = await _allocationRepository.GetAllActiveAsync();
        var util = activeAllocs.Where(a => a.EmployeeId == employee.Id).Sum(a => a.UtilisationPercent);

        return new EmployeeSummary(employee.Id, employee.FullName, employee.Department,
            employee.Status.ToString(), employee.User.Role.ToString(), employee.ManagerId, null, util);
    }

    private async Task<Dictionary<int, decimal>> BuildUtilisationMapAsync()
    {
        var activeAllocs = await _allocationRepository.GetAllActiveAsync();
        return activeAllocs
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => (decimal)g.Sum(a => a.UtilisationPercent));
    }

    public async Task<EmployeeDetail> GetEmployeeDetailAsync(int id)
    {
        var employee = await _employeeRepository.GetWithDetailsAsync(id);

        if (employee == null)
            throw new NotFoundException("Employee", id);

        var skills = employee.Skills.Select(s => new SkillInfo(
            s.Skill.Name,
            s.Skill.Category.ToString(),
            s.ProficiencyLevel.ToString()
        ));

        var activeAllocations = employee.Allocations
            .Where(a => a.IsActive)
            .Select(a => new AllocationInfo(
                a.Id,
                a.Project.Name,
                a.UtilisationPercent,
                a.FromDate,
                a.ToDate
            ));

        return new EmployeeDetail(
            employee.Id,
            employee.FullName,
            employee.Department,
            employee.Status.ToString(),
            employee.User.Role.ToString(),
            employee.ManagerId,
            employee.Manager?.FullName,
            skills,
            activeAllocations,
            []
        );
    }

    public async Task UpdateEmployeeAsync(int id, UpdateEmployeeRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null)
            throw new NotFoundException("Employee", id);

        if (!string.IsNullOrWhiteSpace(request.FullName))
            employee.FullName = request.FullName;

        if (!string.IsNullOrWhiteSpace(request.Department))
            employee.Department = request.Department;

        employee.UpdatedAt = _dateTimeProvider.UtcNow;

        await _employeeRepository.UpdateAsync(employee);
        await _employeeRepository.SaveChangesAsync();
    }

    public async Task DeactivateEmployeeAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null)
            throw new NotFoundException("Employee", id);

        if (!employee.IsActive)
            throw new BusinessRuleException("This employee is already deactivated.");

        employee.IsActive = false;
        employee.UpdatedAt = _dateTimeProvider.UtcNow;

        await _employeeRepository.UpdateAsync(employee);
        await _employeeRepository.SaveChangesAsync();
    }

    public async Task AssignManagerAsync(int employeeId, int managerUserId)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);

        if (employee == null)
            throw new NotFoundException("Employee", employeeId);

        var manager = await _userRepository.GetByIdAsync(managerUserId);

        if (manager == null)
            throw new NotFoundException("User", managerUserId);

        if (manager.Role != UserRole.Manager && manager.Role != UserRole.Admin)
            throw new BusinessRuleException($"User '{manager.Username}' does not have a Manager or Admin role.");

        employee.ManagerId = managerUserId;
        employee.UpdatedAt = _dateTimeProvider.UtcNow;

        await _employeeRepository.UpdateAsync(employee);
        await _employeeRepository.SaveChangesAsync();
    }
}
