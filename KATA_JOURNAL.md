# Kata Journal

## 2026-12-19: Occupancy is derived from tickets, not stored

**Requirement in play:** R2/R6, a vehicle is rejected when spaces are free but none are compatible (test started, parked while refactoring).

**What I noticed:** "There's a relationship in our dictionary between the ParkingStatus and the parking space itself."

**Design decision:** Occupancy is a conclusion, not a fact. "A space is free when no ticket is assigned to the spot." The lot should remember the tickets it has issued (the fact) and work out whether a space is free from them, instead of keeping a `Dictionary<ParkingSpace, ParkingStatus>`.

**Alternatives considered:**
- Keep the `ParkingStatus` enum (or move it onto `ParkingSpace`), and when `Exit()` comes along, "just set the enum status back to Free". This works, but now two things claim to know whether a space is taken (the status and the tickets), and they can drift apart.
- Derive occupancy from outstanding tickets. One source of truth, and nothing to keep in sync.

**Trade-off accepted:** I'm making this change before exit exists, so before the pain arrives. It's cheap now because the tests check behaviour, not internals.

**Lessons:**
- "I would've gone down the status route" without asking the business-rule question. Stating the rule in domain language exposed it.
- The enum isn't the smell. Storing a conclusion next to the facts it comes from is.
- "Because we're testing behaviour, not poking internals, we can easily refactor the internals."
- I got distracted by refactoring while on red. Get green first, then make one structural change at a time.
- `ParkingSpace` stays, but for the right reason: it holds the vehicle type it accepts, not a status.

**Evans concept met:** Computed (derived) state. Also starting to question Entity vs Value Object.

**Open questions to carry forward:**
- Once occupancy is derived, does anything about a `ParkingSpace` ever change? Is it an Entity or a Value Object?
- When exit exists, the rule becomes "no ticket that is *still out*". How does a ticket know it's been returned?

## 2026-12-28: Vehicle compatibility (in progress, paused for restart)

**Done:**
- `ParkingLot` now remembers the tickets it issued, and occupancy is derived from them. The `Dictionary<ParkingSpace, ParkingStatus>` is gone.
- `Park(VehicleType)` and `ParkingSpace(id, VehicleType)` exist. The test that rejects a truck when only a car space is free is **green**.

**Decisions:**
- One rejection outcome, not two. "I don't know what the caller can do with that, so keep it simple." But `ParkingLotFull` is no longer honest when free spaces exist, so it becomes **`NoCompatibleSpace`**, which covers both cases (R6's own wording).
- Order of steps: write the failing test against the existing name, make it pass, *then* rename as the refactor step on green.
- A `Ticket` needs its own identity. "One ticket needs to be different to another ticket." Immutable ≠ no identity. Not built yet: no failing test forces it.

**Next (refactor step, on green):**
1. Rename `ParkingLotFull` → `NoCompatibleSpace`.
2. `_ticketsIssued` should hold `Ticket`, not `ParkingOutcome.TicketIssued`. The outcome is just the response to the outer world.
3. `Truck` → *Large Vehicle* (the kata's language)?
4. `ParkingSpace` is anemic: the lot pokes its internals. Move the "does this vehicle fit me?" check onto the space (e.g. `Accepts` or `Fits`). The occupancy check stays in the lot, because only the lot knows the tickets.
5. The unused `ParkingStatus` enum is left over.

**Open questions:**
- Does `ParkingSpaceId` still matter? (Follow where tickets use it.)
- Can a car use a large-vehicle space? Ask the domain expert before coding it.
- Which test, named in domain language, will first force a ticket to have its own identity?
- Is `ParkingSpace` an Entity or a Value Object, now that nothing about it changes?
