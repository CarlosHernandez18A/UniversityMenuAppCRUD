using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class SubjectsViewModel : ObservableObject
{
    private readonly ISubjectRepository repository;

    [ObservableProperty]
    private ObservableCollection<Subject> subjects = new();

    [ObservableProperty]
    private Subject? selectedSubject;

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string teacherName = "";

    public SubjectsViewModel()
    {
        repository = new SubjectsRepository();
        LoadSubjects();
    }

    private void LoadSubjects()
    {
        Subjects.Clear();

        foreach (var subject in repository.LoadSubjects())
            Subjects.Add(subject);
    }

    partial void OnSelectedSubjectChanged(Subject? value)
    {
        if (value is not null)
        {
            Name = value.Name;
            TeacherName = value.TeacherName;
        }
    }

    [RelayCommand]
    private void Add()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(TeacherName))
            return;

        var list = repository.LoadSubjects();
        int newId = list.Count == 0 ? 1 : list.Max(x => x.Id) + 1;

        var newSubject = new Subject
        {
            Id = newId,
            Name = Name,
            TeacherName = TeacherName
        };

        list.Add(newSubject);

        LoadSubjects();
        ClearFields();
        SelectedSubject = null;
    }

    [RelayCommand]
    private void Update()
    {
        if (SelectedSubject is null)
            return;

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(TeacherName))
            return;

        SelectedSubject.Name = Name;
        SelectedSubject.TeacherName = TeacherName;

        LoadSubjects();
        ClearFields();
        SelectedSubject = null;
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedSubject is null)
            return;

        var list = repository.LoadSubjects();
        list.Remove(SelectedSubject);

        LoadSubjects();
        ClearFields();
        SelectedSubject = null;
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Subjects.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Subjects");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Asignatura";
        ws.Cell(1, 3).Value = "Maestro";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Subjects)
        {
            ws.Cell(row, 1).Value = x.Id;
            ws.Cell(row, 2).Value = x.Name;
            ws.Cell(row, 3).Value = x.TeacherName;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }

    private void ClearFields()
    {
        Name = "";
        TeacherName = "";
    }
}