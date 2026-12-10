using Du.Ais.CallIngress.LogicAppCode;
using Xunit;

namespace Du.Ais.CallIngress.LogicAppCode.UnitTests;

public class PlaceholderTests
{
    [Fact]
    public void Name_GivenNothing_ShouldBeCallIngress()
    {
        // Arrange

        // Act
        var name = Placeholder.Name;

        // Assert
        Assert.Equal("call-ingress", name);
    }
}
