namespace DogExplorer.Models
{
    public class BreedItem
    {
        public string Breed { get; set; } = string.Empty;
        public string SubBreed { get; set; } = string.Empty;

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SubBreed))
                    return Capitalize(Breed);

                return $"{Capitalize(Breed)} - {Capitalize(SubBreed)}";
            }
        }

        private string Capitalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            if (value.Length == 1)
                return value.ToUpper();

            return char.ToUpper(value[0]) + value.Substring(1);
        }
    }
}