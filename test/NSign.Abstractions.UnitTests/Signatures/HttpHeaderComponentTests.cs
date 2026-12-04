using Moq;
using Xunit;

namespace NSign.Signatures
{
    public sealed class HttpHeaderComponentTests
    {
        private readonly HttpHeaderComponent header = new("x-My-HttpHeader");

        [Fact]
        public void ComponentTypeIsHttpHeader()
        {
            Assert.Equal(SignatureComponentType.HttpHeader, header.Type);
        }

        [Fact]
        public void ComponentNameIsNormalized()
        {
            Assert.Equal("x-my-httpheader", header.ComponentName);
        }

        [Fact]
        public void AcceptCallsVisitor()
        {
            Mock<ISignatureComponentVisitor> mockVisitor = new(MockBehavior.Strict);

            mockVisitor.Setup(v => v.Visit(It.Is<HttpHeaderComponent>(c => c == header)));

            header.Accept(mockVisitor.Object);

            mockVisitor.Verify(v => v.Visit(It.IsAny<HttpHeaderComponent>()), Times.Once);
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
            HttpHeaderStructuredFieldComponent sf = new("x-My-HttpHeader");
            HttpHeaderDictionaryStructuredComponent dict = new("x-My-HttpHeader", "key1");

            Assert.False(header.Equals(sf));
            Assert.False(header.Equals((object)sf));
            Assert.False(header.Equals(dict));
            Assert.False(header.Equals((object)dict));
            Assert.False(sf.Equals(dict));
            Assert.False(sf.Equals((object)dict));
        }
    }
}
