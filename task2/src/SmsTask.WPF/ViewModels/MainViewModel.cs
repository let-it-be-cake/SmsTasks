using Microsoft.Extensions.Configuration;
using Serilog;
using SmsTask.WPF.Commands;
using SmsTask.WPF.Models;
using SmsTask.WPF.Services.Abstractions;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace SmsTask.WPF.ViewModels;

public class MainViewModel
{
    private readonly IEnvService _envService;
    private readonly IConfiguration _configuration;
    private readonly ILogger _logger;

    public ObservableCollection<EnvVariable> EnvVariables { get; } = new();

    public ICommand SaveCommand { get; }

    private void Save()
    {
        foreach (var variable in EnvVariables)
        {
            _envService.Update(variable);
            _logger.Information(variable.Field, variable.Value);
        }
    }

    private void Variable_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is EnvVariable variable)
        {
            _envService.Update(variable);
        }
    }

    public MainViewModel(
        IEnvService envService,
        IConfiguration configuration,
        ILogger logger)
    {
        _envService = envService;
        _configuration = configuration;
        _logger = logger;

        var variableFields = _configuration
            .GetSection("EnvVariables")
            .Get<string[]>() ?? [];

        foreach (var field in variableFields)
        {
            _envService.EnsureExists(field);

            var variable = _envService.Get(field);
            variable.PropertyChanged += Variable_PropertyChanged;

            EnvVariables.Add(variable);
        }

        SaveCommand = new RelayCommand(Save);
    }

    public void AddVariable(string field, string value = "", string? comment = null)
    {
        if (string.IsNullOrWhiteSpace(field))
            return;

        var variable = new EnvVariable
        {
            Field = field,
            OriginalField = field,
            Value = value,
            Comment = comment
        };

        _envService.Update(variable);
        variable.PropertyChanged += Variable_PropertyChanged;
        EnvVariables.Add(variable);
    }
}