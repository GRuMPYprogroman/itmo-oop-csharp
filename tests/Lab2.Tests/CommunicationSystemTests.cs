// using NSubstitute;

using Itmo.ObjectOrientedProgramming.Lab2.Adressees;
using Itmo.ObjectOrientedProgramming.Lab2.External;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class CommunicationSystemTests
{
    [Fact]
    public void TryCheckStatus_ShouldReturnNotMarked_WhenMessageReceivedButNotMarked()
    {
        // Arrange
        var user = new User(new Dictionary<Message, MessageStatus>()) { Name = "testUser" };
        var message = new Message("TestHeader", "TestBody", MessageLevel.Low);

        user.ReceiveMessage(message);

        // Act
        CheckStatusResults result = user.CheckStatus(message);

        // Assert
        Assert.IsType<CheckStatusResults.IsNotMarked>(result);
    }

    [Fact]
    public void TryCheckStatus_ShouldReturnMarked_WhenMessageReceivedAndMarked()
    {
        // Arrange
        var user = new User(new Dictionary<Message, MessageStatus>()) { Name = "testUser" };
        var message = new Message("TestHeader", "TestBody", MessageLevel.Low);

        user.ReceiveMessage(message);
        user.MarkRead(message);

        // Act
        CheckStatusResults result = user.CheckStatus(message);

        // Assert
        Assert.IsType<CheckStatusResults.IsAlreadyMarked>(result);
    }

    [Fact]
    public void TryMarkRead_ShouldReturnMessageAlreadyMarked_WhenMarkingAlreadyMarkedMessage()
    {
        // Arrange
        var user = new User(new Dictionary<Message, MessageStatus>()) { Name = "testUser" };
        var message = new Message("TestHeader", "TestBody", MessageLevel.Low);

        user.ReceiveMessage(message);
        user.MarkRead(message);

        // Act
        MarkReadResults result = user.MarkRead(message);

        // Assert
        Assert.IsType<MarkReadResults.MessageAlreadyMarked>(result);
    }

    [Fact]
    public void TryAcceptMessage_ShouldReturnLevelCheckFailed_WhenMessageLevelLowerThenMinimum()
    {
        // Arrange
        IAdressee mockAdressee = Substitute.For<IAdressee>();

        var message = new Message("TestHeader", "TestBody", MessageLevel.Low);

        mockAdressee.AcceptMessage(message).Returns(new MessageProcessingResult.Accepted());

        var filterDecorator = new AdresseeFilterProxy(mockAdressee, MessageLevel.Default);

        // Act
        MessageProcessingResult processingResult = filterDecorator.AcceptMessage(message);

        // Assert
        Assert.IsType<MessageProcessingResult.Rejected>(processingResult);
    }

    [Fact]
    public void TryLogUserAdressee_ShouldLogOneTime_WhenMessageBodyIsPassed()
    {
        // Arrange
        User mockUser = Substitute.For<User>(new Dictionary<Message, MessageStatus>());
        ILogger mockLogger = Substitute.For<ILogger>();

        var adressee = new UserAdressee(mockUser);
        var adresseeLogerDecorator = new LoggingAdresseeDecorator(adressee, mockLogger);
        var message = new Message("Header", "Body", MessageLevel.Low);

        // Act
        adresseeLogerDecorator.AcceptMessage(message);

        // Assert
        mockLogger.Received(1).Log(": " + message.Body);
    }

    [Fact]
    public void TrySaveMessage_ShouldArchiveSuccessfully_WhenMessageIsPassed()
    {
        // Arrange
        var message = new Message("Header", "Body", MessageLevel.Low);

        Archivator mockArchivator = Substitute.For<Archivator>();

        var adressee = new ArchivatorAdressee("TestArchivator", mockArchivator);

        // Act
        adressee.AcceptMessage(message);

        // Assert
        mockArchivator.Received(1).Archive(message);
    }

    [Fact]
    public void TrySendMessageToGroup_ShouldGiveUserMessageOneTime_WhenOneOfTheAdresseesHasFilter()
    {
        // Arrange
        User mockUser = Substitute.For<User>(new Dictionary<Message, MessageStatus>());
        ILogger mockLogger = Substitute.For<ILogger>();

        var adressee1 = new UserAdressee(mockUser);
        var adressee2 = new UserAdressee(mockUser);

        var filterDecorator = new AdresseeFilterProxy(adressee2, MessageLevel.Default);

        var groupAdressee = new GroupAdressee("testGroup", [adressee1, filterDecorator]);

        var message = new Message("Header", "Body", MessageLevel.Low);

        // Act
        groupAdressee.AcceptMessage(message);

        // Assert
        mockUser.Received(1).ReceiveMessage(message);
    }
}