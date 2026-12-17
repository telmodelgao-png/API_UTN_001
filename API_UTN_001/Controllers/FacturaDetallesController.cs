using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;

[Route("api/[controller]")]
[ApiController]
public class FacturaDetallesController : ControllerBase
{
    private readonly Maria_DB _context;
    public FacturaDetallesController(Maria_DB context)
    {
        _context = context;
    }

    // GET: api/FacturaDetalle
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacturaDetalle>>> GetFacturaDetalle()
    {
        return await _context.FacturaDetalle.
            Include(fd=>fd.Factura).
            ThenInclude(f=>f.Proveedor).
            Include(fd=>fd.Producto).
            Include(fd => fd.Factura).
            ThenInclude(f => f.Cliente)
            .ToListAsync();
    }

    // GET: api/FacturaDetalle/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FacturaDetalle>> GetFacturaDetalle(int id)
    {
        var facturadetalle = await _context.FacturaDetalle.FindAsync(id);

        if (facturadetalle == null)
        {
            return NotFound();
        }

        return facturadetalle;
    }

    // PUT: api/FacturaDetalle/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFacturaDetalle(int? id, FacturaDetalle facturadetalle)
    {
        if (id != facturadetalle.id)
        {
            return BadRequest();
        }

        _context.Entry(facturadetalle).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaDetalleExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/FacturaDetalle
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FacturaDetalle>> PostFacturaDetalle(FacturaDetalle facturadetalle)
    {
        _context.FacturaDetalle.Add(facturadetalle);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFacturaDetalle", new { id = facturadetalle.id }, facturadetalle);
    }

    // DELETE: api/FacturaDetalle/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFacturaDetalle(int? id)
    {
        var facturadetalle = await _context.FacturaDetalle.FindAsync(id);
        if (facturadetalle == null)
        {
            return NotFound();
        }

        _context.FacturaDetalle.Remove(facturadetalle);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaDetalleExists(int? id)
    {
        return _context.FacturaDetalle.Any(e => e.id == id);
    }
}
