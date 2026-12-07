# ADR 003: retain chronological changes for the exercise

Status: retained at the user's request after the post-delivery requirements audit on 2026-12-07. This documents existing D07; it does not add a new business requirement or change the original assessment.

## Decision and delivery impact

Accept endorsements/cancellations in nondecreasing effective-date order, allowing same-day changes in sequence. Recording cancellation closes further changes, including while cancellation is future-effective. R03/R04 remain partial against unrestricted assessment wording. Ordinary endorsement/cancellation, signed proration, scheduled/current values, and immutable history are implemented and tested.

For example, after accepting a July 1 endorsement, a later-entered June 1 change is rejected even if June 1 is today or later and inside the term. The UI explains the earliest accepted date; the API returns CHANGE_ORDER_CONFLICT. A recorded future cancellation returns POLICY_CHANGE_CLOSED for another change.

## Why this is retained

The assessment explicitly permits unfinished scope within its indicative four-hour prioritization. Arbitrary insertion into an already booked timeline is a separate financial feature: it changes which premium is effective in each interval and can change the financial effect of later accepted endorsements or cancellation. Removing the guards alone would calculate movements against the wrong prior version or retain inconsistent future charges/refunds.

Past movements must remain immutable. Recalculating a timeline therefore requires a defined adjustment model, traceable new entries, and reconciliation tests, rather than updating or deleting existing records. This adds substantially more domain, contract, persistence, UI, and test work than correcting the bounded frontend date-refresh defect. No unmeasured implementation-time estimate is claimed.

This restriction is independent of SQLite and PostgreSQL. The repository interfaces already isolate persistence; changing providers would not supply the missing financial timeline semantics.

## Future extension, outside this delivery

1. Specify how a newly inserted change interacts with already scheduled changes, same-day ordering, cancellation, and rounding.
2. Rebuild the effective premium timeline from immutable events and compare the newly owed premium with the previously booked amount.
3. Record traceable compensating adjustments without rewriting historical versions or movements; define any necessary schema/contract changes first.
4. Retain atomicity and expected-version checks for the complete recalculation.
5. Test interval boundaries, increases/decreases, zero/cent adjustments, leap terms, concurrent insertions, cancellation interactions, rollback, and restart reconciliation.
6. Show original and adjustment entries clearly in policy history and keep OpenAPI/generated Angular types aligned.

Finishing this exercise with this disclosed limitation is consistent with its time/scope instructions. It must not be described as unrestricted completion of R03/R04.
