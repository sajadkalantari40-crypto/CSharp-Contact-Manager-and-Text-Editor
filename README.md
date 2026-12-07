# C# Windows Forms Text and Record Manager

A C# Windows Forms desktop application developed using Visual Studio and .NET Framework 4.8.

The project includes text file editing, file management, and record handling using Windows Forms controls and text-based storage.

## About The Project

This application is a multi-form Windows desktop project developed in C#.

It demonstrates working with text files, Windows Forms components, user input, and basic file operations.

The application contains three main forms, each implementing different functionality.

## Features

### 1. Text Saving
- Read text from a TextBox.
- Append entered text to a text file.
- Store text data locally.

### 2. Text File Editor
- Create a new text document.
- Open an existing text file.
- Read file contents and display them in a TextBox.
- Save text documents.
- Save documents using a file dialog.

### 3. Record Management
- Collect information from four TextBox controls.
- Combine entered information into a formatted record.
- Display records in a ListBox.
- Save records in a local text file.
- Load existing records from a text file.

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.8
- Visual Studio
- System.IO
- Text File Handling

## Project Information

| Property | Details |
|---|---|
| Project Type | Desktop Application |
| Programming Language | C# |
| Framework | .NET Framework 4.8 |
| User Interface | Windows Forms |
| Development Environment | Visual Studio |
| Data Storage | Local Text Files |

## Project Structure

```text
CSharp-WinForms-Text-and-Record-Manager/
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
│
├── Form2.cs
├── Form2.Designer.cs
├── Form2.resx
│
├── Form3.cs
├── Form3.Designer.cs
├── Form3.resx
│
├── Program.cs
├── App.config
├── connectlist.txt
├── listphone
├── name3
│
├── Properties/
│
├── Project.csproj
├── Project.sln
│
└── README.md
```

## How to Run

### Requirements

- Windows operating system
- Visual Studio
- .NET Framework 4.8

### Installation Steps

1. Clone or download this repository.
2. Extract the downloaded ZIP file.
3. Open the solution file (`.sln`) in Visual Studio.
4. Wait for the project to load.
5. Build the solution.
6. Run the application.

## Data Storage

The application uses local text files for storing information.

The source code references the following files:

- `name3` – Used to append text entered through the first form.
- `listphone` – Used to store records created through the third form.
- `connectlist.txt` – Used to load existing records into a ListBox.

These files should be available in the appropriate working directory when running the application.

## Learning Objectives

This project demonstrates practical experience with:

- C# programming
- Windows Forms development
- Multiple-form applications
- TextBox and ListBox controls
- File reading and writing
- File dialogs
- Local text-based data storage
- Basic event-driven programming

## Developer

**Sajad Kalantari**

GitHub: https://github.com/sajadkalantari40-crypto

## Project Category

Academic Project / Student Portfolio

## License

This project is shared for educational and learning purposes.