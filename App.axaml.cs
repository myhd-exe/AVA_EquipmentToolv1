using AVA_EquipmentToolv1.ViewModels;
using AVA_EquipmentToolv1.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AVA_EquipmentToolv1.Data;

namespace AVA_EquipmentToolv1;


public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        DatabaseService databaseService = new();
        databaseService.OpenConnection();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new EffectRemove()   
            {
                DataContext = new EffectRemove()
            };

        base.OnFrameworkInitializationCompleted();
    }
}