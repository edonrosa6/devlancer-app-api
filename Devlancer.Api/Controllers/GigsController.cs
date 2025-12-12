using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevLancer.Api.Data;
using DevLancer.Api.DTOs;
using DevLancer.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevLancer.Api.Controllers;

[ApiController]
[Route("api/gigs")]
public class GigsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public GigsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GigDto>>> GetAll([FromQuery] string? q, [FromQuery] string? cat)
    {
        IQueryable<Gig> query = _db.Gigs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(g => g.Title.Contains(q) || g.Seller.Contains(q));

        var items = await query
            .OrderByDescending(g => g.Reviews)
            .Take(50)
            .Select(g => new GigDto
            {
                Id = g.Id,
                Title = g.Title,
                Seller = g.Seller,
                Rating = g.Rating,
                Reviews = g.Reviews,
                Price = g.Price,
                Thumbnail = g.Thumbnail,
                Tag = g.Tag
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GigDto>> GetById(int id)
    {
        var g = await _db.Gigs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (g is null) return NotFound();

        return Ok(new GigDto
        {
            Id = g.Id,
            Title = g.Title,
            Seller = g.Seller,
            Rating = g.Rating,
            Reviews = g.Reviews,
            Price = g.Price,
            Thumbnail = g.Thumbnail,
            Tag = g.Tag
        });
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<GigDto>> Create([FromBody] CreateGigRequest req)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var gig = new Gig
        {
            Title = req.Title,
            Seller = req.Seller,
            Rating = req.Rating,
            Reviews = req.Reviews,
            Price = req.Price,
            Thumbnail = req.Thumbnail,
            Tag = req.Tag,
            // UserId = ... // si ya tienes usuario autenticado, obténlo del token
        };

        _db.Gigs.Add(gig);
        await _db.SaveChangesAsync();

        var dto = new GigDto
        {
            Id = gig.Id,
            Title = gig.Title,
            Seller = gig.Seller,
            Rating = gig.Rating,
            Reviews = gig.Reviews,
            Price = gig.Price,
            Thumbnail = gig.Thumbnail,
            Tag = gig.Tag
        };

        return CreatedAtAction(nameof(GetById), new { id = gig.Id }, dto);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGigRequest req)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (id != req.Id) return BadRequest(new { message = "El id del path no coincide con el del body." });

        var g = await _db.Gigs.FirstOrDefaultAsync(x => x.Id == id);
        if (g is null) return NotFound();

        g.Title = req.Title;
        g.Seller = req.Seller;
        g.Rating = req.Rating;
        g.Reviews = req.Reviews;
        g.Price = req.Price;
        g.Thumbnail = req.Thumbnail;
        g.Tag = req.Tag;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var g = await _db.Gigs.FirstOrDefaultAsync(x => x.Id == id);
        if (g is null) return NotFound();

        _db.Gigs.Remove(g);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
