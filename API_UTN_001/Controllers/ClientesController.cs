using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly Maria_DB _context;
    public ClientesController(Maria_DB context)
    {
        _context = context;
    }

    // GET: api/Cliente
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetCliente()
    {
        return await _context.Cliente.ToListAsync();
    }

    // GET: api/Cliente/5
    [HttpGet("{codigocliente}")]
    public async Task<ActionResult<Cliente>> GetCliente(int codigocliente)
    {
        var cliente = await _context.Cliente.FindAsync(codigocliente);

        if (cliente == null)
        {
            return NotFound();
        }

        return cliente;
    }

    // PUT: api/Cliente/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{codigocliente}")]
    public async Task<IActionResult> PutCliente(int? codigocliente, Cliente cliente)
    {
        if (codigocliente != cliente.CodigoCliente)
        {
            return BadRequest();
        }

        _context.Entry(cliente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClienteExists(codigocliente))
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

    // POST: api/Cliente
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        _context.Cliente.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCliente", new { codigocliente = cliente.CodigoCliente }, cliente);
    }

    // DELETE: api/Cliente/5
    [HttpDelete("{codigocliente}")]
    public async Task<IActionResult> DeleteCliente(int? codigocliente)
    {
        var cliente = await _context.Cliente.FindAsync(codigocliente);
        if (cliente == null)
        {
            return NotFound();
        }

        _context.Cliente.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ClienteExists(int? codigocliente)
    {
        return _context.Cliente.Any(e => e.CodigoCliente == codigocliente);
    }
}
