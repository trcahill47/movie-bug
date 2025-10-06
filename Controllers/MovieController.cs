using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers;

[ApiController]
[Route("[controller]")]
public class MovieController : ControllerBase
{
    


    private readonly ILogger<MovieController> _logger;
    private IMovieService _service;

    public MovieController(ILogger<MovieController> logger, IMovieService service)
    {
        _logger = logger;
        _service = service;
    }
    // get all movies
    [HttpGet]
    public IActionResult GetMovies()
    {

        IEnumerable<Movie> list = _service.GetMovies();
        if (list != null)
            return Ok(list);
        else
            return BadRequest();

    }
    // get movies by name
    [HttpGet("{name}", Name = "GetMovie")]
    public IActionResult GetMovieByName(string name)
    {
        Movie obj = _service.GetMovieByName(name);
        if (obj != null)
            return Ok(obj);

        return BadRequest();
    }
        
        
    //get movies or movie by year
    [HttpGet("year/")]
    public IActionResult GetMovieByYear(int year)
    {
        Movie obj = _service.GetMoviesByYear(year);
        if(obj!=null)
            return Ok(obj);
        return BadRequest();
    }
    // adding a movie
    [HttpPost]
    public IActionResult CreateMovie(Movie m)
    {
        _service.CreateMovie(m);
        //add code to determine if sucessful
        return CreatedAtRoute("GetMovie", new { name = m.Name }, m);

    }

    [HttpPut("{name}")]
    public IActionResult UpdateMovie(string name, [FromBody] Movie movieIn)
    {
        _service.UpdateMovie(name, movieIn);

        return NoContent();
        
    }

            
    
    [HttpDelete("{name}")]
    public IActionResult DeleteMovie(string name)
    {
        _service.DeleteMovie(name);
        return NoContent();
        
            
        }

    
}