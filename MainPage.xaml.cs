using CounterApp.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace CounterApp;

public partial class MainPage : ContentPage
{
    ObservableCollection<CounterModel> counters = new();
    string filePath = Path.Combine(FileSystem.AppDataDirectory, "counters.json");

    public MainPage()
    {
        InitializeComponent();
        LoadCounters();
        CounterList.ItemsSource = counters;
    }

    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            counters.Add(new CounterModel { Name = NameEntry.Text, Value = 0 });
            NameEntry.Text = "";
            SaveCounters();
            RefreshList();
        }
    }

    private void OnPlusClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var counter = button.BindingContext as CounterModel;
        if (counter != null)
        {
            counter.Value++;
            SaveCounters();
            RefreshList();
        }
    }

    private void OnMinusClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var counter = button.BindingContext as CounterModel;
        if (counter != null)
        {
            counter.Value--;
            SaveCounters();
            RefreshList();
        }
    }

    private void SaveCounters()
    {
        var json = JsonSerializer.Serialize(counters);
        File.WriteAllText(filePath, json);
    }

    private void LoadCounters()
    {
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            var loaded = JsonSerializer.Deserialize<ObservableCollection<CounterModel>>(json);
            if (loaded != null)
                counters = loaded;
        }
    }

    private void RefreshList()
    {
        CounterList.ItemsSource = null;
        CounterList.ItemsSource = counters;
    }
}
