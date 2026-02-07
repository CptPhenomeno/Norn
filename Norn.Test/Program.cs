// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Norn.Core;
using Norn.Test.testClasses;

var serviceCollection = new ServiceCollection();
serviceCollection.AddOracle([Assembly.GetExecutingAssembly()]);
var serviceProvider = serviceCollection.BuildServiceProvider();


var t1 = new TestFate();
var t2 = new TestIntRequest();
var oracle = serviceProvider.GetService<INorn>();



await (oracle.WeaveFate(t1) ?? Task.CompletedTask);
await (oracle.WeaveFate(t2) ?? Task.CompletedTask);