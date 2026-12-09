
using Xunit;

namespace Daily.IntegrationTests;

[CollectionDefinition("Integration Tests")]
public class IntegrationCollection : ICollectionFixture<TestInfrastructureFixture>;
