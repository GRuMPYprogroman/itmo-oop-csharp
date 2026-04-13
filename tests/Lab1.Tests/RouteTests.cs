using System.Collections.ObjectModel;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteTests
{
    private const double _mass = 1000;
    private const double _max_force = 500000;
    private const double _accuracy = 1;
    private const double _max_route_speed = 150;
    private const double _max_station_speed = 100;

    private readonly Train train = new Train(new Mass() { Magnitude = _mass }, _max_force, _accuracy);

    [Fact]
    public void TryPassSegments_ShouldReturnSuccess_WhenTrainSpeedIsLesserThanRouteSpeed()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(90, 30000),
            new SimpleStretch(100),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.Success>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnTrainSpeedExceedsLimit_WhenTrainSpeedIsGreaterThanRouteSpeed()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(1250, 50000),
            new SimpleStretch(1000),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.TrainSpeedExceedsLimit>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnSuccess_WhenTrainSpeedIsLesserThanRouteAndStationSpeed()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(4, 5000),
            new SimpleStretch(5),
            new Station(_max_station_speed, 0, 5, 30),
            new SimpleStretch(10),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.Success>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnTrainSpeedExceedsLimit_WhenTrainSpeedIsGreaterThanStationSpeed()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(1, 500000),
            new Station(_max_station_speed, 0, 5, 30),
            new SimpleStretch(5),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.TrainSpeedExceedsLimit>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnTrainSpeedExceedsLimit_WhenTrainSpeedIsLesserThanStationButGreaterThanRouteSpeed()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(1, 70000),
            new SimpleStretch(1),
            new Station(_max_route_speed, 0, 5, 30),
            new SimpleStretch(5),
        };

        var route = new Route(segments, _max_station_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.TrainSpeedExceedsLimit>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnSuccess_WhenSpeedFirstGreaterThenLesserThanLimits()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new ForceStretch(1, 70000),
            new SimpleStretch(1),
            new ForceStretch(1, -120000),
            new Station(_max_route_speed, 0, 5, 30),
            new SimpleStretch(1),
            new ForceStretch(1, 80000),
            new SimpleStretch(1),
            new ForceStretch(1, -100000),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.Success>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnFailedCalculatingTime_WhenNoInitialForceApplied()
    {
        // Arrange
        var segments = new Collection<ISegment>()
        {
            new SimpleStretch(100),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.FailedCalculatingTime>(result);
    }

    [Fact]
    public void TryPassSegments_ShouldReturnFailedCalculatingTime_WhenForceRouteIsNotBalanced()
    {
        // Arrange
        const int lengthX = 50;
        const double forceY = 1000;

        var segments = new Collection<ISegment>()
        {
            new ForceStretch(lengthX, forceY),
            new ForceStretch(lengthX, -2 * forceY),
        };

        var route = new Route(segments, _max_route_speed, train);

        // Act
        PassSegmentResult result = route.TryPassSegments();

        // Assert
        Assert.IsType<PassSegmentResult.FailedCalculatingTime>(result);
    }
}