using Microsoft.AspNetCore.Mvc;
using Mission06_LastName.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Mission06_LastName.Controllers
{
    public class MoviesController : Controller
    {
        private readonly JoelHiltonMovieCollectionContext _context;

        public MoviesController(JoelHiltonMovieCollectionContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Category)      // ← THIS is the important part
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Movie added successfully!";
                TempData["HighlightId"] = movie.MovieId;

                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }

        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Update(movie);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Movie updated successfully!";
                TempData["HighlightId"] = movie.MovieId;

                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int movieId)
        {
            var movie = _context.Movies.Find(movieId);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Movie deleted successfully!";
            }

            return RedirectToAction("Index");
        }


    }
}
