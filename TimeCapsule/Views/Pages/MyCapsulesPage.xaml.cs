using System.Windows;
using System.Windows.Controls;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views.Pages;

public partial class MyCapsulesPage : UserControl
{
    public MyCapsulesPage() => InitializeComponent();

    private void OnBrowseFile(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MyCapsulesViewModel vm) return;
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Виберіть файл для прикріплення",
            Filter = "Усі файли (*.*)|*.*"
        };
        if (dialog.ShowDialog() == true)
        {
            vm.FormFilePath = dialog.FileName;
        }
    }
}
