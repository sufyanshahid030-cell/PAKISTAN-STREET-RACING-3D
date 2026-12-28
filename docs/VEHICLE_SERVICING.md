# Vehicle servicing and maintenance


## Vehicle-switch mileage isolation

The maintenance profile reads distance from the vehicle controller's authoritative odometer. During a garage vehicle change, the controller may already have loaded the newly selected vehicle's odometer before the condition component processes its selection change. The condition component now detects that transition first and skips the mileage/oil-wear delta for that frame; it then loads the new vehicle's saved condition profile and resets its odometer baseline. This prevents one vehicle's accumulated mileage from being charged as oil wear to the previously selected vehicle. Regression coverage was added. Garage switching and oil-wear behavior still require Unity Play Mode verification.

## Workshop vehicle presence and collider tracking

Workshop trigger presence now tracks every vehicle collider separately. A vehicle with multiple body/bumper colliders remains available for servicing until its final collider leaves the trigger. Trigger-stay refreshes presence, the nearest eligible stopped vehicle is selected when more than one vehicle is in range, and destroyed vehicle references are pruned. Disabling the workshop clears its cached references. This is source-level regression coverage; actual Unity trigger behavior still needs Play Mode validation with compound vehicle colliders.

## Mobile workshop HUD trigger tracking

The player's roadside HUD now keeps a collider-to-workshop map rather than clearing the active workshop on the first collider exit. Compound workshop meshes remain interactable while any child collider is still overlapping. Trigger-stay refreshes contacts, the nearest overlapping workshop is displayed, destroyed references are pruned, and disabling the HUD clears its cached workshop references. Source regression tests cover these paths; Unity compound-trigger behavior remains pending Play Mode verification.

## Lifetime service ledger accounting

The on-screen service history distinguishes the bounded recent receipt window (up to 40 records) from lifetime service count and lifetime money spent. Lifetime counters persist separately and continue increasing after old receipts are trimmed; receipt numbers use the lifetime count so they do not restart when the rolling receipt window is full. Existing installs migrate by summing/counting the receipts currently stored on first access. Historical transactions already trimmed before this migration cannot be reconstructed. This persistence behavior has source regression coverage and still needs Unity PlayerPrefs/device validation.

## Tow-truck destination obstacle filtering

During the outbound tow route, the disabled vehicle is the dispatch destination. Its own body colliders are now excluded from the tow truck's traffic sphere-cast, so the truck can reach the winch loading radius instead of treating the vehicle it came to rescue as blocking traffic. Other vehicle colliders remain traffic obstacles. The target reference is retained until the loading sequence begins. Source regression tests cover this filter; road graph movement, traffic interactions and winch loading still require Unity Play Mode validation.

## On-foot workshop trigger presence

The on-foot service HUD now tracks every overlapping workshop collider independently and refreshes contacts on trigger enter, stay and exit. A compound workshop trigger no longer disappears from the HUD when only one child collider exits while another remains overlapping. When multiple workshops overlap, the nearest active workshop is selected; destroyed or disabled workshop references are pruned, and cached contacts are cleared when the HUD is disabled. Source regression tests cover the lifecycle; compound-trigger behavior still needs Unity Play Mode verification.
