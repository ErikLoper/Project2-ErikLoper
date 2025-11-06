namespace Project2
{
    // Represents a recipe
    public class Recipe
    {
        public string Name { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;

        public override string ToString() => Name;
    }
}
