using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DogExplorer.Models;
using DogExplorer.Services;
using Microsoft.Maui.Controls;

namespace DogExplorer.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DogApiService _dogApiService;
        private List<BreedItem> _allBreeds = new();

        private string _randomImageUrl = string.Empty;
        private string _searchText = string.Empty;
        private BreedItem? _selectedBreed;
        private bool _isLoading;
        private string _statusMessage = "Chargement...";

        public ObservableCollection<BreedItem> Breeds { get; } = new();
        public ObservableCollection<string> BreedImages { get; } = new();

        public string RandomImageUrl
        {
            get => _randomImageUrl;
            set
            {
                _randomImageUrl = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterBreeds();
            }
        }

        public BreedItem? SelectedBreed
        {
            get => _selectedBreed;
            set
            {
                _selectedBreed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedBreedName));

                if (_selectedBreed != null)
                {
                    _ = LoadSelectedBreedImagesAsync();
                }
            }
        }

        public string SelectedBreedName
        {
            get
            {
                if (SelectedBreed == null)
                    return "Aucune race sélectionnée";

                return $"Race sélectionnée : {SelectedBreed.DisplayName}";
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand RefreshRandomImageCommand { get; }
        public ICommand RefreshGalleryCommand { get; }

        public MainViewModel(DogApiService dogApiService)
        {
            _dogApiService = dogApiService;

            RefreshRandomImageCommand = new Command(async () => await LoadRandomImageAsync());
            RefreshGalleryCommand = new Command(async () => await LoadSelectedBreedImagesAsync());
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Chargement des données...";

                await LoadRandomImageAsync();

                _allBreeds = await _dogApiService.GetBreedsAsync();

                Breeds.Clear();
                foreach (var breed in _allBreeds)
                {
                    Breeds.Add(breed);
                }

                StatusMessage = "Choisissez une race pour afficher sa galerie.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur : {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadRandomImageAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Chargement d'une image aléatoire...";

                RandomImageUrl = await _dogApiService.GetRandomImageAsync();

                if (string.IsNullOrWhiteSpace(RandomImageUrl))
                    StatusMessage = "Impossible de charger l'image aléatoire.";
                else
                    StatusMessage = "Image aléatoire chargée.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur image aléatoire : {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadSelectedBreedImagesAsync()
        {
            if (SelectedBreed == null)
            {
                StatusMessage = "Veuillez sélectionner une race.";
                return;
            }

            try
            {
                IsLoading = true;
                StatusMessage = $"Chargement des images de {SelectedBreed.DisplayName}...";

                var images = await _dogApiService.GetBreedImagesAsync(
                    SelectedBreed.Breed,
                    SelectedBreed.SubBreed,
                    6);

                BreedImages.Clear();

                foreach (var image in images)
                {
                    BreedImages.Add(image);
                }

                StatusMessage = $"{BreedImages.Count} image(s) chargée(s) pour {SelectedBreed.DisplayName}.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur galerie : {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void FilterBreeds()
        {
            if (_allBreeds == null)
                return;

            Breeds.Clear();

            IEnumerable<BreedItem> filteredBreeds;

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                filteredBreeds = _allBreeds;
            }
            else
            {
                filteredBreeds = _allBreeds.Where(b =>
                    b.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var breed in filteredBreeds)
            {
                Breeds.Add(breed);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}