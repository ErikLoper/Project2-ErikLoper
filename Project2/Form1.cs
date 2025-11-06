using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2
{
    public partial class fProject2 : Form
    {
        // Stores all recipes (OOP object that manages data)
        private readonly RecipeBook _recipeBook = new RecipeBook();

        // List that automatically updates the ListBox when changed
        private readonly BindingList<Recipe> _bindingRecipes = new BindingList<Recipe>();

        public fProject2()
        {
            InitializeComponent();

            // Connect the ListBox to the list of recipes
            lbRecipes.DataSource = _bindingRecipes;
            lbRecipes.DisplayMember = nameof(Recipe.Name);
        }

        // Creates a Recipe object using the text fields
        private Recipe BuildRecipeFromInputs()
        {
            string name = tbAddRecipe.Text.Trim();
            string ingredients = tbIngredients.Text.Trim();
            string instructions = tbInstructions.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a recipe name.");
                return null;
            }

            return new Recipe
            {
                Name = name,
                Ingredients = ingredients,
                Instructions = instructions
            };
        }

        // Add Recipe button
        private void btnAddRecipe_Click(object sender, EventArgs e)
        {
            var recipe = BuildRecipeFromInputs();
            if (recipe == null) return;

            _recipeBook.AddRecipe(recipe);     
            _bindingRecipes.Add(recipe);       

            lbRecipes.SelectedItem = recipe;   
            ClearInputs();
        }

        // Remove Recipe button
        private void btnRemoveRecipe_Click(object sender, EventArgs e)
        {
            var selected = lbRecipes.SelectedItem as Recipe;
            if (selected == null)
            {
                MessageBox.Show("Select a recipe to remove.");
                return;
            }

            _recipeBook.RemoveRecipe(selected); 
            _bindingRecipes.Remove(selected);  

            ClearInputs();
        }

        // Clear input fields button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        // When a recipe is selected in the ListBox, show it in the fields
        private void lbRecipes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = lbRecipes.SelectedItem as Recipe;
            if (selected == null)
            {
                ClearInputs();
                return;
            }

            tbAddRecipe.Text = selected.Name;
            tbIngredients.Text = selected.Ingredients;
            tbInstructions.Text = selected.Instructions;
        }

        // Clears all textboxes and puts cursor back in name field
        private void ClearInputs()
        {
            tbAddRecipe.Clear();
            tbIngredients.Clear();
            tbInstructions.Clear();
            tbAddRecipe.Focus();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
