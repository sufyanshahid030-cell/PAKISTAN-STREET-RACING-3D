# Makkah Auto — Sahiwal Railway Road

## Unity Editor entry point

Open the Unity project and use **PSR → Businesses → Build Makkah Auto - Sahiwal Railway Road**. The builder creates the flagship shop, two fitting bays, service desk, Railway Road commercial frontage and the five named shop NPCs. If the named flagship root already exists in the active scene, the menu selects it and does not create a duplicate. A newly created root is registered with Unity Undo and marks its scene dirty.

## Existing gameplay systems

The generated root receives the decoration shop, customer queue and business manager components. The shop supports package selection, price negotiation, payment, fitting jobs and persisted pending work. The customer queue uses the two fitting bays and available fitter capacity. Hamza and Ahmar are the fitter roles; the owner, Mahad and the shop worker are not counted as fitter capacity. The service desk supports wash, detailing and tyre inspection services.

## Current visual fidelity boundary

This is a procedural Unity blockout made from primitive geometry and TextMesh labels. It is not a photorealistic scan or a verified real-world survey of the actual Makkah Auto premises. NPCs are procedural placeholder characters, not finished human models or likeness-accurate scans. The Railway Road commercial strip is illustrative dressing and must not be treated as authoritative road geometry or a verified business directory.

## NPC face-detail pass

The five shop staff blockout characters now receive simple sphere-based eye whites, pupils, eyebrows, nose, mouth and ears. Mirza Maqsood's Dari has been extended into layered upper, middle and tapered chin sections with subtle grey streaks. The 25-year-old worker now also has a neat Dari and is labelled as lightly healthy-built rather than heavily overweight. These details use the root-owned shared colour materials and have their primitive colliders removed. This improves facial readability at gameplay distance but does not turn the placeholder characters into realistic scanned or rigged human models; skin shading, hair cards, detailed clothing folds, facial animation and full-body animation remain outstanding.

## Generated material ownership

Procedural shop geometry now shares one generated Material per distinct colour under the shop root instead of allocating a separate Material for every primitive. The root owns those generated materials and destroys them when the root is destroyed. Missing URP/Lit and Standard shaders produce an explicit builder error instead of silently leaving unconfigured geometry. Source-contract tests cover cache reuse and cleanup; actual Unity scene teardown and shader availability still require an Editor run.

## Verification status

Python source-contract tests check the menu entry, duplicate guard, Undo registration and the existing workshop systems. The menu must still be run in the Unity Editor to verify component dependencies, materials, scene placement and Undo behaviour. No APK or Android-device validation is implied by these tests.


### Mirza Maqsood prayer topi
Mirza Maqsood's owner character wears a fully round off-white prayer topi: its crown has equal X/Z radius and a visibly taller rounded dome, with a circular woven rim. It is generated as lightweight primitive geometry and uses the shared generated-material lifetime. It is intentionally not a flat oval or Jinnah-style cap. This remains a stylized blockout, not a photorealistic cloth asset; Unity Editor visual validation is still required.


## NPC clothing detail pass

All five shop NPC blockouts now include a restrained shalwar-kameez detail pass: a standing collar, front button placket, four buttons, chest pocket with top seam and lower hem piping. Details use the existing root-owned shared material cache and are intentionally low-poly so they do not multiply unique materials. This improves clothing readability only; the characters remain primitive blockouts without cloth simulation, fabric textures or rigged garment deformation. Source-contract tests cover the expected detail anchors; Unity visual inspection is still required.


## NPC hands, shalwar and footwear pass

The five shop NPC blockouts now have visible palm/finger/thumb geometry, kameez sleeve cuffs, separate shalwar trouser legs and ankle cuffs, plus dark traditional Peshawari-style shoes with soles. Fitter tools remain parented to Hamza and Ahmar's arm transforms. These are low-poly readable shapes, not articulated hand rigs or detailed footwear assets; the Unity Editor scene still needs a visual pass to check hand/tool alignment and floor contact. Source-contract tests cover the added geometry names.


## Fitter vehicle-facing interaction pass

Hamza and Ahmar now receive the transform of the customer car assigned to their fitting job. While working, each fitter smoothly turns toward that vehicle in the shop's local coordinate frame; when the job ends or the fitter is taken off duty, the target is cleared and the NPC returns to its rest facing. This is a procedural orientation cue layered on the existing arm/tool animation, not a full IK hand-to-part system. Source tests cover assignment, facing and reset paths; scene-level visual verification remains pending.


