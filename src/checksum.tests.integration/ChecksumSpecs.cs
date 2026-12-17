namespace checksum.tests.integration
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Reflection;
    using System.Text;
    using FluentAssertions;
    using NUnit.Framework;

    // These specs describe what checksum.exe does today, by running it as a process.
    // They are characterization tests: they pin the current behavior so that it can be
    // compared after the move to a newer .NET.
    public class ChecksumSpecs
    {
        // The file content is "hello", with no line ending.
        private const string FileContent = "hello";
        private const string Md5OfContent = "5D41402ABC4B2A76B9719D911017C592";
        private const string Sha1OfContent = "AAF4C61DDCC5E8A2DABEDE0F3B482CD9AEA9434D";
        private const string Sha256OfContent = "2CF24DBA5FB0A30E26E83B2AC5B9E29E1B161E5C1FA7425E73043362938B9824";
        private const string Sha512OfContent = "9B71D224BD62F3785D96D46AD3EA3D73319BFBC2890CAADAE2DFF72519673CA72323C3D99BA5C11D7C7ACC6E14B8C5DA0C4663475C2E5C3ADEF46F73BCDEC043";

        public abstract class ChecksumSpecsBase : TinySpec
        {
            protected string workDirectory;
            protected string filePath;
            protected int exitCode;
            protected string standardOutput;
            protected string standardError;

            public override void Context()
            {
                var checksumExecutable = ChecksumExecutable();

                // A Debug build waits for a key press and prints extra lines, so the specs only describe
                // the Release and ReleaseOfficial builds.
                var debuggable = Assembly.LoadFrom(checksumExecutable).GetCustomAttribute<DebuggableAttribute>();
                if (debuggable != null && debuggable.IsJITOptimizerDisabled)
                {
                    Assert.Ignore("These specs run checksum.exe, and a Debug build of it waits for a key press.");
                }

                workDirectory = Path.Combine(Path.GetTempPath(), "checksum-tests-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(workDirectory);
                filePath = Path.Combine(workDirectory, "sample.txt");
                File.WriteAllBytes(filePath, Encoding.ASCII.GetBytes(FileContent));
            }

            public override void AfterObservations()
            {
                if (workDirectory != null && Directory.Exists(workDirectory))
                {
                    Directory.Delete(workDirectory, recursive: true);
                }
            }

            protected static string ChecksumExecutable()
            {
                return Path.Combine(TestContext.CurrentContext.TestDirectory, "checksum.exe");
            }

            protected void run_checksum(params string[] arguments)
            {
                var startInfo = new ProcessStartInfo(ChecksumExecutable())
                {
                    Arguments = string.Join(" ", Array.ConvertAll(arguments, quote_if_needed)),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };

                using (var process = Process.Start(startInfo))
                {
                    process.StandardInput.Close();
                    var output = process.StandardOutput.ReadToEndAsync();
                    var error = process.StandardError.ReadToEndAsync();
                    process.WaitForExit();

                    exitCode = process.ExitCode;
                    standardOutput = output.Result;
                    standardError = error.Result;
                }
            }

            private static string quote_if_needed(string argument)
            {
                return argument.IndexOf(' ') >= 0 ? "\"" + argument + "\"" : argument;
            }
        }

        [ConcernFor("Hashing")]
        public class when_hashing_a_file_without_options : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath);
            }

            [Fact]
            public void should_print_the_md5_hash_in_upper_case_hex()
            {
                standardOutput.Trim().Should().Be(Md5OfContent);
            }

            [Fact]
            public void should_exit_with_zero()
            {
                exitCode.Should().Be(0);
            }
        }

        [ConcernFor("Hashing")]
        public class when_the_file_is_given_with_the_file_option : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum("-f=" + filePath);
            }

            [Fact]
            public void should_print_the_md5_hash()
            {
                standardOutput.Trim().Should().Be(Md5OfContent);
            }
        }

        [ConcernFor("Hashing")]
        public class when_hashing_with_sha1 : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-t=sha1");
            }

            [Fact]
            public void should_print_the_sha1_hash()
            {
                standardOutput.Trim().Should().Be(Sha1OfContent);
            }
        }

        [ConcernFor("Hashing")]
        public class when_hashing_with_an_upper_case_sha256_type : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-t=SHA256");
            }

            [Fact]
            public void should_print_the_sha256_hash()
            {
                standardOutput.Trim().Should().Be(Sha256OfContent);
            }
        }

        [ConcernFor("Hashing")]
        public class when_hashing_with_the_hashtype_option_and_sha512 : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "--hashtype=sha512");
            }

            [Fact]
            public void should_print_the_sha512_hash()
            {
                standardOutput.Trim().Should().Be(Sha512OfContent);
            }
        }

        [ConcernFor("Hashing")]
        public class when_hashing_with_an_unknown_type : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-t=whirlpool");
            }

            [Fact]
            public void should_fall_back_to_the_md5_hash()
            {
                standardOutput.Trim().Should().Be(Md5OfContent);
            }

            [Fact]
            public void should_exit_with_zero()
            {
                exitCode.Should().Be(0);
            }
        }

        [ConcernFor("Checking")]
        public class when_checking_a_matching_hash_in_lower_case : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-c=" + Md5OfContent.ToLowerInvariant());
            }

            [Fact]
            public void should_report_that_the_hashes_match()
            {
                standardOutput.Trim().Should().Be("Hashes match.");
            }

            [Fact]
            public void should_exit_with_zero()
            {
                exitCode.Should().Be(0);
            }
        }

        [ConcernFor("Checking")]
        public class when_checking_a_sha256_hash_without_a_type : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-c=" + Sha256OfContent);
            }

            [Fact]
            public void should_work_out_the_type_from_the_length_and_report_a_match()
            {
                standardOutput.Trim().Should().Be("Hashes match.");
            }

            [Fact]
            public void should_exit_with_zero()
            {
                exitCode.Should().Be(0);
            }
        }

        [ConcernFor("Checking")]
        public class when_checking_a_hash_that_does_not_match : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum(filePath, "-c=00000000000000000000000000000000");
            }

            [Fact]
            public void should_report_the_actual_hash()
            {
                standardOutput.Trim().Should().Be("Error - hashes do not match. Actual value was '" + Md5OfContent + "'.");
            }

            [Fact]
            public void should_exit_with_one()
            {
                exitCode.Should().Be(1);
            }
        }

        [ConcernFor("Missing file")]
        public class when_the_file_does_not_exist : ChecksumSpecsBase
        {
            private string missingFilePath;

            public override void Because()
            {
                missingFilePath = Path.Combine(workDirectory, "missing.txt");
                run_checksum(missingFilePath);
            }

            [Fact]
            public void should_say_the_file_does_not_exist()
            {
                standardOutput.Trim().Should().Be("File '" + missingFilePath + "' doesn't exist.");
            }

            [Fact]
            public void should_exit_with_one()
            {
                exitCode.Should().Be(1);
            }
        }

        [ConcernFor("Help")]
        public class when_no_arguments_are_given : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum();
            }

            [Fact]
            public void should_print_the_usage_text()
            {
                standardOutput.Should().StartWith("checksum - File CheckSum Validator - Apache v2");
                standardOutput.Should().Contain("== Synopsis ==");
            }

            [Fact]
            public void should_print_the_option_descriptions_to_standard_error()
            {
                standardError.Should().Contain("--hashtype=VALUE");
                standardError.Should().Contain("--check=VALUE");
            }

            [Fact]
            public void should_exit_with_minus_one()
            {
                exitCode.Should().Be(-1);
            }
        }

        [ConcernFor("Help")]
        public class when_help_is_requested : ChecksumSpecsBase
        {
            public override void Because()
            {
                run_checksum("--help");
            }

            [Fact]
            public void should_print_the_usage_text()
            {
                standardOutput.Should().StartWith("checksum - File CheckSum Validator - Apache v2");
            }

            [Fact]
            public void should_exit_with_minus_one()
            {
                exitCode.Should().Be(-1);
            }
        }
    }
}