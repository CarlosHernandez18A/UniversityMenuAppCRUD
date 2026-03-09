using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class StudentsViewModel : ObservableObject
{
    private readonly IStudentRepository repository;

    [ObservableProperty]
    private ObservableCollection<Student> students = new();

    [ObservableProperty]
    private Student? selectedStudent;

    [ObservableProperty]
    private string fullName = "";

    [ObservableProperty]
    private string email = "";

    public StudentsViewModel()
    {
        repository = new StudentsRepository();
        LoadStudents();
    }

    private void LoadStudents()
    {
        Students.Clear();

        foreach (var student in repository.LoadStudents())
            Students.Add(student);
    }

    partial void OnSelectedStudentChanged(Student? value)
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

        var list = repository.LoadStudents();
        int newId = list.Count == 0 ? 1 : list.Max(x => x.Id) + 1;

        var newStudent = new Student(newId, FullName, Email);
        list.Add(newStudent);

        LoadStudents();
        ClearFields();
        SelectedStudent = null;
    }

    [RelayCommand]
    private void Update()
    {
        if (SelectedStudent is null)
            return;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
            return;

        SelectedStudent.FullName = FullName;
        SelectedStudent.Email = Email;

        LoadStudents();
        ClearFields();
        SelectedStudent = null;
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedStudent is null)
            return;

        var list = repository.LoadStudents();
        list.Remove(SelectedStudent);

        LoadStudents();
        ClearFields();
        SelectedStudent = null;
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Students.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Students");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Cell(1, 3).Value = "Email";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Students)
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