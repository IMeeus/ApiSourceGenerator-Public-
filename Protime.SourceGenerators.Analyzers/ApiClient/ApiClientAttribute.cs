using System;

namespace Protime.SourceGenerators.Analyzers.ApiClient
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class ApiClientAttribute<T> : Attribute
    { }
}