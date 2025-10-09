using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Domain.Entities;
using System.Security.Claims;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TaskItemController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TaskItemController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst("userId")?.Value ?? "0");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetCurrentUserId();
        var tasks = await _unitOfWork.TaskItems.GetByUserIdAsync(userId);
        return Ok(_mapper.Map<IEnumerable<TaskItemDto>>(tasks));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetCurrentUserId();
        var task = await _unitOfWork.TaskItems.GetByIdAsync(id);
        if (task == null || task.UserId != userId) return NotFound();

        return Ok(_mapper.Map<TaskItemDto>(task));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskItemDto dto)
    {
        var userId = GetCurrentUserId();
        var task = _mapper.Map<TaskItem>(dto);
        task.UserId = userId;

        await _unitOfWork.TaskItems.AddAsync(task);
        await _unitOfWork.CompleteAsync();

        return Ok(_mapper.Map<TaskItemDto>(task));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskItemDto dto)
    {
        var userId = GetCurrentUserId();
        var task = await _unitOfWork.TaskItems.GetByIdAsync(id);

        if (task == null || task.UserId != userId) return NotFound();

        _mapper.Map(dto, task);
        _unitOfWork.TaskItems.Update(task);
        await _unitOfWork.CompleteAsync();

        return Ok(_mapper.Map<TaskItemDto>(task));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var task = await _unitOfWork.TaskItems.GetByIdAsync(id);

        if (task == null || task.UserId != userId) return NotFound();

        _unitOfWork.TaskItems.Delete(task);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFiltered([FromQuery] TaskQueryParameters query)
    {
        var userId = GetCurrentUserId();
        var result = await _unitOfWork.TaskItems.GetFilteredTasksAsync(userId, query);

        var mapped = _mapper.Map<IEnumerable<TaskItemDto>>(result.Items);

        return Ok(new
        {
            Data = mapped,
            result.TotalCount,
            result.Page,
            result.PageSize
        });
    }

}
