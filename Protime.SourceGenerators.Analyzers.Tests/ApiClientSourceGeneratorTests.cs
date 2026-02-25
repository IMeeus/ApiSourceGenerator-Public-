using Protime.SourceGenerators.Analyzers.ApiClient;
using System.Threading.Tasks;

namespace Protime.SourceGenerators.Analyzers.Tests
{
    public class ApiClientSourceGeneratorTests
    {
        private readonly SGVerifier _sgVerifier;

        public ApiClientSourceGeneratorTests()
        {
            _sgVerifier = new SGVerifier(new ApiClientSourceGenerator());
        }

        [Fact]
        public async Task WorkForANormalUseCase()
        {
            await _sgVerifier.Verify("SomeApiClient.cs");
        }

        [Fact]
        public async Task WorkForAnApiClientWithoutMethods()
        {
            await _sgVerifier.Verify("SomeEmptyApiClient.cs");
        }
    }
}