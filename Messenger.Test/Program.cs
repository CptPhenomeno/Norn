using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Messenger;
using Messenger.Test.testClasses;

var serviceCollection = new ServiceCollection();
serviceCollection.AddMessenger([Assembly.GetExecutingAssembly()]);
var serviceProvider = serviceCollection.BuildServiceProvider();
var sender = serviceProvider.GetService<ISender>();

Check(sender is not null, "AddMessenger rende ISender risolvibile");
Check(serviceProvider.GetService<ICommandHandler<TestCommand>>() is not null,
    "AddMessenger registra l'handler del command di test");
Check(serviceProvider.GetService<IQueryHandler<TestIntQuery, int>>() is not null,
    "AddMessenger registra l'handler della query di test");

TestCommandHandler.Calls = 0;
await sender.Send(new TestCommand());
Check(TestCommandHandler.Calls == 1, "l'invio del command di test esegue il suo handler fino in fondo");

var result = await sender.Send(new TestIntQuery());
Check(result == 1, "l'invio della query di test restituisce il risultato del suo handler");

var missingHandlerFailed = false;
try
{
    await sender.Send(new TestUnhandledCommand());
}
catch (ArgumentException)
{
    missingHandlerFailed = true;
}
Check(missingHandlerFailed, "un messaggio senza handler registrato fa fallire il dispatch in modo esplicito");

Console.WriteLine("All checks passed.");

void Check(bool condition, string name)
{
    if (!condition)
    {
        throw new InvalidOperationException($"Check failed: {name}");
    }

    Console.WriteLine($"PASS: {name}");
}
