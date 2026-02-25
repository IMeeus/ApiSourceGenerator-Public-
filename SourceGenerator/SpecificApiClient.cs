using Protime.SourceGenerators.Analyzers.ApiClient;

namespace SourceGenerator
{
    public interface ISpecificApiClient
    {
        public void HelloWorld(string x);
    }

    [ApiClient<ISpecificApiClient>]
    public partial class SpecificApiClient;
}