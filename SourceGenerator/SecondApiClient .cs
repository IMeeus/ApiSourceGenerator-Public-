using Protime.SourceGenerators.Analyzers.ApiClient;

namespace SourceGenerator
{
    public interface ISecondApiClient
    {
        public void HelloWorld(string x, int secondParam);
    }

    [ApiClient<ISecondApiClient>]
    public partial class SecondApiClient;
}
