using DungeonSurvivors.Engine.Tests;

// ComponentSignature (bitset) — including the multi-word (>64 components) paths.
Test.Run("sig: single-word contains", ComponentSignatureTests.SingleWordContains);
Test.Run("sig: multi-word contains (words 0/1/2)", ComponentSignatureTests.MultiWordContains);
Test.Run("sig: ContainsAll across words", ComponentSignatureTests.ContainsAllAcrossWords);
Test.Run("sig: Without clears and compresses", ComponentSignatureTests.WithoutClearsAndCompresses);
Test.Run("sig: equality ignores trailing zero words", ComponentSignatureTests.EqualityIgnoresTrailingZeroWords);
Test.Run("sig: bitwise operators across words", ComponentSignatureTests.BitwiseOperators);
Test.Run("sig: GetComponentIds round-trips", ComponentSignatureTests.GetComponentIdsRoundTrips);

// EcsWorld — the gaps from the earlier smoke test.
Test.Run("world: Set overwrite is in-place (no move)", EcsWorldTests.SetOverwriteIsInPlaceNoMove);
Test.Run("world: stale handle rejected after id reuse", EcsWorldTests.StaleHandleRejectedAfterIdReuse);
Test.Run("world: Has<T>(actor, value) overload", EcsWorldTests.HasWithValueOverload);
Test.Run("world: capacity growth beyond initial 16", EcsWorldTests.CapacityGrowthBeyondInitial);
Test.Run("world: remove absent component is a no-op", EcsWorldTests.RemoveAbsentComponentIsNoOp);

// ArchetypeRegistry — identity + query matching logic.
Test.Run("registry: empty archetype at id 0", ArchetypeRegistryTests.EmptyArchetypeExistsAtIdZero);
Test.Run("registry: GetOrCreate is idempotent per signature", ArchetypeRegistryTests.GetOrCreateReturnsSameInstanceForSameSignature);
Test.Run("registry: Matching filters by all/any/none", ArchetypeRegistryTests.MatchingFiltersByAllAnyNone);

// Query — the fluent public surface over Matching.
Test.Run("query: With<T> single component", QueryTests.WithSingleComponent);
Test.Run("query: With<T> chained is AND", QueryTests.WithMultipleIsAnd);
Test.Run("query: Without<T> excludes", QueryTests.WithoutExcludes);
Test.Run("query: Any<T> matches at least one", QueryTests.AnyMatchesAtLeastOne);
Test.Run("query: ForEach visits once and can mutate", QueryTests.ForEachVisitsEachOnceAndCanMutate);
Test.Run("query: empty query matches all live entities", QueryTests.EmptyQueryMatchesAllLiveEntities);
Test.Run("query: reflects changes between runs", QueryTests.QueryReflectsChangesBetweenRuns);
Test.Run("query: tag component query", QueryTests.TagQueryMatchesTaggedEntities);

return Test.Summarize();
