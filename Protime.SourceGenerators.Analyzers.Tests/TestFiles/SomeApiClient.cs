using Protime.SourceGenerators.Analyzers.ApiClient;

namespace Protime.SourceGenerators.Analyzers.Tests.TestFiles
{
    public interface ISomeApiClient
    {
        public void HelloWorld();
    }

    [ApiClient<ISomeApiClient>]
    public partial class SomeApiClient;
}
