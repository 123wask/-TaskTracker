using System;
using TaskTracker.Services;
using TaskTracker.UI;
using TaskTracker.Config;
using TaskTracker.Storage;
using TaskTracker.Core.Services;
using TaskTracker.Help;
using TaskTracker.Models;


var storage = new TaskStorageJson();
var service = new TaskService();
service.Load(storage.Load());

var cfg = AppConfig.Load();

while (true)
{
    ConsoleUi.PrintMenu();
    var input = Console.ReadLine();

    if (input == "0") break;

    if (input == "1")
    {
        Console.Write("Title: ");
        var t = Console.ReadLine();
        Console.Write("Desc: ");
        var d = Console.ReadLine();

        service.Add(t!, d!);
        storage.Save(service.GetAll());
    }

    if (input == "2")
        ConsoleUi.PrintTasks(service.GetAllActive());

    if (input == "4")
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);
        service.Delete(id);
        storage.Save(service.GetAll());
    }

    if (input == "21")
        ConsoleUi.PrintTasks(service.GetTrash());

    if (input == "22")
    {
        int id = int.Parse(Console.ReadLine()!);
        service.Restore(id);
        storage.Save(service.GetAll());
    }

    if (input == "23")
    {
        service.ClearTrash();
        storage.Save(service.GetAll());
    }

    if (input == "24")
    {
        int id = int.Parse(Console.ReadLine()!);
        service.Archive(id);
        storage.Save(service.GetAll());
    }

    if (input == "25")
        ConsoleUi.PrintTasks(service.GetArchive());

    if (input == "26")
    {
        int id = int.Parse(Console.ReadLine()!);
        service.Unarchive(id);
        storage.Save(service.GetAll());
    }

    if (input == "27")
        Console.WriteLine(HelpText.Get());
}