using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDiaryAPI.Data;
using WebDiaryAPI.Models;

namespace WebDiaryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiaryEntriesController : ControllerBase
    {
        // We want access to the diary entries in the database
        private readonly ApplicationDbContext _context;

        public DiaryEntriesController(ApplicationDbContext context)
        { 
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiaryEntry>>> GetDiaryEntries()
        {
            // Returns a list of all diary entry in the database
            return await _context.DiaryEntrys.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DiaryEntry>> GetDiaryEntry(int id)
        {
            // get the diary by id passed in
            var diaryEntry = await _context.DiaryEntrys.FindAsync(id);
            if (diaryEntry == null)
            {
                // return not found if getting was not successful 404
                return NotFound();
            }
            // return found diary entry
            return diaryEntry;
        }

        [HttpPost]
        public async Task<ActionResult<DiaryEntry>> PostDiaryEntry(DiaryEntry entry)
        {
            // make sure the id is 0 - a new entry, allow framework to assign the id
            entry.Id = 0;
            _context.DiaryEntrys.Add(entry);

            await _context.SaveChangesAsync();

            var resourceUrl = Url.Action(nameof(GetDiaryEntry), new { id = entry.Id });

            return Created(resourceUrl, entry);
        }

        [HttpPut]
        // [FromBody] DiaryEntry entry - Parameter binding. Binding the entry from the request body
        public async Task<IActionResult> UpdateDiaryEntry([FromBody] DiaryEntry entry)
        {
            
            // Prepare db for modification
            _context.Entry(entry).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }catch(DbUpdateConcurrencyException ex)
            {
                if (!DiaryEntryExists(entry.Id))
                {
                    // diary entry does not exist - return not found
                    return NotFound();
                }
                throw;
            }
            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDiaryEntry(int id)
        {
            // Find entry with id given
            var entry = await _context.DiaryEntrys.FindAsync(id);
            if (entry == null)
            {
                // Couldn't find entry with id given - return not found
                return NotFound();
            }

            // prepare database to remove entry
            _context.DiaryEntrys.Remove(entry);
            await _context.SaveChangesAsync();

            // Deletion successful - return No Content
            return NoContent();
        }

        private bool DiaryEntryExists(int id)
        {
            // check if the id passed in is used on a diary entry in the table
            return _context.DiaryEntrys.Any(e => e.Id == id);
        }

    }
}
