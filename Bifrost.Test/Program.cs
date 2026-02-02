// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Reflection;
using Bifrost.Core;

var passages = Assembly.GetAssembly(typeof(Program))!
    .GetTypes()
    .Where(t => !t.IsAbstract)
    .Where(t => t.IsClass)
    .Where(t => t.GetInterfaces()
        .Any(w =>
            (!w.IsGenericType && w == typeof(IPassage)) ||
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassage<>))))
    .ToList();

var passageHandlers = Assembly.GetAssembly(typeof(Program))!
    .GetTypes()
    .Where(t => !t.IsAbstract)
    .Where(t => t.IsClass)
    .Where(t => t.GetInterfaces()
        .Any(w =>
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassageHandler<>)) ||
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassageHandler<,>))))
    .ToList();

    passages.ForEach(Console.WriteLine);
    passageHandlers.ForEach(Console.WriteLine);