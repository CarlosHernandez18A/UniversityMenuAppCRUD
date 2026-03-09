using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class TeachersViewModel : ObservableObject
{
    private readonly ITeacherRepository repository;

    [ObservableProperty]
    private ObservableCollection<Teacher> teachers = new();

    [ObservableProperty]
    private Teacher? selectedTeacher;

    [ObservableProperty]
    private string fullName = "";

    [ObservableProperty]
    private string email = "";

    public TeachersViewModel()
    {
        repository = new TeachersRepository();
        LoadTeachers();
    }

    private void LoadTeachers()
    {
        Teachers.Clear();

        foreach (var teacher in repository.LoadTeachers())
            Teachers.Add(teacher);
    }

    partial void OnSelectedTeacherChanged(Teacher? value)
    {
        if (value is not null)
        {
            FullName = value.FullName;
            Email = value.Email;
        }
    }

    [RelayCommand]
    private void Add()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
            return;

        var list = repository.LoadTeachers();
        int newId = list.Count == 0 ? 1 : list.Max(x => x.Id) + 1;

        var newTeacher = new Teacher
        {
            Id = newId,
            FullName = FullName,
            Email = Email
        };

        list.Add(newTeacher);

        LoadTeachers();
        ClearFields();
        SelectedTeacher = null;
    }

    [RelayCommand]
    private void Update()
    {
        if (SelectedTeacher is null)
            return;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
            return;

        SelectedTeacher.FullName = FullName;
        SelectedTeacher.Email = Email;

        LoadTeachers();
        ClearFields();
        SelectedTeacher = null;
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedTeacher is null)
            return;

        var list = repository.LoadTeachers();
        list.Remove(SelectedTeacher);

        LoadTeachers();
        ClearFields();
        SelectedTeacher = null;
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Teachers.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Teachers");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Cell(1, 3).Value = "Email";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Teachers)
        {
            ws.Cell(row, 1).Value = x.Id;
            ws.Cell(row, 2).Value = x.FullName;
            ws.Cell(row, 3).Value = x.Email;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }

    private void ClearFields()
    {
        FullName = "";
        Email = "";
    }
}