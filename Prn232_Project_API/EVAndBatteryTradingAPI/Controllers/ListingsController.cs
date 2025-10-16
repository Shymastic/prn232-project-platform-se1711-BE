using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EVAndBatteryTradingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _service;

    public ListingsController(IListingService service)
    {
        _service = service;
    }

    // GET: api/listings/search?keyword=...&page=1&pageSize=12&sortBy=price&sortDir=asc
    [HttpGet("search")]
    [ProducesResponseType(typeof(PagedResult<ListingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] ListingSearchRequest req)
    {
        var result = await _service.SearchAsync(req);
        return Ok(result);
    }

    // GET: api/listings/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ListingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var dto = await _service.GetByIdAsync(id);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    // POST: api/listings
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ListingCreateRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var memberId = GetMemberIdFromClaims();
        var newId = await _service.CreateAsync(memberId, req);
        return CreatedAtAction(nameof(GetById), new { id = newId }, new { listingId = newId });
    }

    // PUT: api/listings/5
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ListingUpdateRequest req)
    {
        var memberId = GetMemberIdFromClaims();
        var ok = await _service.UpdateAsync(id, memberId, req);
        if (!ok) return ForbidOrNotFound(id);
        return NoContent();
    }

    // DELETE: api/listings/5
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var memberId = GetMemberIdFromClaims();
        var ok = await _service.DeleteAsync(id, memberId);
        if (!ok) return ForbidOrNotFound(id);
        return NoContent();
    }

    private int GetMemberIdFromClaims()
    {
        // JwtService.GenerateToken đã nhúng memberId (thường ở ClaimTypes.NameIdentifier hoặc "memberId")
        var id = User.FindFirst("memberId")?.Value
                 ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? throw new InvalidOperationException("Missing member id claim");
        return int.Parse(id);
    }

    private ActionResult ForbidOrNotFound(int id)
    {
        // Không lộ thông tin tài nguyên có tồn tại hay không -> trả 403 nếu đã đăng nhập mà không sở hữu
        // Ở đây đơn giản: trả 404 để an toàn
        return NotFound(new { message = $"Listing {id} not found or not accessible" });
    }
}
