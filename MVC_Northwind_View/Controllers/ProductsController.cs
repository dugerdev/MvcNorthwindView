using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_Northwind_View.Models;

namespace MVC_Northwind_View.Controllers
{
    /// <summary>
    /// Controller for managing Product entities in the Northwind database.
    /// Provides CRUD operations for products including listing, creating, updating, and deleting.
    /// Handles relationships with Categories and Suppliers for dropdown selections.
    /// </summary>
    public class ProductsController : Controller
    {
        private readonly NorthwindContext _context;

        /// <summary>
        /// Initializes a new instance of the ProductsController class.
        /// </summary>
        /// <param name="context">The Northwind database context for data access.</param>
        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Displays a list of all products with their related category and supplier information.
        /// </summary>
        /// <returns>A view containing the list of products with related data.</returns>
        // INDEX - Listeleme
        public IActionResult Index()
        {
            // Retrieve all products with their related Category and Supplier data
            List<Product> products = _context.Products
                .Include(p => p.Category)    // Include category information
                .Include(p => p.Supplier)    // Include supplier information
                .ToList();

            return View(products);
        }

        /// <summary>
        /// Displays the form for creating a new product.
        /// Prepares dropdown lists for Category and Supplier selection.
        /// </summary>
        /// <returns>A view with an empty product form and dropdown data.</returns>
        // CREATE - GET
        [HttpGet]
        public IActionResult Create()
        {
            // Prepare dropdown list for categories (ID as value, Name as display text)
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            // Prepare dropdown list for suppliers (ID as value, Company Name as display text)
            ViewBag.Suppliers = new SelectList(_context.Suppliers, "SupplierId", "CompanyName");
            return View();
        }

        /// <summary>
        /// Processes the creation of a new product.
        /// Validates the model and saves to database if valid.
        /// </summary>
        /// <param name="model">The product model to create.</param>
        /// <returns>Redirects to Index on success, returns to form on validation error.</returns>
        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product model)
        {
            // Check if the model state is valid (all validation rules passed)
            if (ModelState.IsValid)
            {
                // Add the new product to the database context
                _context.Products.Add(model);
                // Save changes to the database
                _context.SaveChanges();
                // Redirect to the products list page
                return RedirectToAction(nameof(Index));
            }

            // If validation failed, repopulate dropdown lists and return to form
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", model.CategoryId);
            ViewBag.Suppliers = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", model.SupplierId);

            return View(model);
        }

        /// <summary>
        /// Displays the form for updating an existing product.
        /// Prepares dropdown lists and pre-populates form with existing product data.
        /// </summary>
        /// <param name="id">The ID of the product to update.</param>
        /// <returns>A view with the product form pre-populated with existing data.</returns>
        // UPDATE - GET
        [HttpGet]
        public IActionResult Update(int? id)
        {
            // Check if ID parameter is provided
            if (id is null) return NotFound();

            // Find the product by ID
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Prepare dropdown lists with current selections
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.Suppliers = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", product.SupplierId);

            return View(product);
        }

        /// <summary>
        /// Processes the update of an existing product.
        /// Validates the model and updates the database if valid.
        /// </summary>
        /// <param name="id">The ID of the product to update.</param>
        /// <param name="model">The updated product model.</param>
        /// <returns>Redirects to Index on success, returns to form on validation error.</returns>
        // UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int? id, Product model)
        {
            // Validate that ID parameter is provided
            if (id is null) return NotFound();
            // Ensure the ID in the URL matches the model's ID
            if (id != model.ProductId) return NotFound();

            // Check if the model state is valid (all validation rules passed)
            if (ModelState.IsValid)
            {
                // Update the product in the database context
                _context.Products.Update(model);
                // Save changes to the database
                _context.SaveChanges();
                // Redirect to the products list page
                return RedirectToAction(nameof(Index));
            }

            // If validation failed, repopulate dropdown lists and return to form
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", model.CategoryId);
            ViewBag.Suppliers = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", model.SupplierId);

            return View(model);
        }

        /// <summary>
        /// Deletes a product from the database.
        /// </summary>
        /// <param name="id">The ID of the product to delete.</param>
        /// <returns>Redirects to Index after successful deletion.</returns>
        // DELETE
        public IActionResult Delete(int? id)
        {
            // Check if ID parameter is provided
            if (id is null) return NotFound();

            // Find the product by ID
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Remove the product from the database context
            _context.Products.Remove(product);
            // Save changes to the database
            _context.SaveChanges();

            // Redirect to the products list page
            return RedirectToAction(nameof(Index));
        }
    }
}
