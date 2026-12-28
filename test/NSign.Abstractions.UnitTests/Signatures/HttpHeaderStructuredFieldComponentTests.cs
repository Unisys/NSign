using Moq;
using Xunit;

namespace NSign.Signatures
{
    public sealed class HttpHeaderStructuredFieldComponentTests
    {
        private readonly HttpHeaderStructuredFieldComponent component =
            new("X-Unit-Test");

        [Fact]
        public void ComponentTypeIsHttpHeader()
        {
            Assert.Equal(SignatureComponentType.HttpHeader, component.Type);
        }

        [Fact]
        public void ComponentNameIsNormalized()
        {
            Assert.Equal("x-unit-test", component.ComponentName);
        }

        [Fact]
        public void ToStringWorks()
        {
            Assert.Equal("x-unit-test;sf", component.ToString());
        }

        [Fact]
        public void AcceptCallsVisitor()
        {
            Mock<ISignatureComponentVisitor> mockVisitor = new(MockBehavior.Strict);

            mockVisitor.Setup(v => v.Visit(It.Is<HttpHeaderStructuredFieldComponent>(c => c == component)));

            component.Accept(mockVisitor.Object);

            mockVisitor.Verify(v => v.Visit(It.IsAny<HttpHeaderStructuredFieldComponent>()), Times.Once);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CtorPassesBindRequest(bool bindRequest)
        {
            HttpHeaderComponent comp = new("blah", bindRequest);
            Assert.Equal(bindRequest, comp.BindRequest);
        }

        [Fact]
        public void EqualsWorks()
        {
            HttpHeaderStructuredFieldComponent c1 = new("X-Unit-Test");
            HttpHeaderStructuredFieldComponent c2 = new("x-Foo");
            HttpHeaderStructuredFieldComponent c3 = new("x-Unit-Test");
            HttpHeaderStructuredFieldComponent c4 = new("x-Unit-Test", bindRequest: true);
            HttpHeaderComponent c5 = new("X-Unit-Test");

            Assert.True(component.Equals(c1));
            Assert.True(component.Equals((object)c1));
            Assert.True(c1.Equals(component));
            Assert.True(c1.Equals((object)component));
            Assert.False(component.Equals(c2));
            Assert.False(component.Equals((object)c2));
            Assert.True(component.Equals(c3));
            Assert.True(component.Equals((object)c3));
            Assert.False(component.Equals(c4));
            Assert.False(component.Equals((object)c4));
            Assert.False(component.Equals(c5));
            Assert.False(component.Equals((object)c5));

            Assert.False(c1.Equals((object?)null));
            Assert.False(c1.Equals(null));
            Assert.False(c1!.Equals(new object()));

            Assert.True(component.Equals(component));
            Assert.True(component.Equals((object)component));
        }
    }
}
