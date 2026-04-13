using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class CommandParserTests
{
    [Fact]
    public void TryParse_ShouldReturnConnectCommand_WhenGivenRelativeAddressAndModeFlag()
    {
        // Arrange
        var parser = new CommandParser();

        // Act
        ParsedCommand? parsed = parser.Parse("connect /data/root -m local");

        // Assert
        Assert.NotNull(parsed);
        Assert.Equal("connect", parsed?.Verb);
        Assert.Null(parsed?.SubVerb);
        Assert.NotNull(parsed?.Positionals);
        Assert.Single(parsed?.Positionals);
        Assert.Equal("/data/root", parsed?.Positionals[0]);
        Assert.Equal("local", parsed?.GetFlagValue("m"));
    }

    [Fact]
    public void TryParse_ShouldReturnTreeListCommand_WhenGivenDepthFlag()
    {
        // Arrange
        var parser = new CommandParser();

        // Act
        ParsedCommand? parsed = parser.Parse("tree list -d 3");

        // Assert
        Assert.Equal("tree", parsed?.Verb);
        Assert.Equal("list", parsed?.SubVerb);
        Assert.Empty(parsed?.Positionals);
        Assert.Equal("3", parsed?.GetFlagValue("d"));
    }

    [Fact]
    public void TryParse_ShouldReturnFileMoveCommand_WhenGivenTwoPositionals()
    {
        // Arrange
        var parser = new CommandParser();

        // Act
        ParsedCommand? parsed = parser.Parse("file move /from.txt /dest");

        // Assert
        Assert.Equal("file", parsed?.Verb);
        Assert.Equal("move", parsed?.SubVerb);
        Assert.Equal(2, parsed?.Positionals.Count);
        Assert.Equal("/from.txt", parsed?.Positionals[0]);
        Assert.Equal("/dest", parsed?.Positionals[1]);
    }
}