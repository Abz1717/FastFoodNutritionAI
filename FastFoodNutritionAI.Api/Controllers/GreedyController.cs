using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FastFoodNutritionAI;

namespace FastFoodNutritionAI.Api.Controllers
{
    [ApiController]
    [Route("api/greedy")]
    public class GreedyController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<State>> Greedy([FromQuery] string? start, [FromQuery] string? goal)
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

            var resultNode = search.GreedySearch(problem);
            if (resultNode == null)
                return NotFound("No solution found by Greedy search.");
            var path = resultNode.path().Where(n => n.state != null).Select(n => n.state).ToList();
            return Ok(path);
        }
    }
}