## Staged customer-car decoration installation

Customer package parts are now created as pending workshop components and revealed progressively as the fitting timer advances. The customer desk displays an installed-parts counter, and the original fitting duration is saved so the visual progress can be reconstructed after loading. Completion forces the remaining parts visible before the job changes to ready-for-delivery. This is a staged visual installation sequence using the existing low-poly parts; it does not yet animate a fitter's hands attaching each individual component or provide photorealistic parts.


## Stage-aware fitter work animation

Hamza and Ahmar now receive a fitting stage derived from the assigned customer's remaining service time: initial inspection, exterior fitting, interior fitting, and final checks. Their arm reach, upper-body lean and tool rotation patterns change by stage, and each fitter receives the stage for their own assigned bay. This remains procedural low-poly animation; actual hand-to-component IK, collision-aware contact and Unity scene playback have not been verified.


## Component-targeted fitting pass

During an active customer job, each fitter's look target now advances through the actual child transforms of that car's pending decoration package. The target follows the next component being installed (LED, spoiler, seat accent, HD panel or ambient strip), and the animation pose category is selected from that component type. When no package target exists, the fitter safely falls back to the vehicle transform. This is target-point aiming only: the hands/tools are not yet attached to the component by IK, and visual alignment requires Unity scene verification.


## Smooth fitter pose transitions

Fitter arm, upper-body and hand-tool rotations now blend toward each stage's procedural pose using a frame-rate-independent exponential interpolation factor. This reduces abrupt snapping when a job advances from inspection to exterior/interior fitting or final checks. The off-duty reset remains immediate so tools hide and the NPC returns to its saved rest pose. This is still procedural animation without skeletal hand IK or collision-aware contact; confirm the result in Unity Editor before treating it as final visual polish.


## Idempotent customer delivery accounting

Each customer order now persists a sale-recorded guard. When the vehicle finishes its exit route, the queue writes the guard before applying the business ledger, shop revenue, reputation and completed-job counters. Re-entering the same delivery-completion path therefore cannot apply those customer-side counters a second time. Starting the next order clears the guard; loading restores it from PlayerPrefs. This protects the queue's own delivery accounting against route re-entry, but it is not a transactional database across every independent PlayerPrefs/business-ledger write. Device interruption testing and a full save migration test remain outstanding.


## Customer delivery receipt

After the customer vehicle completes its exit route and the sale is recorded, the customer desk switches to an itemized receipt. It shows customer, package, a 65/35 parts-versus-fitting allocation of the agreed quote, zero additional discount/tax, total paid, payment status, delivery status and review/reputation status. The split is a transparent presentation estimate, not a supplier-backed inventory cost calculation; the negotiated quote remains the authoritative amount. Receipt numbering is a simple display identifier based on customer slot and completed-job count, not a globally unique invoice sequence. Verify legibility and safe-area layout in Unity on the target phone.


## Persisted receipt snapshots and recent history

Each completed delivery now receives a monotonically increasing local receipt number and snapshots its agreed total and package at delivery time. Those values are persisted per customer slot, so starting a later order cannot rewrite the previous receipt displayed for that slot. A 30-entry ring buffer stores receipt number, customer label, package, amount and UTC timestamp; the customer desk displays the latest five entries. The history is local PlayerPrefs data on this device/profile, not cloud-synced and not a legally compliant fiscal invoice ledger. The 65/35 parts/labour split remains an illustrative breakdown only. Source-contract tests cover snapshot persistence, sequence assignment and history display; Unity runtime and interruption testing remain outstanding.


## Inventory purchasing and reorder controls

The business office inventory now displays on-hand quantity, sold count, wholesale unit cost and stock status (out, low at two or fewer, or in stock). Staff can purchase one, three or five units, or top up toward a five-unit target. Restock cost is calculated from the quantity that can actually fit under the 99-unit stock cap, preventing overcharging when a requested order would exceed capacity. Purchases require sufficient business cash and are added to expenses; successful restocks persist through PlayerPrefs. Existing customer orders already reserve one package unit at acceptance and cannot start if stock is unavailable. This is an in-game simulated supplier purchase, not a real supplier integration or verified market price feed. Python source-contract tests cover the quantity cap, price calculation, stock alert and reorder controls; Unity runtime UI and save/load checks remain outstanding.


