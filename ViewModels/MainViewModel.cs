using CommunityToolkit.Mvvm.ComponentModel;

namespace AVA_EquipmentToolv1.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}