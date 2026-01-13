using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Application.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DsiTelefonRehberiDDD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    //  Herkes erişebilir
    [HttpGet]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        return Ok(await _employeeService.GetAllAsync());
    }

    //  Herkes erişebilir
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> Get(int id)
    {
        return Ok(await _employeeService.GetByIdAsync(id));
    }

    //  Sadece Admin ekleyebilir
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeDto dto)
    {
        var result = await _employeeService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    //  Admin ve Asistan güncelleyebilir
    [Authorize(Roles = "Admin,Asistan")]
    [HttpPut("{id}")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, [FromBody] EmployeeDto dto)
    {
        return Ok(await _employeeService.UpdateAsync(id, dto));
    }

    //  Sadece Admin silebilir
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _employeeService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    //  Herkes sorgulayabilir
    [HttpGet("by-name/{name}")]
    public async Task<ActionResult<List<EmployeeDto>>> GetByName(string name)
    {
        return Ok(await _employeeService.GetByNameAsync(name));
    }

    [HttpGet("by-surname/{surname}")]
    public async Task<ActionResult<List<EmployeeDto>>> GetBySurname(string surname)
    {
        return Ok(await _employeeService.GetBySurnameAsync(surname));
    }

    [HttpGet("by-email/{email}")]
    public async Task<ActionResult<List<EmployeeDto>>> GetByEmail(string email)
    {
        return Ok(await _employeeService.GetByEmailAsync(email));
    }

    [HttpGet("by-phone/{phoneNumber}")]
    public async Task<ActionResult<List<EmployeeDto>>> GetByPhone(string phoneNumber)
    {
        return Ok(await _employeeService.GetByPhoneAsync(phoneNumber));
    }

    [HttpGet("by-department/{departmentId}")]
    public async Task<ActionResult<List<EmployeeDto>>> GetByDepartment(int departmentId)
    {
        return Ok(await _employeeService.GetByDepartmentIdAsync(departmentId));
    }

    //  Basit dinamik arama (herkes erişebilir)
    [HttpGet("search")]
    public async Task<ActionResult<List<EmployeeDto>>> Search([FromQuery] string propertyName, [FromQuery] string value)
    {
        try
        {
            var result = await _employeeService.SearchDynamicSafeAsync(propertyName, value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    //  Gelişmiş filtreli arama (herkes erişebilir)
    [HttpPost("search")]
    public async Task<ActionResult<List<EmployeeDto>>> Search([FromBody] FGetEntityExpression filter)
    {
        try
        {
            var result = await _employeeService.SearchDynamicAsync(filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