## Supplier purchase orders and timed deliveries

The inventory office now creates a supplier purchase order instead of adding stock immediately. A successful order deducts the wholesale amount from business cash, records it as an expense, reserves capacity against the 99-unit stock cap, and stores the pending quantity plus a UTC delivery deadline. Delivery is simulated after 45 seconds; the pending quantity becomes on-hand stock only when the deadline expires. Pending quantity and deadline are saved in PlayerPrefs and restored after restart, so a game relaunch does not reset the delivery timer. A second order for the same item is blocked while its supplier order is pending; different item categories can have independent orders. The UI shows on-hand, on-order, sold quantities and a live ETA, with suggested top-up orders to five units. This is an in-game simulated supplier, not a real supplier integration or real-world logistics estimate. Source-contract tests cover cash reservation, stock-cap reservation, persisted deadlines and timed stock receipt; Unity runtime and device sleep/clock-change behaviour still need validation.


## Supplier receiving bay blockout

A separate Unity Editor menu command, **PSR → Businesses → Build Makkah Auto Supplier Delivery Bay**, creates a receiving pad, supplier van blockout, carton stack, parts shelves, safety markings and manual pallet jack. It refuses to create a duplicate bay. The runtime delivery-bay component watches the saved supplier order ETA and animates the van and pending cartons into the receiving/storage area during the final 12 seconds before the manager credits the order to stock. All geometry is a low-detail primitive blockout; no real van model, branded texture, forklift physics, NPC unloading rig or photorealistic assets are included. The scene builder and animation source have automated source-contract tests, but still require Unity Editor compilation and in-scene timing checks.


## Supplier driver and unloading animation pass

The receiving-bay blockout now includes a low-poly delivery driver with work shirt, trousers and cap. During the final supplier ETA window, the driver turns toward the van, bobs subtly and alternates arm lift motions while the van approaches and cartons move toward the storage shelves. This is a readable animation placeholder only: there is no skeletal rig, hand-to-carton IK, real carrying path, facial detail or photorealistic uniform. Source-contract tests cover the driver geometry and arm animation hooks; confirm timing and transforms in Unity Editor before calling it complete.


## Supplier goods-received note (GRN)

When a timed supplier order reaches its delivery deadline, the business manager transfers the pending quantity into on-hand stock and creates a persisted local Goods Received Note. The latest note contains a monotonically increasing GRN number, item name, received quantity and UTC receipt timestamp; the business office displays it above inventory controls. The latest note and sequence survive application restarts through PlayerPrefs. This is an in-game bookkeeping record only: it is not a tax invoice, supplier-confirmed document, cloud-synced ledger or real-world purchasing integration. The system currently retains the latest GRN snapshot, not a searchable multi-page receipt archive.


### Supplier GRN history

The goods-received workflow now keeps a rolling local history of the latest 30 deliveries. Each record stores its GRN sequence, product category, quantity and UTC timestamp. The business office shows the latest five records; older entries rotate out of the fixed-capacity ring buffer. History is stored in PlayerPrefs and is not cloud-synced or an accounting/tax-compliant ledger. The automated source checks cover the ring-buffer persistence and visible recent-history rows; Unity runtime validation remains outstanding.


## Inventory bins and damaged-stock quarantine

The six stock categories now display fixed shelf/bin identifiers (LED-A01, INT-B02, ELE-C03, CAB-D04, EXT-E05 and KIT-F06). Business Office controls can move one on-hand unit into a separate damaged/quarantine count, or release one checked unit back into usable stock. Damaged quantities persist locally and are excluded from the usable stock count, so the customer package reservation continues to use only usable on-hand stock. This is a manual bookkeeping control: it does not automatically detect carton damage, inspect photos/barcodes, calculate supplier shortage claims or create a supplier debit note. Unity runtime and interaction layout testing remain outstanding.


## Supplier shortage claims and physical stocktake audit

The business office can file a simulated supplier-shortage claim against usable on-hand stock. The claimed quantity is removed from usable stock, accumulated in a per-category shortage counter, and recorded as a negative stock adjustment with a UTC timestamp. The office also has physical stocktake +/-1 controls, bounded to 0–99 units; the adjustment log records the item, signed variance, reason and timestamp. The latest 20 adjustments persist locally in PlayerPrefs, and the latest five are shown in the business office. This is a local game ledger only: it does not contact suppliers, submit a real claim, issue a refund/credit note, or provide multi-user audit identity. Stocktake +/-1 is a simple operator control, not barcode scanning or a blind-count workflow. Unity Editor and device interaction tests remain outstanding.


