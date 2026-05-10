using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using MonApp.Model.Entities;
using MonApp.Data.Service;
using MonApp.Data.Services;
using MonApp.Data.Context;
using Microsoft.Win32;
using System.Linq;

namespace MonApp.ViewModel.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ServiceGraine _serviceGraine;
        private readonly RestService _restService;

        // Collections pour l'UI
        public ObservableCollection<User> Users { get; set; } = new();
        public ObservableCollection<Graine> TrainDataView { get; set; } = new();
        public ObservableCollection<Graine> TestDataView { get; set; } = new();
        public ObservableCollection<PredictionResultat> Predictions { get; set; } = new();
        public ObservableCollection<Experience> Experiences { get; set; } = new();
        public ObservableCollection<string> Distances { get; set; } = new() { "Euclidienne", "Manhattan" };

        // Propriétés de sélection et saisie
        private string _kValue = "3";
        public string KValue
        {
            get => _kValue;
            set { _kValue = value; OnPropertyChanged(); OnPropertyChanged(nameof(KDistanceSummary)); }
        }

        private string _selectedDistance = "Euclidienne";
        public string SelectedDistance
        {
            get => _selectedDistance;
            set { _selectedDistance = value; OnPropertyChanged(); OnPropertyChanged(nameof(KDistanceSummary)); }
        }

        private User _selectedUser;
        public User SelectedUser { get => _selectedUser; set { _selectedUser = value; OnPropertyChanged(); } }

        private string _statusMessage = "Prêt";
        public string StatusMessage { get => _statusMessage; set { _statusMessage = value; OnPropertyChanged(); } }

        // Propriétés de résultats
        private string _accuracy = "-";
        public string Accuracy { get => _accuracy; set { _accuracy = value; OnPropertyChanged(); } }

        private string _correctCount = "-";
        public string CorrectCount { get => _correctCount; set { _correctCount = value; OnPropertyChanged(); } }

        private string _trainFilePath;
        public string TrainFilePath { get => _trainFilePath; set { _trainFilePath = value; OnPropertyChanged(); } }

        private string _testFilePath;
        public string TestFilePath { get => _testFilePath; set { _testFilePath = value; OnPropertyChanged(); } }

        // Propriété pour l'interface moderne (Résumé k et Distance)
        public string KDistanceSummary => $"k={KValue} | {SelectedDistance}";

        // Commandes
        public ICommand LoadUsersCommand { get; }
        public ICommand LoadTrainCommand { get; }
        public ICommand LoadTestCommand { get; }
        public ICommand RunClassificationCommand { get; }
        public ICommand QuitCommand { get; }

        public MainViewModel()
        {
            _serviceGraine = new ServiceGraine();
            _restService = new RestService();

            LoadUsersCommand = new RelayCommand(async () => await ChargerAuteurs());
            LoadTrainCommand = new RelayCommand(ExecuteLoadTrain);
            LoadTestCommand = new RelayCommand(ExecuteLoadTest);
            RunClassificationCommand = new RelayCommand(ExecuteKNN);
            QuitCommand = new RelayCommand(() => System.Windows.Application.Current.Shutdown());

            LoadExperiences(); // Charge l'historique SQL au démarrage
        }

        private async Task ChargerAuteurs()
        {
            StatusMessage = "Appel API en cours...";
            try
            {
                var users = await _restService.GetUsersFromApiAsync();
                Users.Clear();
                foreach (var u in users) Users.Add(u);
                StatusMessage = "Auteurs synchronisés.";
            }
            catch { StatusMessage = "Erreur API REST."; }
        }

        private void ExecuteLoadTrain()
        {
            var dlg = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
            if (dlg.ShowDialog() == true)
            {
                TrainFilePath = dlg.FileName;
                var data = _serviceGraine.Charger(TrainFilePath);
                TrainDataView.Clear();
                foreach (var g in data) TrainDataView.Add(g);
                StatusMessage = "Données Train chargées.";
            }
        }

        private void ExecuteLoadTest()
        {
            var dlg = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
            if (dlg.ShowDialog() == true)
            {
                TestFilePath = dlg.FileName;
                var data = _serviceGraine.Charger(TestFilePath);
                TestDataView.Clear();
                foreach (var g in data) TestDataView.Add(g);
                StatusMessage = "Données Test chargées.";
            }
        }

        private void ExecuteKNN()
        {
            // 1. Reset des résultats pour permettre un nouveau lancement
            Predictions.Clear();

            // 2. Vérifications de base
            if (TrainDataView.Count == 0 || TestDataView.Count == 0)
            {
                StatusMessage = "Erreur : Chargez les fichiers CSV d'abord.";
                return;
            }

            if (!int.TryParse(KValue, out int k))
            {
                StatusMessage = "Erreur : La valeur de k est invalide.";
                return;
            }

            try
            {
                StatusMessage = "Calcul KNN en cours...";

                // 3. Choix de la distance
                Distance distAlgo = SelectedDistance == "Manhattan"
                    ? new DistanceManhattan()
                    : new DistanceEuclidienne();

                // 4. Initialisation du classifieur
                var knn = new ClassifieurKNN(k, distAlgo, TrainDataView.ToList());

                // 5. Classification
                int correct = 0;
                foreach (var t in TestDataView)
                {
                    string pred = knn.Classifier(t);
                    bool isOk = pred == t.Variety;
                    if (isOk) correct++;

                    // Ajout aux prédictions (IsCorrect est géré automatiquement par la classe PredictionResultat)
                    Predictions.Add(new PredictionResultat
                    {
                        Index = Predictions.Count + 1,
                        RealClass = t.Variety,
                        PredClass = pred
                    });
                }

                // 6. Calcul des scores finaux
                double acc = (double)correct / TestDataView.Count * 100;
                Accuracy = $"{acc:F1}%";
                CorrectCount = $"{correct} / {TestDataView.Count}";

                StatusMessage = "Classification terminée avec succès.";

                // 7. Sauvegarde dans la base SQL
                Sauvegarder(k, acc);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erreur : {ex.Message}";
            }
        }

        private void Sauvegarder(int k, double acc)
        {
            try
            {
                using var db = new AppDbContext();
                // Assure que la table existe
                db.Database.EnsureCreated();

                db.Experiences.Add(new Experience
                {
                    Date = DateTime.Now,
                    K = k,
                    Distance = SelectedDistance,
                    Accuracy = $"{acc:F1}%",
                    AuthorName = SelectedUser?.Nom ?? "Inconnu"
                });

                db.SaveChanges();
                LoadExperiences(); // Rafraîchit l'historique affiché
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur Sauvegarde : {ex.Message}");
            }
        }

        private void LoadExperiences()
        {
            try
            {
                using var db = new AppDbContext();
                db.Database.EnsureCreated();

                Experiences.Clear();
                var liste = db.Experiences.OrderByDescending(e => e.Date).ToList();
                foreach (var e in liste) Experiences.Add(e);
            }
            catch (Exception ex)
            {
                StatusMessage = "Erreur chargement Historique SQL.";
            }
        }
    }
}