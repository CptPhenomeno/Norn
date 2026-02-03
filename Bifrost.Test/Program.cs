// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Reflection;
using Bifrost.Core;
using Bifrost.Test.testClasses;
using Microsoft.Extensions.DependencyInjection;

static IPassageWarden<TPassage> Resolve<TPassage>(TPassage passage, Dictionary<Type, Type> dict,
    IServiceProvider serviceProvider) where TPassage : IPassage
{
    return serviceProvider.GetService<IPassageWarden<TPassage>>();
}


static IPassageWarden<IPassage<T>, T> Resolve2<T>(IPassage<T> passage, IServiceProvider serviceProvider)
{
    var passageType = passage.GetType();
    var outcomeType = typeof(T);
    var wardenType = typeof(IPassageWarden<,>).MakeGenericType(passageType, outcomeType);
    var warden = serviceProvider.GetService(wardenType);

    var wrapperType = typeof(PassageWardenWrapper<,>).MakeGenericType(passageType, outcomeType);
    var wrapper = (IPassageWarden<IPassage<T>,T>) Activator.CreateInstance(wrapperType, warden);
    return wrapper;
}

var serviceCollection = new ServiceCollection()
    .Scan(scan =>
        scan.FromAssemblyOf<Program>()
            .AddClasses(c => c.AssignableTo(typeof(IPassageWarden<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()

            .AddClasses(c => c.AssignableTo(typeof(IPassageWarden<,>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

var serviceProvider = serviceCollection.BuildServiceProvider();

var passages = Assembly.GetAssembly(typeof(Program))!
    .GetTypes()
    .Where(t => !t.IsAbstract)
    .Where(t => t.IsClass)
    .Where(t => t.GetInterfaces()
        .Any(w =>
            (!w.IsGenericType && w == typeof(IPassage)) ||
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassage<>))))
    .ToList();

List<(Type concreteHandlerType, Type handlerType)> passageHandlers = Assembly.GetAssembly(typeof(Program))!
    .GetTypes()
    .Where(t => !t.IsAbstract)
    .Where(t => t.IsClass)
    .Where(t => t.GetInterfaces()
        .Any(w =>
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassageWarden<>)) ||
            (w.IsGenericType && w.GetGenericTypeDefinition() == typeof(IPassageWarden<,>))))
    .Select(s => (handlerType: s,
        passageType: s.GetInterfaces().SingleOrDefault(w => w.IsGenericType &&
                                                  (w.GetGenericTypeDefinition() == typeof(IPassageWarden<>) ||
                                                   w.GetGenericTypeDefinition() == typeof(IPassageWarden<,>)))))
    .Where(w  => w.passageType != null)
    .ToList();

var dict = new Dictionary<Type, Type>();
var objs = new List<object>();

foreach (var passageHandler in passageHandlers)
{
    var concreteHandlerType = passageHandler.concreteHandlerType;
    var handlerType = passageHandler.handlerType;

    var types = handlerType.GetGenericTypeDefinition().GetGenericArguments();
    dict.Add(handlerType.GetGenericArguments()[0], handlerType);

    var o = serviceProvider.GetService(handlerType);
    objs.Add(o);
}


var t1 = new TestPassage();
var t2 = new TestIntPassage();

var h1 = Resolve(t1, dict, serviceProvider);
var h2 =  Resolve2(t2, serviceProvider);




await (h1?.Attend(t1) ?? Task.CompletedTask);
await (h2?.Attend(t2) ?? Task.CompletedTask);