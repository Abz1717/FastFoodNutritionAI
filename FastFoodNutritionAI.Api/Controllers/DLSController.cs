using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FastFoodNutritionAI;

namespace FastFoodNutritionAI.Api.Controllers
{
    [ApiController]
    [Route("api/dls")]
    public class DLSController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<State>> DLS([FromQuery] string? start, [FromQuery] string? goal, [FromQuery] int limit = 4)
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Data", "menu.csv");
            var search = new Search();
            var menuItems = search.LoadMenuItems(csvPath);
            search.SetLoadedMenuItems(menuItems);

            State? startState = null;
            State? goalState = null;
            if (!string.IsNullOrEmpty(start))
                startState = menuItems.FirstOrDefault(m => m.Item.Equals(start, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(goal))
                goalState = menuItems.FirstOrDefault(m => m.Item.Equals(goal, StringComparison.OrdinalIgnoreCase));
            if (startState == null)
                startState = menuItems.FirstOrDefault();
            if (goalState == null)
                goalState = menuItems.FirstOrDefault(m => m.Category == "Desserts");

            var problem = new Problem(startState, new List<State> { goalState });
            var root = new Node(startState, 0, 0, null, null);
            search.SetRoot(root);

            var resultNode = search.DepthLimitedSearch(root, problem, limit);
            if (resultNode == null)
                return NotFound($"No solution found by DLS (limit {limit}).");
            var path = resultNode.path().Where(n => n.state != null).Select(n => n.state).ToList();
            return Ok(path);
        }
    }
}
