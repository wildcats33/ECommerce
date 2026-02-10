using System.Security.Claims;
using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApparelStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;

    public UsersController(IAuthService authService, IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var user = await _authService.GetUserByIdAsync(userId);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("profile")]
    public async Task<ActionResult> UpdateProfile([FromBody] UpdateUserDto updateDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var result = await _authService.UpdateUserAsync(userId, updateDto);
        if (!result)
            return BadRequest();

        return NoContent();
    }

    [HttpGet("addresses")]
    public async Task<ActionResult<IEnumerable<AddressDto>>> GetAddresses()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var addresses = await _unitOfWork.Repository<Address>().FindAsync(a => a.UserId == userId);
        var addressDtos = addresses.Select(a => new AddressDto
        {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            Street = a.Street,
            Street2 = a.Street2,
            City = a.City,
            State = a.State,
            PostalCode = a.PostalCode,
            Country = a.Country,
            PhoneNumber = a.PhoneNumber,
            IsDefault = a.IsDefault,
            AddressType = a.AddressType
        });

        return Ok(addressDtos);
    }

    [HttpPost("addresses")]
    public async Task<ActionResult<AddressDto>> CreateAddress([FromBody] CreateAddressDto createDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var address = new Address
        {
            UserId = userId,
            FirstName = createDto.FirstName,
            LastName = createDto.LastName,
            Street = createDto.Street,
            Street2 = createDto.Street2,
            City = createDto.City,
            State = createDto.State,
            PostalCode = createDto.PostalCode,
            Country = createDto.Country,
            PhoneNumber = createDto.PhoneNumber,
            IsDefault = createDto.IsDefault,
            AddressType = createDto.AddressType
        };

        await _unitOfWork.Repository<Address>().AddAsync(address);
        await _unitOfWork.SaveChangesAsync();

        var addressDto = new AddressDto
        {
            Id = address.Id,
            FirstName = address.FirstName,
            LastName = address.LastName,
            Street = address.Street,
            Street2 = address.Street2,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Country = address.Country,
            PhoneNumber = address.PhoneNumber,
            IsDefault = address.IsDefault,
            AddressType = address.AddressType
        };

        return CreatedAtAction(nameof(GetAddresses), null, addressDto);
    }
}
