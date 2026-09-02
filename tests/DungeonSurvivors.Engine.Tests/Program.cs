using DungeonSurvivors.Engine.Tests;

// Narrow phase — shape math, no ECS involved.
Test.Run("collision: separate circles miss", Collision2DTests.SeparateCirclesDoNotCollide);
Test.Run("collision: touching exactly is not an overlap", Collision2DTests.TouchingExactlyIsNotAnOverlap);
Test.Run("collision: reports penetration and normal", Collision2DTests.ReportsPenetrationAndNormalOnOverlap);
Test.Run("collision: normal is unit length", Collision2DTests.NormalIsUnitLength);
Test.Run("collision: swapping operands flips the normal", Collision2DTests.SwappingOperandsFlipsTheNormal);
Test.Run("collision: coincident centers stay finite", Collision2DTests.CoincidentCentersStayFinite);
Test.Run("collision: zero-radius circles never collide", Collision2DTests.ZeroRadiusCirclesNeverCollide);
Test.Run("collision: separating by penetration leaves them touching", Collision2DTests.SeparatingByPenetrationLeavesThemTouching);

// Solver — separation, mass, filtering, and the grid it gets its pairs from.
Test.Run("solver: dynamic pair ends up almost touching", CollisionSystemTests.DynamicPairEndsUpAlmostTouching);
Test.Run("solver: separate bodies are left alone", CollisionSystemTests.SeparateBodiesAreLeftAlone);
Test.Run("solver: static body does not move", CollisionSystemTests.StaticBodyDoesNotMove);
Test.Run("solver: two statics are left overlapping", CollisionSystemTests.TwoStaticsAreLeftOverlapping);
Test.Run("solver: heavier body moves less", CollisionSystemTests.HeavierBodyMovesLess);
Test.Run("solver: head-on impact exchanges velocity", CollisionSystemTests.HeadOnImpactExchangesVelocity);
Test.Run("solver: sensor reports without separating", CollisionSystemTests.SensorReportsWithoutSeparating);
Test.Run("solver: filter suppresses separation but not reporting", CollisionSystemTests.FilterSuppressesSeparationButNotReporting);
Test.Run("solver: contact carries normal and depth", CollisionSystemTests.ContactCarriesNormalAndDepth);
Test.Run("solver: bodies in adjacent cells still collide", CollisionSystemTests.BodiesInAdjacentCellsStillCollide);
Test.Run("solver: grid matches exhaustive search", CollisionSystemTests.GridFindsTheSameContactsAsExhaustiveSearch);
Test.Run("solver: entities without a collider are ignored", CollisionSystemTests.EntitiesWithoutColliderAreIgnored);

// Usuwanie bytow w reakcji na kontakt.
Test.Run("lifetime: destroyed body leaves the simulation", CollisionSystemTests.DestroyedBodyLeavesTheSimulation);
Test.Run("lifetime: contact handles go stale when the entity dies", CollisionSystemTests.ContactHandlesGoStaleWhenTheEntityDies);
Test.Run("lifetime: recycled id does not revive a stale handle", CollisionSystemTests.RecycledIdDoesNotRevivceAStaleHandle);

// Deferred structural changes — the buffer that keeps spawning and dying safe
// while a query is walking the tables.
Test.Run("commands: recorded entity appears only on playback", EntityCommandBufferTests.RecordedEntityDoesNotExistUntilPlayback);
Test.Run("commands: playback applies every component", EntityCommandBufferTests.PlaybackAppliesEveryRecordedComponent);
Test.Run("commands: destroy is deferred", EntityCommandBufferTests.DestroyIsDeferredUntilPlayback);
Test.Run("commands: destroying from inside a query misses nobody", EntityCommandBufferTests.DestroyingFromInsideAQueryMissesNobody);
Test.Run("commands: spawning from inside a query is safe", EntityCommandBufferTests.SpawningFromInsideAQueryIsSafe);
Test.Run("commands: destroying twice is harmless", EntityCommandBufferTests.DestroyingTheSameEntityTwiceIsHarmless);
Test.Run("commands: playback empties the buffer", EntityCommandBufferTests.PlaybackEmptiesTheBuffer);

// Tile maps — the grid itself, then the pass that keeps bodies out of solid cells.
Test.Run("tilemap: every cell round-trips through world space", TileMapTests.EveryCellRoundTripsThroughWorldSpace);
Test.Run("tilemap: negative positions floor rather than truncate", TileMapTests.NegativeWorldPositionsFloorRatherThanTruncate);
Test.Run("tilemap: cells tile the map without gaps", TileMapTests.CellsTileTheMapWithoutGaps);
Test.Run("tilemap: outside the map is solid", TileMapTests.OutsideTheMapIsSolid);
Test.Run("tilemap: solidity comes from the tile set", TileMapTests.SolidityComesFromTheTileSet);
Test.Run("tilemap: reading outside the map throws", TileMapTests.ReadingOutsideTheMapThrows);
Test.Run("tilemap: fill replaces every cell", TileMapTests.FillReplacesEveryCell);

Test.Run("tiles: body overlapping a wall is pushed out", TileCollisionSystemTests.BodyOverlappingAWallIsPushedOut);
Test.Run("tiles: body on open floor is left alone", TileCollisionSystemTests.BodyOnOpenFloorIsLeftAlone);
Test.Run("tiles: only the velocity into the wall is cancelled", TileCollisionSystemTests.OnlyTheVelocityIntoTheWallIsCancelled);
Test.Run("tiles: velocity away from the wall survives", TileCollisionSystemTests.VelocityAwayFromTheWallSurvives);
Test.Run("tiles: sliding along a wall does not snag on seams", TileCollisionSystemTests.SlidingAlongAWallDoesNotSnagOnSeams);
Test.Run("tiles: body inside a wall leaves by the nearest face", TileCollisionSystemTests.BodyInsideAWallLeavesByTheNearestFace);
Test.Run("tiles: the map border stops a body", TileCollisionSystemTests.TheMapBorderStopsABody);
Test.Run("tiles: bodies without a rigid body are ignored", TileCollisionSystemTests.BodiesWithoutARigidBodyAreIgnored);
Test.Run("tiles: a world without a map is left alone", TileCollisionSystemTests.AWorldWithoutAMapIsLeftAlone);

// The ECS suites (signature / world / query) are parked in the csproj: they
// target the pre-archetype API and no longer compile. See the comment there.

return Test.Summarize();
