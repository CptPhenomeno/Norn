// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Reflection;
using Huginn.Test.testClasses;
using Huginn.Core;
using Microsoft.Extensions.DependencyInjection;

var serviceCollection = new ServiceCollection();
serviceCollection.AddOracle([Assembly.GetExecutingAssembly()]);
var serviceProvider = serviceCollection.BuildServiceProvider();


var t1 = new TestRune();
var t2 = new TestIntRequest();
var oracle = serviceProvider.GetService<IOracle>();



await (oracle.Consult(t1) ?? Task.CompletedTask);
await (oracle.Consult(t2) ?? Task.CompletedTask);