using System.Collections.Generic;

namespace Project2
{
    // Manages collection of recipes
    public class RecipeBook
    {
        private readonly List<Recipe> _recipes = new List<Recipe>();

        public void AddRecipe(Recipe recipe)
        {
            _recipes.Add(recipe);
        }

        public void RemoveRecipe(Recipe recipe)
        {
            _recipes.Remove(recipe);
        }

        public IReadOnlyList<Recipe> GetRecipes()
        {
            return _recipes.AsReadOnly();
        }
    }
}
