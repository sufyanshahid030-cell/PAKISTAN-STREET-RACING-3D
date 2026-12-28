# Regional roadside dhaba life system

## Current source implementation

Each generated regional highway dhaba receives its own table-service, waiter, kitchen-visual and business-ledger components. The current greybox loop includes:

- Three outdoor dining tables with stools, serving mats and low-poly customers.
- Low-poly customer figures with both arms and legs; they walk between the entry and stools, swing opposite limbs while walking, then animate head, eating arm, resting arm and subtle seated leg movement during their meal before leaving.
- A waiter queue that prepares chai or a meal, carries the matching tray prop to the requested table, performs a serving gesture and returns to the counter.
- A stove flame, pot simmer and steam effect. Preparation timings are presentation-only (chai 5 seconds; meal 9 seconds).
- Chai and meal orders, daily stock, sales, gross revenue, estimated operating costs and net-profit display.
- Delivered low-poly chai/meal props and an eat/drink action that consumes the matching player inventory item and restores the hunger/thirst prototype stats.
- Payment rollback: if a waiter or table service is disabled before delivery, the accepted order is cancelled and the original player payment is refunded once. The waiter skips disabled table zones rather than delivering into an inactive service. Delivery now requires a live accepted paid order, prevents duplicate completion, and rechecks bag capacity at delivery; if the bag filled during preparation, payment is refunded.
- If a waiter is not configured or cannot accept an order, the table service uses its timed fallback delivery.

## Prototype values and limitations

- Starter stock per dhaba: 24 chai and 16 meals per UTC day.
- Default menu values: chai Rs120, meal Rs350. Estimated unit operating costs: Rs48 and Rs165.
- Chai currently uses the shared water consumable effect; it is not yet a distinct beverage nutrition item.
- Customer and waiter bodies are capsule/primitive greyboxes using transform animation, not final skinned character rigs or NavMesh agents. Customer limb gestures are deliberately lightweight transform animation.
- Food props are primitive models, not final art. Kitchen preparation is visual-only; no ingredient sourcing or recipe inventory is implemented.
- Business accounting is local PlayerPrefs prototype data; there is no supplier purchasing, tax, staff payroll, multiplayer synchronization or cloud persistence.
- Table service uses OnGUI prototype controls and requires integration into the final touch UI.
- Unity compilation, Play Mode, scene navigation, physics, animation, Android performance and device testing are not verified by source-level checks alone.

## Verification

Python source-contract tests in `tests/test_regional_dhaba_life.py` cover the waiter flow, dining/customer visuals, inventory consumption, stock/accounting, empty-table presentation, and payment refunds on interrupted deliveries. Passing source tests do not establish Unity runtime correctness.


## Cancelled table-order accounting

A paid table order now retains its business transaction context until delivery succeeds. If the table is disabled, the waiter cancels, or the player's bag fills before delivery, the player is refunded and the business ledger reverses the matching gross revenue, cash balance and estimated per-item operating cost. Same-day refunds also return one unit to the matching stock and decrement that day's sold count. A refund arriving after the UTC stock rollover reverses lifetime financial totals but does not inject yesterday's stock into the newly replenished day. Successful delivery clears the pending refund context so a completed sale cannot be reversed by a later lifecycle callback. Source regression tests cover the reversal paths; Unity runtime and midnight-boundary behavior still require Play Mode validation.
