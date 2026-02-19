using EserBox.Core;
using EserBox.MVVM.Model;


namespace EserBox.MVVM.ViewModel
{
    public class HomeViewModel : ObservableObject
    {
        private Book _selectedBook;
        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
            }
        }
        private bool _isDetailVisible;
        public bool IsDetailVisible
        {
            get => _isDetailVisible;
            set
            {
                _isDetailVisible = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SelectAnimalFarmCommand { get; }

        public HomeViewModel()
        {
            IsDetailVisible = false;

            SelectAnimalFarmCommand = new RelayCommand(o =>
            {
                IsDetailVisible = !IsDetailVisible;

                if (IsDetailVisible)
                {
                    SelectedBook = new Book
                    {
                        Title = "Hayvan Çiftliği",
                        Author = "George Orwell",
                        Summary =
                            "Hayvan Çiftliği, George Orwell tarafından yazılmış alegorik bir romandır. " +
                            "Totaliter rejimleri ve güç yozlaşmasını eleştirir.",

                        QnA =
                            "Soru: Kitap neyi eleştirir?\n" +
                            "Cevap: Totaliter rejimleri ve güç yozlaşmasını."
                    };
                }
            });

        }
    }
}
