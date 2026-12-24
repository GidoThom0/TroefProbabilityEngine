# Findings

1. **Last caller rejected** – [RoundDetailsFactory.cs:27](src/Troef.Infrastructure/RoundDetailsFactory.cs#L27): `prevCallCount >= PlayerCount - 1` should be `>`. The error message also says "above 0", but 0 is allowed.
2. **Tests can't run real code** – `Troef.Infrastructure.Tests` doesn't reference `Troef.Infrastructure`, and its only test is an empty TODO.
