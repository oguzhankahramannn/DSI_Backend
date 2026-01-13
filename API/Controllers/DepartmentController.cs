using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Application.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DsiTelefonRehberiDDD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    //  Herkes erişebilir
    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll()
    {
        return Ok(await _departmentService.GetAllAsync());
    }

    //  Herkes erişebilir
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> Get(int id)
    {
        return Ok(await _departmentService.GetByIdAsync(id));
    }

    //  Herkes erişebilir
    [HttpGet("by-name/{name}")]
    public async Task<ActionResult<List<DepartmentDto>>> GetByName(string name)
    {
        var result = await _departmentService.GetByNameAsync(name);
        if (result == null || result.Count == 0)
            return NotFound($"'{name}' içeren bir departman bulunamadı.");
        return Ok(result);
    }

    //  Sadece Admin yeni departman ekleyebilir
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> Create([FromBody] DepartmentDto dto)
    {
        var result = await _departmentService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    //  Admin veya Asistan güncelleyebilir
    [Authorize(Roles = "Admin,Asistan")]
    [HttpPut("{id}")]
    public async Task<ActionResult<DepartmentDto>> Update(int id, [FromBody] DepartmentDto dto)
    {
        return Ok(await _departmentService.UpdateAsync(id, dto));
    }

    //  Sadece Admin silebilir
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _departmentService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    //  Basit dinamik arama (herkes erişebilir)
    [HttpGet("search")]
    public async Task<ActionResult<List<DepartmentDto>>> Search([FromQuery] string propertyName, [FromQuery] string value)
    {
        try
        {
            var result = await _departmentService.SearchDynamicSafeAsync(propertyName, value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    //  Gelişmiş dinamik arama (herkes erişebilir)
    [HttpPost("search")]
    public async Task<ActionResult<List<DepartmentDto>>> Search([FromBody] FGetEntityExpression filter)
    {
        try
        {
            var result = await _departmentService.SearchDynamicAsync(filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
