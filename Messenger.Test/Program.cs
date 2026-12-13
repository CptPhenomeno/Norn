// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Messenger;
using Messenger.Test.testClasses;

var serviceCollection = new ServiceCollection();
serviceCollection.AddMessenger([Assembly.GetExecutingAssembly()]);
var serviceProvider = serviceCollection.BuildServiceProvider();


var t1 = new TestFate();
var t2 = new TestIntRequest();
var dispatcher = serviceProvider.GetService<IDispatcher>();



await (dispatcher.WeaveFate(t1) ?? Task.CompletedTask);
await (dispatcher.WeaveFate(t2) ?? Task.CompletedTask);