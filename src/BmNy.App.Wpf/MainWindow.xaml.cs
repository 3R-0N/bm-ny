using System.Windows;
using BmNy.App.Wpf.ViewModels;
using BmNy.Core.Lexicon;
using BmNy.Core.Services;

namespace BmNy.App.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var lexiconProvider = new ModernLexiconProvider();
        var translator = new BokmalNynorskTranslator(lexiconProvider);

        DataContext = new MainViewModel(translator);
    }
}