## Main/overflow bin stock transfers

Each product category now has a primary shelf/bin and a secondary overflow location. The business office shows quantities in both locations while keeping the category's total on-hand quantity unchanged during a transfer. Operators can move one unit from the primary bin to the overflow bin, or return one unit to the primary bin; invalid transfers (empty source, invalid category or non-positive quantity) are rejected. The overflow quantity persists in PlayerPrefs and is reconciled against total stock on load and after physical stocktake. Every transfer creates a zero-variance audit entry with source/destination bin code and UTC time in the rolling adjustment history. Customer reservations consume primary-bin stock first and overflow stock only when needed. This remains a simplified two-location game inventory, not barcode scanning or a real warehouse-management system; Unity Editor and Android runtime checks are still required.


## Receiving staff and trolley put-away animation

The supplier receiving bay now includes a high-visibility vest and a visible RECEIVING / PUT-AWAY duty label for the delivery worker. The manual pallet jack has visible wheels and follows a smooth dock-to-shelf movement during the supplier unloading sequence; the worker follows the jack and animates both arms while pushing. Shelf fronts show the six category bin codes. The controller restores the worker and trolley to their parked positions when the sequence ends. This is a visual Unity scene animation: it does not yet assign a separate inventory transaction per physical carton or trigger barcode scans, and the existing supplier manager still performs its inventory update on its own delivery timer. Build the bay from the Unity Editor menu and verify the scene hierarchy, animation and materials in Unity before treating it as device-ready.


## Supplier delivery receiving inspection and GRN acceptance

Supplier ETA completion now moves cartons into a separate persisted receiving-dock quantity; it no longer silently adds them to usable stock. The business office shows the arrived quantity and offers ACCEPT ALL, ACCEPT 1, and REPORT SHORT / REJECT 1. Accepted quantities alone increase usable inventory and create a numbered GRN/history entry plus a stock audit entry. Rejected/short quantities are removed from the arrived balance and recorded in the shortage ledger. A partial receipt can be processed over multiple inspection actions. This remains a local game simulation: no real supplier claim, invoice matching, barcode scanning, photo evidence or external accounting integration is performed. Unity Editor/device verification is still required.


Receiving capacity is reserved while a shipment is pending or waiting at the dock. A second order for the same category is blocked until the arrived quantity has been fully accepted or reported short, preventing the receiving queue from overbooking the 99-unit stock cap.


## Receiving inspection bench, quarantine cage and accepted-stock staging

The supplier bay builder now adds three visually separated work areas: a stainless-style inspection bench with checklist clipboard, sample part and scale; a red rail-and-mesh quarantine cage labelled HOLD / REJECTED; and a green two-level accepted-stock staging rack labelled ACCEPTED / PUT-AWAY. The inspection prompt reminds the receiving worker to check the purchase order, count quantities and inspect damage. The new geometry is grouped under named transforms so it can be located and refined in the Unity hierarchy. These are static low-poly scene props only: they do not independently change inventory status, scan barcodes, validate a purchase order or move individual cartons between zones. The business manager's existing accept/reject controls remain the source of truth for usable stock. Automated source-contract tests cover the builder anchors; Unity Editor layout, text orientation, material rendering and collision/clearance checks remain outstanding.



## Inspection-to-disposition carton animation

Supplier cartons now arrive at the incoming inspection station rather than appearing directly on storage shelves. The business manager persists separate accepted-action and rejected-action counters. The receiving-bay controller snapshots those counters on load and watches for new inspection actions: after an ACCEPT action, one representative carton smoothly moves from the inspection table to the green accepted-stock staging rack; after a REJECT / SHORT action, one representative carton moves to the red quarantine cage. The animation uses the same named transforms created by the bay builder and a short eased movement, with a capped event queue to avoid unbounded work after a long pause. The counters represent inspection actions, not individual accepted units; the moving cartons are visual representatives and do not replace the authoritative inventory quantity transaction. Existing GRN and shortage records remain the inventory/accounting source of truth. Source-contract tests cover persistence hooks and animation destinations; Unity Editor playback, transform alignment, save/reload behaviour and Android frame-time checks remain outstanding.

