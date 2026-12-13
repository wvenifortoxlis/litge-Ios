using LitGe.Lib.Services;
using Newtonsoft.Json;

namespace LitGe.Pages
{
    public partial class ReaderPage : ContentPage
    {
        private bool _isOpeningBook = false;

        public ReaderPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_isOpeningBook) return;

            try
            {
                string bookString = Preferences.Default.Get(nameof(BookItem), "");
                BookItem? book = string.IsNullOrWhiteSpace(bookString)
                    ? null
                    : JsonConvert.DeserializeObject<BookItem>(bookString);

                if (book == null)
                {
                    emptyLabel.IsVisible = true;
                }
                else
                {
                    _isOpeningBook = true;
                    emptyLabel.IsVisible = false;
                    ModalReader modal = new ModalReader(book, true);

                    if (Shell.Current != null)
                    {
                        await Shell.Current.Navigation.PushModalAsync(modal, true);
                    }
                }
            }
            catch (Exception ex)
            {
                emptyLabel.IsVisible = true;
                System.Diagnostics.Debug.WriteLine($"ReaderPage.OnAppearing error: {ex.Message}");
            }
            finally
            {
                _isOpeningBook = false;
            }
        }
    }
}
