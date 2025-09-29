using Microsoft.AspNetCore.Mvc;
using MVC_Northwind_View.Models;

namespace MVC_Northwind_View.Controllers
{
    /// <summary>
    /// Controller for managing Category entities in the Northwind database.
    /// Provides CRUD operations for categories including listing, creating, updating, and deleting.
    /// </summary>
    public class CategoriesController : Controller
    {
        private readonly NorthwindContext _context;

        /// <summary>
        /// Initializes a new instance of the CategoriesController class.
        /// </summary>
        /// <param name="context">The Northwind database context for data access.</param>
        public CategoriesController(NorthwindContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of all categories from the database.
        /// </summary>
        /// <returns>A view containing the list of categories.</returns>
        // GET: Categories
        public IActionResult Index()
        {
            // Retrieve all categories from the database and convert to list
            List<Category> categories = [.. _context.Categories];
            return View(categories);
        }

        /// <summary>
        /// Displays the form for creating a new category.
        /// </summary>
        /// <returns>A view with an empty category form.</returns>
        // GET: Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Processes the creation of a new category.
        /// Validates the model and saves to database if valid.
        /// </summary>
        /// <param name="model">The category model to create.</param>
        /// <returns>Redirects to Index on success, returns to form on validation error.</returns>
        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category model)
        {
            // Check if the model state is valid (all validation rules passed)
            if (ModelState.IsValid)
            {
                // Add the new category to the database context
                _context.Categories.Add(model);
                // Save changes to the database
                _context.SaveChanges();
                // Redirect to the categories list page
                return RedirectToAction(nameof(Index));
            }

            // If validation failed, return to the form with the model to show errors
            return View(model);
        }

        /// <summary>
        /// Displays the form for updating an existing category.
        /// </summary>
        /// <param name="id">The ID of the category to update.</param>
        /// <returns>A view with the category form pre-populated with existing data.</returns>
        // GET: Categories/Update
        [HttpGet]
        public IActionResult Update(int? id)
        {
            // Check if ID parameter is provided
            if (id is null)
                return NotFound();

            // Find the category by ID
            Category? category = _context.Categories.Find(id);

            // Return NotFound if category doesn't exist
            if (category == null)
                return NotFound();

            // Return the update form with the category data
            return View(category);
        }

        /// <summary>
        /// Processes the update of an existing category.
        /// Validates the model and updates the database if valid.
        /// </summary>
        /// <param name="id">The ID of the category to update.</param>
        /// <param name="model">The updated category model.</param>
        /// <returns>Redirects to Index on success, returns to form on validation error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int? id, Category model)
        {
            // Validate that ID parameter is provided
            if (id is null) return NotFound();

            // Ensure the ID in the URL matches the model's ID
            if(id != model.CategoryId) return NotFound();

            // Check if the model state is valid (all validation rules passed)
            if (ModelState.IsValid)
            {
                // Update the category in the database context
                _context.Categories.Update(model);
                // Save changes to the database
                _context.SaveChanges();
                // Redirect to the categories list page
                return RedirectToAction(nameof(Index));
            }
            // If validation failed, return to the form with the model to show errors
            return View(model);
        }

        /// <summary>
        /// Deletes a category from the database.
        /// </summary>
        /// <param name="id">The ID of the category to delete.</param>
        /// <returns>Redirects to Index after successful deletion.</returns>
        public IActionResult Delete(int? id)
        {
            // Check if ID parameter is provided
            if (id is null) return NotFound();

            // Find the category by ID
            Category category = _context.Categories.Find(id);

            // Return NotFound if category doesn't exist
            if(category == null) return NotFound();

            // Remove the category from the database context
            _context.Categories.Remove(category);

            // Save changes to the database
            _context.SaveChanges();

            // Redirect to the categories list page
            return RedirectToAction(nameof(Index));
        }
    }
}
