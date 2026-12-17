namespace checksum.tests
{
    using System.Collections.Generic;
    using System.IO;
    using FluentAssertions;
    using infrastructure.commandline;

    public class OptionSetSpecs
    {
        public abstract class OptionSetSpecsBase : TinySpec
        {
            protected OptionSet optionSet;
            protected string file;
            protected string hashType;
            protected bool help;
            protected List<string> extras;

            public override void Context()
            {
                optionSet = new OptionSet()
                    .Add("?|help|h", "Prints out the options.", option => help = option != null)
                    .Add("f=|file=", "The name of the file.", option => file = option)
                    .Add("t=|type=|hashtype=", "The type of the hash.", option => hashType = option);
            }
        }

        [ConcernFor("OptionSet")]
        public class when_a_value_is_given_with_an_equals_sign : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "-f=a.txt" });
            }

            [Fact]
            public void should_set_the_value()
            {
                file.Should().Be("a.txt");
            }

            [Fact]
            public void should_not_leave_anything_over()
            {
                extras.Should().BeEmpty();
            }
        }

        [ConcernFor("OptionSet")]
        public class when_a_value_is_given_with_the_long_name : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "--file=a.txt", "--hashtype=sha256" });
            }

            [Fact]
            public void should_set_the_file()
            {
                file.Should().Be("a.txt");
            }

            [Fact]
            public void should_set_the_type_through_its_alias()
            {
                hashType.Should().Be("sha256");
            }
        }

        [ConcernFor("OptionSet")]
        public class when_a_value_is_given_as_a_separate_argument : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "-f", "a.txt" });
            }

            [Fact]
            public void should_use_the_next_argument_as_the_value()
            {
                file.Should().Be("a.txt");
            }
        }

        [ConcernFor("OptionSet")]
        public class when_an_argument_is_not_an_option : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "a.txt", "-t=sha1" });
            }

            [Fact]
            public void should_return_it_as_an_extra_argument()
            {
                extras.Should().Equal(new[] { "a.txt" });
            }

            [Fact]
            public void should_still_set_the_options_around_it()
            {
                hashType.Should().Be("sha1");
            }
        }

        [ConcernFor("OptionSet")]
        public class when_an_option_is_not_known : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "--bogus" });
            }

            [Fact]
            public void should_return_it_as_an_extra_argument()
            {
                extras.Should().Equal(new[] { "--bogus" });
            }
        }

        [ConcernFor("OptionSet")]
        public class when_a_flag_is_given : OptionSetSpecsBase
        {
            public override void Because()
            {
                extras = optionSet.Parse(new[] { "-h" });
            }

            [Fact]
            public void should_set_the_flag()
            {
                help.Should().BeTrue();
            }
        }

        [ConcernFor("OptionSet")]
        public class when_a_value_is_missing : OptionSetSpecsBase
        {
            private OptionException exception;

            public override void Because()
            {
                try
                {
                    optionSet.Parse(new[] { "-f" });
                }
                catch (OptionException ex)
                {
                    exception = ex;
                }
            }

            [Fact]
            public void should_throw_an_option_exception()
            {
                exception.Should().NotBeNull();
            }

            [Fact]
            public void should_name_the_option_that_is_missing_its_value()
            {
                exception.OptionName.Should().Be("-f");
            }
        }

        [ConcernFor("OptionSet")]
        public class when_writing_the_option_descriptions : OptionSetSpecsBase
        {
            private string descriptions;

            public override void Because()
            {
                using (var writer = new StringWriter())
                {
                    optionSet.WriteOptionDescriptions(writer);
                    descriptions = writer.ToString();
                }
            }

            [Fact]
            public void should_list_each_option_with_its_description()
            {
                descriptions.Should().Contain("--file=VALUE");
                descriptions.Should().Contain("The name of the file.");
                descriptions.Should().Contain("Prints out the options.");
            }
        }
    }
}