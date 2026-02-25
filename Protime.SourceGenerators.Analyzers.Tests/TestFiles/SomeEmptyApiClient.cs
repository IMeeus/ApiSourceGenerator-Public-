using Protime.SourceGenerators.Analyzers.ApiClient;

namespace Protime.SourceGenerators.Analyzers.Tests.TestFiles
{
    public interface ISomeEmptyApiClient { }

    [ApiClient<ISomeEmptyApiClient>]
    public partial class SomeEmptyApiClient;
}
