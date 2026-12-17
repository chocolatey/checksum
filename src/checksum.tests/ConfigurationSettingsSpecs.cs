namespace checksum.tests
{
    using FluentAssertions;
    using infrastructure.configuration;

    public class ConfigurationSettingsSpecs
    {
        [ConcernFor("ConfigurationSettings")]
        public class when_creating_default_configuration_settings : TinySpec
        {
            private ConfigurationSettings configuration;

            public override void Context() { }

            public override void Because()
            {
                configuration = new ConfigurationSettings();
            }

            [Fact]
            public void should_not_have_a_file_path()
            {
                configuration.FilePath.Should().BeNull();
            }

            [Fact]
            public void should_not_have_a_hash_type()
            {
                configuration.HashType.Should().BeNull();
            }

            [Fact]
            public void should_not_have_a_hash_to_check()
            {
                configuration.HashToCheck.Should().BeNull();
            }
        }
    }
}