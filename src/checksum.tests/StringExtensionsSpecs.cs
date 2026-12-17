namespace checksum.tests
{
    using FluentAssertions;

    public class StringExtensionsSpecs
    {
        public abstract class StringExtensionsSpecsBase : TinySpec
        {
            protected string result;

            public override void Context() { }
        }

        [ConcernFor("StringExtensions")]
        public class when_lowering_a_mixed_case_string : StringExtensionsSpecsBase
        {
            public override void Because()
            {
                result = "MiXeD123".ToLowerSafe();
            }

            [Fact]
            public void should_return_the_lower_case_string()
            {
                result.Should().Be("mixed123");
            }
        }

        [ConcernFor("StringExtensions")]
        public class when_lowering_a_null_string : StringExtensionsSpecsBase
        {
            public override void Because()
            {
                result = ((string)null).ToLowerSafe();
            }

            [Fact]
            public void should_return_null()
            {
                result.Should().BeNull();
            }
        }

        [ConcernFor("StringExtensions")]
        public class when_lowering_an_empty_string : StringExtensionsSpecsBase
        {
            public override void Because()
            {
                result = string.Empty.ToLowerSafe();
            }

            [Fact]
            public void should_return_an_empty_string()
            {
                result.Should().BeEmpty();
            }
        }

        [ConcernFor("StringExtensions")]
        public class when_lowering_a_string_of_only_whitespace : StringExtensionsSpecsBase
        {
            public override void Because()
            {
                result = "   ".ToLowerSafe();
            }

            [Fact]
            public void should_return_the_whitespace_unchanged()
            {
                result.Should().Be("   ");
            }
        }
    }
}