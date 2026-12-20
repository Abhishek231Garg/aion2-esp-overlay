using System.Numerics;
using Aion2EspOverlay.Core.Config;
using Aion2EspOverlay.Core.Models;
using Aion2EspOverlay.Core.Processors;
using Aion2EspOverlay.Core.Services;
using Xunit;

namespace Aion2EspOverlay.Tests;

public class ProjectionProcessorTests
{
    private static ViewMatrix IdentityMatrix()
    {
        var m = new ViewMatrix();
        m.Update(new float[]
        {
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        });
        return m;
    }

    [Fact]
    public void Project_WithEntityInsideFrustum_ProducesBox()
    {
        var processor = new ProjectionProcessor(IdentityMatrix());
        var cfg = new EspConfig { DrawNpcs = true, DrawItems = true };
        var entities = new[]
        {
            new EntitySnapshot(0x1000, 1, EntityKind.Player, "Tester",
                new Vector3(0.2f, 0.0f, 0.5f