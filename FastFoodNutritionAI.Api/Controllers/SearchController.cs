using Microsoft.AspNetCore.Mvc;
using FastFoodNutritionAI.Core;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FastFoodNutritionAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<State>> SearchMenu([FromQuery] int? maxCalories, [FromQuery] int? minProtein)
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Data", "menu.csv");
            var menuItems = new List<State>();
            try
            {
                using (var reader = new StreamReader(csvPath))
                using (var csv = new CsvHelper.CsvReader(reader, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    Delimiter = ",",
                    MissingFieldFound = null,
                    HeaderValidated = null,
                    IgnoreBlankLines = true
                }))
                {
                    csv.Context.RegisterClassMap<FastFoodNutritionAI.State.MenuItemMap>();
                    menuItems = csv.GetRecords<State>().ToList();
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Failed to load menu items: {ex.Message}");
            }

            // filter by maxCalories and minProtein if provided
            if (maxCalories.HasValue)
                menuItems = menuItems.Where(m => m.Calories <= maxCalories.Value).ToList();
            if (minProtein.HasValue)
                menuItems = menuItems.Where(m => m.Protein >= minProtein.Value).ToList();

            if (menuItems.Count == 0)
                return NotFound("No menu items match the criteria.");
            return Ok(menuItems);
        }
    }
}
