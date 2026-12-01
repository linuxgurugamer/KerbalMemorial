# KSP integration verification

Use a disposable save, with and without Missing Crew Respawn enabled. Back up the save before testing.

1. Install, open the memorial in Space Center, VAB/SPH, Flight and Tracking Station. Test both toolbars, close, drag/resize, F2, and scene changes.
2. Crash a single-crewed pod, then a multi-crewed vessel; confirm exactly one incident per Kerbal, correct context and no false survivors. Compare MIA and permanent death behavior to the stock roster.
3. Kill an EVA Kerbal. Destroy an uncrewed part while a crewed part survives; no casualties for survivors. Decouple/dock/recover a vessel without deaths; no casualties.
4. Terminate a crewed unloaded vessel in Tracking Station; verify context and cause when event ordering permits. Recover a tourist normally; roster removal should not create a death.
5. Allow a missing Kerbal to respawn; previous incident remains, and subsequent death creates another record. Rename a Kerbal and inspect old records.
6. Save/reload and change scenes; verify record IDs and notes remain stable. Quickload a save preceding a death with permanent mode off; death should disappear. Enable permanent mode and save; repeat and verify prior death is Archived, new death has a distinct ID. Switch to another career and verify isolation.
7. Test life support via explicit API and separately a mod that changes roster status. Check duplicate suppression when multiple events fire, and unknown cause when no evidence exists.
8. Export CSV with commas, quotes and multiline notes; verify columns and UTF-8. Check settings, empty and filtered views, and archive read/write errors.

9. Drag the window by its title, unused background and footer on all tabs. Verify buttons, text fields, scrollbars and resize handle still work. Close using the Close button and verify the toolbar state.
10. Launch with crew portraits visible for several seconds, then lose a crew member. Verify the correct portrait appears, survives scene changes, save/reload and permanent-mode revert, and remains attached after renaming. Check missing images for pre-existing deaths and test selecting different entries repeatedly.

11. On all tabs and at minimum and expanded window sizes, check that Close is centered at the bottom and does not interfere with Export CSV or the resize handle.
12. Launch a crewed vessel with the memorial closed. Wait for stock portraits to render on the pad, then save. Verify CREW_PORTRAIT entries for the crew in the scenario. Test crew larger than the gallery capacity, cycling visible portraits if stock has not rendered hidden crew. Check loaded and switched vessels, IVA-less parts, and failed capture fallback to an older image. Confirm images survive recovery, save/reload and subsequent deaths, and old casualty portraits are not overwritten by a later launch.
13. Check the upper-right timer before any incident, after MIA/death, after return/respawn, during time warp, and after save/reload/revert. In permanent mode, archived-only incidents must not affect elapsed time. Imported unknown dates must not generate a false elapsed time.

13. Launch a vessel with no saved portraits. During the initial stock static overlay, save and verify no new CREW_PORTRAIT image is committed. Wait until the faces have rendered for at least five seconds; verify each crew image shows the correct face (not static). Test pausing, slow loading, switching active vessels, crew outside the gallery, and dying before and after the capture completes. Reload a pre-0.1.0.3 save with static portraits and verify detectable noise is not displayed or reused; launch surviving crew to refresh their portraits. Verify a valid portrait from a previous flight survives an early casualty.

- Verify the upper-right timer and Statistics fatality timer show only whole days: 0 days before a full day, 1 day after exactly one day, and total days even across years. Test both stock calendar modes and custom calendars if installed.

## Editor safety sign (0.1.0.5)
- Enter the VAB and SPH at each facility level. Verify one sign is centered below the interior flag, with readable two-line heading, correct facing, and no clipping or overlap with the wall or flag. Orbit and zoom the camera; the board remains in world space and is occluded by scenery or parts normally.
- Switch between editors, change flag, return to the Space Center and re-enter. Verify no duplicate boards or leftover objects. The sign has no collider and does not interfere with part placement.
- Start a fresh game: sign reads 0 DAYS; advance a day and check 1 DAYS. Trigger a missing or fatal casualty, return to editor, and check 0 DAYS. Advance multiple game days, reload/revert, and verify the sign follows the current timeline. Test with custom calendar day lengths and old saves with only undated casualties (--- DAYS).
- Close the memorial window; sign remains visible. Adjust individual facility offsets in AccidentSign.cfg and restart the game to verify the sign can be fine-tuned without code changes.
- Inspect KSP.log for the accident-sign placement message or a warning if no active flag renderer is available.

- Verify the VAB/SPH safety sign digits render as four cream-colored cards, with blank leading cards for values under 1000 and visibly smoother text/edges than the previous release.

- Verify the default sign is half its previous width and height in both editors; the top gap below the flag remains unchanged.

## Editor sign floor placement (0.1.0.8)
- Verify the sign bottom is approximately 2 m above the floor in VAB and SPH at each upgrade level, and it remains aligned with the flag. Check KSP.log for the detected floor Y or fallback warning.
- Test with and without a vessel in the editor. Confirm vessel parts cannot be used as the floor reference.
- Set VAB widthMeters = 1.5 and SPH widthMeters = 2.5; restart and verify independent widths and preserved aspect ratio. Set widthMeters = 0 to restore relative sizing.
- Change heightAboveFloor, test a floorY override and test legacy placement with heightAboveFloor = -1. Verify resizing does not change the clearance above the floor.

## Sign settings window
- In VAB, open Memorial > Sign Settings. Move the VAB width and clearance sliders; verify that each 0.1 m change moves/resizes the sign without Apply, with no duplicate board or change in aspect ratio. Verify the clearance remains fixed when changing width.
- Adjust SPH width and clearance while in VAB; the VAB stays unchanged. Switch to SPH and verify the independently saved values. Restart KSP and check both facilities.
- Move each slider to both endpoints; verify width 1.0–5.0 and height 0.1–10.0 with one decimal place. With legacy width 0 and height -1, open and close without moving any slider; verify no override changes. Move one slider and check only its field is written, leaving the other three settings intact.
- Move a slider and close; reopening shows the saved value. Verify there is no Apply button, and F2 and closing the parent hide the child window. Verify background dragging and click-through protection.
- With an unwritable settings directory, changing a slider reports failure and leaves the previous value and sign layout unchanged. Delete PluginData/SignSettings.cfg while KSP is closed to restore AccidentSign.cfg defaults.
- Verify DAYS SINCE LAST ACCIDENT is above the four cards and the mascot and hazard stripes remain unobscured, including for 0, 42, 9999 and unknown-date dashes. Verify no baked-in example numbers or ghost digits remain, and each card retains its own texture after repeated updates.

## Smooth sign artwork (0.1.0.13)
- Inspect lettering and printed numerals in both buildings at close range, at normal editor zoom, and at oblique angles. Confirm the 5×7 pixel-block lettering is gone and cards retain their blank leading positions.
- Check 0, 9, 42, 1000, 9999, over-limit counts and unknown-date dashes, including a transition back to 0; old digits must be fully cleared.
- Adjust sign width and height; confirm unchanged 3:2 aspect ratio, no texture compression artifacts, and no new external artwork files needed in GameData. Check at different KSP texture quality settings.

- Open Memorial Wall directly from the toolbar. Verify original decorative artwork, no fictional plaques, actual portraits/names/dates, missing and respawned labels, unknown data fallback, archive visibility, chronological scrolling with many records, dragging/resizing/centered Close, F2 hiding, and scene cleanup. Verify returned ordinary MIA is excluded and toggling permanent history changes archived plaques.

## Memorial Wall window sizing (0.1.0.15)
- Open the wall with zero casualties and again with several casualties. Without moving the mouse, verify it remains at its intended full size (1060 x 760 on a sufficiently large screen).
- Drag the title or unused background, release the mouse and wait. Verify no shrinking, disappearance or flicker; scroll, resize from the lower-right handle, and verify the new size remains stable. Close and reopen; confirm the chosen size is retained for the current scene.
- Test on smaller resolutions and after changing resolution; the window must stay within the screen. Verify the main window and sign settings still work and click-through is blocked.

- Open the Memorial Wall and verify the stone background appears as one continuous surface with no obvious repeating rectangular tiles, including after resizing the window.

- Open the Memorial Wall and toggle between Classic and Alternate themes; verify the Alternate theme uses the supplied industrial wall styling, dynamic plaques, and remains scrollable/resizable.

- Switch to Alternate with zero casualties: verify no sample plaques, names, dates or portraits are visible. With casualties, verify white left-aligned text, silver divider, correct saved portraits and dates, and a blank inset for unavailable portraits (with an explanatory label). Switch back to Classic and check bronze lettering is unchanged. Scroll and resize both themes.

## Compact casualty details (0.1.0.20)
- Open the Memorial tab and select a casualty. Verify that the default panel contains only the name/status, saved portrait and six requested labeled fields. No notes, confidence, timeline, telemetry or career history should appear until Show Full Details is selected.
- Select Show Full Details and verify every previous field and editable notes remain accessible; select Hide Full Details and check the compact view is restored. The button remains outside the scrolling detail panel. Switch records, including missing or undated fatalities, and verify unknown values and portraits are handled as before.
- Check that both Memorial Wall themes, CSV export and sign settings remain unchanged.

### Wall settings and plaque information (0.1.0.21)
- In Settings / Help choose Alternate; verify the open wall switches immediately. Switch back via the wall button and verify Settings / Help shows Classic.
- Hide the theme button while the wall is open; verify it disappears and the theme remains selectable in settings. Re-enable it. Save the game and reload; verify both preferences persist.
- Click the portrait, name, and background of a plaque in each theme, including a plaque revealed by scrolling. The same casualty opens as an individual plaque first; click Details to open its information window with portrait and compact details. Verify no click-through or accidental wall dragging.
- Open full details and edit notes for a current or archived record; verify the main list and saved records reflect the edit. Click a different wall plaque; verify the previous details close, the correct individual plaque opens, and Details opens its reset summary.
- Verify scrollbar, theme button, drag, resize, Close and F2 work with the information window open; closing the wall closes the information window; closing the main ledger does not.
- Verify quickload/removal of a record cannot cause the popup to display a different casualty or edit a stale record.

- Verify both stock and Blizzy toolbar icons load from PluginData/Textures and open/close normally.

- Click a lost Kerbal on either wall theme to open the individual plaque. Verify the portrait, name, date and notes belong to that record and no sample data is visible. Check unknown date/missing portrait, blank and long notes, theme switching, F2, dragging, close, opening a different casualty, and small screen fit. Closing Kerbal Information leaves the individual plaque open; closing the plaque or wall closes its child windows.

## Pause visibility (0.1.0.24)
- Open the main Memorial, Sign Settings, Memorial Wall, Kerbal Information and Individual Memorial Plaque windows in flight. Pause with Escape; verify all five disappear. Resume; verify the same windows, selections and scroll positions return.
- Repeat with F2 hidden before pausing. Resume while F2 is still hidden; verify none appear until the UI is shown again. Test pause and F2 in reverse order too.
- Pause with all windows closed and resume; verify none open automatically. Check pause/resume in map view and the editor/space center/tracking station wherever KSP emits pause events. Verify dragging/resizing works after resuming and scene changes do not leave stale pause state.

- Add multiple .txt files in PluginData/Inscriptions/Deceased and PluginData/Inscriptions/Missing with Markdown headings, blank lines, bullet lists and plain messages. Trigger a casualty: confirm only valid messages are used, duplicate fatality events do not change the inscription, both themes display it, and save/reload and permanent archive preserve it. Check missing crew without confirmed fatalities get an inscription from the Missing folder; historical imports, old saved fatalities and archived fatalities receive inscriptions automatically. Verify empty folders do not interrupt casualty tracking; add a file during play and confirm missing inscriptions are assigned within ten seconds. Verify save/reload, archive reconciliation and respawned fatalities preserve assigned messages. Verify notes remain independently editable.

## KRASH and inscription layout (0.1.0.27)
- With and without permanent history enabled, launch a KRASH simulation, kill a crew member, wait for a roster poll, and end/restart the simulation. Verify no new casualty, notification, inscription, archive entry or accident-counter reset. Test a death immediately after launching the simulation and an external ReportDeath call during simulation.
- Launch a real flight afterward and verify normal fatality capture, inscriptions and archive writes resume. Repeat without KRASH installed. Check the KSP log for reflection warnings.
- Open individual plaques in both themes with a short inscription, a longer sentence and several lines of text. Confirm large centered lettering, wrapping at roughly 80% of the panel width, no clipping, and scrolling only when necessary. Repeat at a smaller screen resolution.

## Optional integration wrapper and plaque navigation (0.1.0.28)
- Copy Integration/KerbalMemorialWrapper.cs into a test mod without referencing KerbalMemorial.dll. With Kerbal Memorial absent, verify IsAvailable and ReportDeath return false without errors. Install the mod and verify IsAvailable, then report an actual death with a source and cause; verify true, one casualty, and the supplied cause/evidence. Test invalid inputs, unavailable tracker, KRASH simulation and a repeated report for the same casualty.
- For both wall themes, click a plaque: only the individual plaque opens. Click Details: the matching information window opens above it, and contains no View Memorial Plaque button. Close Details; the individual plaque stays open. Click a different wall plaque while Details is open: the old Details closes and the new plaque opens. Verify closing the plaque or wall closes its descendants; closing the main ledger closes only its Sign Settings child, and pause/F2 still hide and restore open windows.

## Wall-first navigation (0.1.0.29)
- Click either toolbar icon: only the Memorial Wall opens. Click Kerbal Memorial in its footer: the main ledger opens, with no Memorial Wall button beside its tabs. Verify the wall remains open and the toolbar stays active. Close the ledger; verify the wall and its plaque windows remain open and the ledger’s Sign Settings window closes. Reopen the ledger from the wall; verify its previous position is retained.
- Open the ledger, Sign Settings and a wall plaque with Details. Close the wall: all associated windows close and the toolbar turns off. Repeat by toggling the toolbar off. Toggle on again: only the wall opens. Verify the wall works with an empty ledger, both themes, hidden theme button, pause/F2 and scene changes.

## Splashed destruction (0.1.0.62)
- Destroy an occupied part while its vessel is SPLASHED and above the seabed; verify Drowned and the stock situation evidence. Repeat with an EVA Kerbal. Confirm splashdown without a fatality creates no death record, and destruction during FLYING, ORBITING or LANDED does not receive Drowned.
- Test generic damage and specific stock damage reports before and after splashed destruction: Drowned should remain unless Lynched/Buried is detected or an authoritative external report is provided. Check that unrelated crew, historical imports and KRASH simulations are unaffected. If the part has lost its vessel reference before destruction, retain the existing cause rather than guessing its situation.

## Orbital EVA fallback (0.1.0.61)
- Exit a hatch in orbit, then induce a confirmed death without specific failure evidence. Expect Spaced, Probable, within one calendar day; after a day or with no observed departure, expect Possible. Repeat using Kerbin/Earth time settings, time warp and a life-support mod that does not report a cause.
- Save and reload while on EVA; verify the departure time persists. Board and exit again; verify the new timestamp is used. Quickload to before departure, switch scenes, and check no timestamp from an abandoned timeline or KRASH simulation is applied.
- Verify a non-orbiting EVA, a crewed vessel, missing-only records and historical imports are not classified Spaced. Test specific heat, collision, high-G, terrain and external reports both before and after generic destruction; the known cause must win.

## Underground destruction (0.1.0.60)
- Destroy an occupied loaded part with its origin at least 0.5 m below local PQS terrain; verify Lynched/Buried and altitude, terrain elevation and penetration depth in the evidence. Repeat with EVA and on elevated terrain.
- Test normal surface contact, a part above terrain, an underwater part above the seabed, and bodies without PQS; none should receive the burial label. Check that late stock impact and thermal events do not overwrite burial, external causes remain authoritative, unrelated crew are unaffected, and KRASH produces no records. Unloaded vessels retain existing vessel-level classifications.

## Finer stock cause classification (0.1.0.59)
- Overheat occupied parts below 10,000 K and at/above 10,000 K; expect Cooked and Atomized respectively. Verify evidence contains the stock report and internal/skin temperatures. Repeat in EVA. Verify the actual stock event parameter represents temperature and impact speed in your installation.
- Crash an occupied part below and at/above twice its crash tolerance; confirm Stomped (1) only for the latter with usable speed evidence. Confirm a later generic ground impact report does not replace the specific classification.
- Destroy an occupied part at 15 g or more without impacting; expect Stomped (2). Repeat with impact reports before and after the destruction event; expect the impact classification instead. Below 15 g retain the original cause classification.
- Verify unrelated events, surviving Kerbals, KRASH simulations and imported historical records do not create or reclassify fatalities; an explicit external API cause stays authoritative.

## Stock cause classification (0.1.0.30)
- Overheat an occupied part; verify Cooked or Atomized and temperature evidence, and that generic part destruction does not replace it. Repeat in EVA.
- Enable stock part G/pressure limits and exceed them on an occupied part; verify respective failure classifications only if a casualty occurs.
- Test fatal splashdown, ground impact and vessel collisions (including EVA); ambiguous collision targets must remain generic.
- Break an occupied part joint under high dynamic pressure and at low pressure, with a casualty; verify probable aerodynamic breakup or structural failure respectively. Ordinary staging without a casualty must not add records.
- Allow an unloaded crewed vessel to hit terrain; verify unloaded terrain impact and preserved proto-part details.
- Test deaths with only EVA context and without context; verify unknown-cause EVA and ordinary unknown fallbacks.
- Trigger evidence on an unoccupied or unrelated part and verify no unrelated death is reclassified. Confirm explicit wrapper reports remain authoritative. Repeat tests in KRASH with permanent history on; verify no casualties or evidence leaks.

- Load a save containing old fatalities with missing or whitespace-only inscriptions. Add a valid inscription file, then open the Memorial Wall immediately (without waiting for the ten-second retry). Verify the first individual plaque already shows its assigned message. Close and reopen the wall, save/reload, and check that existing messages never change. Repeat with permanent history enabled, including archive-only fatalities and live/archive copies. Verify no assignments or archive writes occur during KRASH.

## Missing crew inscriptions (0.1.0.34)
- With no inscription files, load existing missing crew and open the wall. Confirm both themes show the fixed message and the saved record contains it. Confirm a death (including a crew-killed event with Missing roster status): the temporary message must disappear, and a normal inscription must be assigned when the pool becomes available. Return another missing crew member and verify the temporary message is cleared. Repeat with permanent history enabled and archive-only records.

### Toolbar close synchronization
- With only the stock toolbar enabled, open the wall, close using its Close button, and verify the toolbar is deselected. The very next toolbar click must reopen the wall. Repeat with only Blizzy enabled, then with both enabled (open using one and close/reopen using the other). Blizzy uses the same icon in both states; verify by click behavior.
- Open the wall and all child windows. Close each child independently and verify the wall and toolbar stay active. Close the wall and verify every child closes and the next toolbar click opens only the wall. Repeat after pause/unpause, F2 and a scene change.

## Separate inscription pools (0.1.0.36)
- Put different messages in Inscriptions/Deceased and Inscriptions/Missing and a third message in the parent directory. Confirm new, historical and archived fatalities use only Deceased messages; unconfirmed missing records use only Missing messages. Test both themes and CSV.
- Load a save with the old fixed missing inscription, verify it upgrades once, then save and reload. Test a missing file containing the literal old fixed text: it must still be treated as an assigned random message. Verify permanent live/archive copies reuse the same compatible message, and different timeline statuses never exchange messages across pools.
- Remove both pools, confirm fallback missing text and notes for fatalities; add files during play, reopen the wall and verify backfill. Existing assigned messages must not reroll. Confirm death while Missing (including ReportDeath), then return a separate missing crew member; verify replacement from Deceased and clearing on return. Confirm no new assignments during KRASH.


## Automatic fatality plaques and Flight Results (0.1.0.37)
- Kill one Kerbal in flight without destroying the vessel, with the toolbar off. The automatic individual plaque opens with the correct saved name, portrait, date and inscription. Details works; Close acknowledges it without changing the toolbar.
- Destroy an occupied vessel with several Kerbals. Verify each confirmed death opens once, in recording order, one at a time; the stock Flight Results do not render or accept clicks until the final plaque closes. Verify the original results and exit/revert buttons work afterwards, including when stock pauses the game.
- Repeat with the wall, ledger and a manually selected plaque already open. They temporarily yield to the automatic sequence and return afterwards with their selection and toolbar state intact. Toggling the toolbar off must not dismiss an automatic plaque.
- Test unconfirmed MIA, subsequent confirmation, external API report, respawn followed by another death, and duplicate events. Only newly confirmed deaths queue. Import existing fatalities and enable permanent history; neither should replay old plaques. Test KRASH, quickload/revert during an outstanding sequence and scene exit; no stale plaques or suppressed stock UI remain.
- Test F2 and Escape with a surviving vessel; automatic plaques hide and resume normally. When stock Flight Results is held, allow acknowledgement despite stock pause/HUD hiding. Test F3 while a sequence is pending; the results dialog is deferred too. Test an uncrewed vessel loss; stock results remain unchanged.
- Inspect the Unity hierarchy for KSP.UI.Dialogs.FlightResultsDialog and its canvas groups during destruction. Verify rendering, interaction and restoration, including any stock animations; the hold is a visual gate, not a patch to the stock spawning method.


## Non-repeating inscriptions and optional delayed plaques (0.1.0.38)
- Use three distinct messages (including a duplicate line in another file) in each status folder. Trigger four new casualties of each status. The first three in each pool must be unique; the fourth may start a new cycle. Save/reload after two assignments, and verify the third uses the remaining message. Repeat with permanent history and revert. Older assigned messages should seed usage and never change.
- Return a missing crew member, or confirm their death, midway through the missing cycle. Their original missing message remains used until the cycle is exhausted. Remove the text files temporarily and restore them; an empty pool must not reset usage. Add another distinct message before exhaustion and verify it is eligible before any repeat.
- Toggle Show memorial plaque on death off in the stock difficulty settings or Settings / Help. Destroy an occupied vessel: casualties and inscriptions should be recorded normally without automatic plaques or Flight Results suppression. Manual plaques remain available. Re-enable the setting and verify no old deaths replay.
- With the option on, verify each automatic plaque appears no sooner than its configured real-time delay after the confirmed death (default 1.5 seconds). For staggered deaths each plaque has its own deadline; for simultaneous deaths the second is ready as soon as the first is dismissed, provided its delay has elapsed. Flight Results must remain hidden during the initial delay, including when stock pauses flight. Verify F2, ordinary pause, quickload and scene changes remain safe.

## Configurable death plaque delay (0.1.0.39)
- On a fresh or older save without the new setting, verify the default is 1.5 seconds. Change the slider in Settings / Help and in stock difficulty settings; both must display the same saved value in 0.1-second steps, from 0 to 5. Save and reload and verify persistence.
- Test 0, 1.5 and 5 seconds with single and multiple fatalities. A zero delay has no intentional wait; the stock dialog gate must still hold Flight Results until the queue is acknowledged. For deaths separated in time, each deadline uses the setting at confirmation. Changing the setting affects newly queued deaths only. Disable automatic plaques and verify delay has no effect on stock results.


## Automatic death plaque fade-in (0.1.0.40)
- With automatic plaques enabled, confirm a fatality with delays of 0, 1.5 and 5 seconds. The first visible repaint starts a smooth fade using the configured duration (default 2 seconds) of the frame, title, artwork, portrait, text and controls. Verify both themes, unavailable portrait/artwork and long scrolling inscriptions. Close and Details must not activate until fully visible.
- Destroy a vessel with multiple crew. Each queued plaque must fade independently, including during stock automatic pause; Flight Results must remain held through the delay, fades and acknowledgements. Verify the original stock results restore after the last plaque closes.
- Open a wall plaque manually; it must appear at full opacity immediately. Verify that no tint leaks into Details, other windows or stock GUI, including after closing, disabling automatic plaques, quickload, F2, pause and scene changes.

## Configurable automatic plaque fade (0.1.0.41)
- On new and older saves verify a default fade of 2.0 seconds. Change the fade slider in either settings interface and confirm the same per-save value survives save/reload. Check 0 to 5 seconds in 0.1-second increments.
- Test fade durations 0, 2 and 5 seconds independently of the plaque delay. Zero must display the plaque at full opacity with working buttons on opening. Each queued plaque uses the value at opening and fades independently; changing the value does not restart an active fade. Manual plaques always remain immediate. Verify Flight Results stays deferred until acknowledgement, including during stock automatic pause.


## Automatic death plaque fade-out (0.1.0.43)
- Confirm a death with the fade setting at 2 seconds. After fade-in, click Close and verify the entire plaque fades smoothly to transparent over 2 real-time seconds before it is dismissed. Details closes immediately; repeated clicks must not restart the fade or skip the queue.
- Destroy a vessel with multiple fatalities. Verify each eligible successor fades in while the previous plaque fades out, at the same window position. The original Flight Results remains hidden during the last fade-out and the existing settling interval, including while stock has paused the game.
- Test durations 0 and 5 seconds. Zero disables both animations; five applies to each direction. Verify the saved setting remains shared between the stock difficulty options and Settings / Help. Manual wall plaques open and close immediately.
- Verify quickload, revert, disabled automatic plaques and scene exit during fade-out perform immediate cleanup, and that GUI tint does not leak into other windows.

## Automatic death plaque crossfade (0.1.0.44)
- With fade set to 2 seconds, confirm three or more fatalities. Close the first plaque after fade-in. Verify the outgoing and incoming plaques overlap for the transition, use the same position (including after dragging the first plaque), and alternate distinct window IDs. The next Close and Details must not activate until the transition completes. Repeat through the final plaque; no overlapping window should remain after its final fade-out.
- Confirm a second death shortly before closing the first, with its delay still pending. Verify the first waits for the next deadline before starting the crossfade. A death arriving after the final fade starts may overlap for the remainder of that fade if ready, otherwise displays after its own delay. Verify no skipped or duplicated plaques.
- Test fade duration 0 and 5, both themes, stock automatic pause, repeated Close clicks, quickload, revert, scene exit and disabling automatic plaques mid-transition. Verify both windows are cleaned up, Flight Results stays held until all plaques finish, and manual plaques are unchanged.

## Freestanding editor signs (0.1.0.46)
- With no saved mount overrides, enter the VAB and SPH. Confirm the sign stands in front of the flag wall on two steel posts with feet, not flush against the wall. Orbit the camera and check the rear backing, post attachment and contact with the floor at each building level. Verify the face, live digits and 3:2 aspect ratio are unchanged.
- In Sign Settings, toggle Wall/Posts for the current facility repeatedly; verify immediate movement, no duplicate geometry, no colliders/editor interference and no change to width or clearance. Move both sliders in Posts mode: the sign and support positions should resize and the feet should stay at floor level.
- Set different mounting modes in VAB and SPH, restart KSP and verify both persist. Changing a slider must preserve the mount override and vice versa. Test a legacy override file without postMounted, explicit base config false, custom floorY and legacy heightAboveFloor=-1. Test a failed settings write leaves the previous layout unchanged.
- Switch scenes and reopen the toolbar; confirm only one toolbar controller is registered and that scene cleanup removes only its own controller. Confirm all sign support meshes/materials are removed on scene exit.

## Extended sign supports (0.1.0.47)
- Compare post-mounted signs in VAB and SPH with 0.1.0.46 at identical width, height and floor settings. Both supports must extend 1.5 m farther down, with the feet lowered by the same amount and the upper attachment and board unchanged. Check different heights, detected and configured floor references, and switching back to wall mounting.

## Additional support extension (0.1.0.48)
- Compare post-mounted signs in VAB and SPH with 0.1.0.47 at identical settings. Both posts and their feet must extend 0.25 m farther downward (1.75 m total below the floor reference), with the board, upper attachment and wall mounting unchanged.

## Facility-specific support lengths (0.1.0.49)
- Compare VAB with 0.1.0.48 and SPH with 0.1.0.46 at identical settings. VAB posts and feet must retain the 1.75 m extension; SPH posts and feet must return to the original floor reference. Verify both supports, the board and upper attachments, different height and floor settings, wall mounting and scene changes.

## Outdoor flight signs (0.1.0.50)
- Launch from the pad and runway, then drive or walk to the VAB and SPH. Verify two signs appear beside the main entrance, face outward, retain the mascot and four live digits, and have feet contacting the pavement without blocking the entrance. Check every stock building level and adjust bearing/offset if necessary.
- Verify the sign updates after a casualty and when time advances; compare with both indoor counters. Test quickload, revert, vessel switch, time warp, floating-origin shifts and leaving/returning to KSC. Verify no duplicates or displaced signs.
- Test destruction/repair, returning from orbit, leaving Kerbin, and leaving flight. Verify no orphaned signs, materials or colliders. In the config, disable one sign and adjust the other's dimensions/bearing/offset, restart KSP and check only the intended outdoor sign changes.
- Verify the indoor mounting and placement settings still work, including the 1.75 m VAB-only support extension.

## Outdoor sign corrections (0.1.0.51)
- Verify the VAB sign is anchored to the exact configured `SpaceCenter/ResearchAndDevelopment/Facility/MainBuilding` ID. Check the log for facade raycast versus bounds fallback; confirm the VAB sign is close to the intended front wall, with rear support clearance of 1 m, and adjust bearing/offset if needed. Verify SPH placement independently.
- Walk or drive into the backing, each support post and each foot; verify solid collisions on the scenery physics layer. Confirm indoor signs still have no colliders. Verify cleanup on building destruction, repair, scene changes and floating-origin shifts.
- View each sign from the front and rear in daylight and at night. Both sides must show correctly oriented artwork and the same live number cards, not bare metal or a blank quad. Confirm counter updates and no z-fighting.

## Outdoor board rendering (0.1.0.52)
- Confirm both outdoor boards show artwork and live digits from the front and rear; approach from different distances, in daylight and at night. Check for blank faces and depth flicker. The board is now a single mesh with two artwork faces and four steel edges, rather than overlapping quads. Confirm colliders still work.
- Check KSP.log for the building candidate names, IDs and scores, a warning when no building matches, the artwork texture dimensions and sample colors, shader name, two mesh submeshes and two material slots. If the sign is blank, retain these log lines and note whether the indoor artwork works.

## Configurable outdoor sites (0.1.0.53)
- Verify all eight configured sites load, and the log reports eight configured sites. Confirm exact building IDs, including the two separate R&D buildings and the Astronaut Complex, and check every sign for correct placement, collision and live artwork.
- Disable one site, remove another, add a new child with a distinct name and exact building ID, then restart KSP. Verify the configured site count and that only enabled, matching sites have signs. Test an empty/missing outdoor node (no signs). Check independent overrides and cleanup after scene changes.
- Confirm the indoor VAB/SPH signs and FindBuilding diagnostic logging remain unchanged.

## Outdoor sign live adjustments (0.1.0.54)
- In flight near KSC, open Kerbal Memorial and select Outdoor Signs. Confirm the compact independent window lists all eight configured sites and any additional sites. Disabled/unloaded sites are labeled.
- Adjust X by +5 m, Y by -5 m, and facing from 90 to 180 degrees. Confirm east/north displacement, rotation in place, solid colliders and both posts reaching ground. Check that adjacent signs do not move. Test fractional and negative numeric input and +/- buttons; invalid partial input must not move the sign.
- Save or Close; restart flight and KSP and verify per-site overrides persist. Confirm a sign without a rotation override defaults to its front bearing. Delete override file with KSP closed to restore base values.
- Check the front has live artwork and the rear and four edges are plain steel. Verify face direction at 0/90/180/270 degrees. Confirm indoor signs are unchanged.
- Check F2, pause, queued death plaques, scene changes and rapid numeric edits. Verify there are no duplicate meshes or colliders and no IMGUI errors.


## Indoor/outdoor accident sign settings (0.1.0.57)
- Open Settings / Help: verify both renamed buttons in flight and the indoor button in the editor. Check the matching window titles.
- In flight, open either Outdoor Signs or Outdoor Accident Sign Settings. For each configured site, check X, Y, degrees, width, height above ground and Wall/Posts. Resize one board, verify the aspect ratio and counter, change clearance and check posts and feet follow. Verify other sites stay unchanged.
- Toggle Wall: the board and board collider remain at the same position, with no posts, feet or support colliders. Adjust offsets to align the board with a wall. Toggle Posts and verify both supports and their colliders return.
- Save/Close, reload flight and verify dimensions, mounting, offsets and rotation persist. Old overrides missing the new keys must retain base dimensions and mounting. Open/close with out-of-slider-range base values without changing them; verify they remain unchanged.

## Optional outdoor placement controls (0.1.0.58)
- Open Outdoor Accident Sign Settings from either entry point. Verify X/Y/rotation, their column headings and both introductory labels are hidden; the unchecked Show position and rotation toggle, site names, width, height, mounting and Save/Close remain visible.
- Enable the toggle and verify all placement fields, headings and explanatory text appear. Adjust a site, disable and re-enable the toggle, and verify its values and position are retained. Repeat while scrolling and check for IMGUI layout errors.
- Save and close with the toggle off, reopen and verify it defaults to off. Verify all saved placement values and other settings persist across flight reloads.

## Accident quiet interval (0.1.0.63)
- Set the death plaque delay to 1.5 seconds. Kill a Kerbal and allow uncrewed parts to explode in succession. The first plaque should start fading in only 1.5 real-time seconds after the last explosion or accident event, not the death itself.
- Test subsequent fatalities and collisions before the first plaque starts; all pending entries should restart their individual quiet intervals. After the first plaque starts, additional accidents must not hide it or interrupt its fade. A requested crossfade waits for the next plaque's quiet interval.
- Test zero and five-second delays, multiple deaths, automatic Flight Results pause, KRASH, quickload and disabling automatic plaques. Flight Results stays held during the quiet interval and all transitions. A flight without confirmed casualties must not generate automatic plaques.
- Events are scene-wide while plaques are pending because the stock explosion notification has no vessel identity. Normal physics updates and roster scans of already confirmed deaths do not restart the timer.

## Automatic plaque button visibility (0.1.0.64)
- Confirm a death with a 2-second fade in both themes. During fade-in, neither Close nor Details should be drawn or clickable. Verify they appear at full opacity without changing the artwork dimensions.
- Queue multiple fatalities and close the first plaque. Neither footer should be visible while the two plaques overlap; the incoming buttons should appear when its fade and the overlap are finished.
- With zero fade duration or a manually opened plaque, both buttons must be visible immediately. Verify the final fade-out, delay, pause handling and Flight Results gating remain unchanged.

## Optional FlightTracker career details (0.1.0.66)
- Without FlightTracker or with an incompatible API, open both the main ledger details and the individual plaque Details window. Verify that all three FlightTracker rows are absent, with no exceptions.
- With FlightTracker available, verify completed flight count and recorded mission time for a Kerbal with known recovered flights. Check compact and full details in both windows. Verify World Firsts appears only for positive counts. A zero-flight Kerbal must still show the first two rows with zero values.
- Compare the displayed duration with FlightTracker seconds using six-hour Kerbin days and 24-hour Earth days. Check the zero and whole-day boundaries; partial minutes are truncated.
- Switch between Kerbals, including historical and respawned records, and change the selected casualty while both windows are open. Verify each window uses its own selected Kerbal and there are no IMGUI layout errors. These values are current career totals, not incident snapshots.

## Individual mission time

- Launch crew, note launch UT, time warp, EVA, board, transfer, dock/undock and kill one crew member. Compare the saved duration to death UT minus original launch UT, not vessel MET.
- Save and reload mid-mission, then confirm a death on an unloaded vessel or via the external API. Verify the duration survives and does not change with duplicate reports, respawn or archive display.
- Recover a surviving Kerbal and relaunch; verify the start resets. Test a missing Kerbal who later dies or returns alive.
- Install the mod on an existing flight; verify the duration is marked estimated. Import a historical death; verify unknown duration.
- Test both calendars, CSV fields, quickload/revert and KRASH. With and without FlightTracker, verify both details views render without layout errors and completed statistics remain separate.

## Career log summaries (0.1.0.71)
- Open Show Full Details in the ledger and plaque information windows. Verify the career summary shows the stock flight count and groups repeated entry types and targets. Compare counts with saved CAREER_LOG values.
- Verify the nested FLIGHT_LOG is summarized separately and its flight header does not override the career flight count.
- Open historical and archived records, with and without FlightTracker. Verify missing history is identified and compact details are unchanged. Check that CSV and saved history still contain the original log.

## Buildable memorial wall (0.1.0.77)

- Load a save with no fatalities, place Kerbal Memorial Wall from Structural in the VAB/SPH, and check that all 36 recesses remain empty. Check model, attachment nodes, and colliders.
- Use a save with confirmed fatalities, a missing-only crew member, a returned missing crew member and a respawned fatality. The wall should show only confirmed fatality records, ordered by confirmed death date, with unknown dates last.
- Verify actual saved portraits, date and name lettering and wrapped inscriptions on both variants; missing portraits/dates should have placeholders. Check front and rear at several viewing angles, including in flight, and ensure none of the text shows through the wall. Confirm the GUI theme is independent of the stock part variant.
- Switch variants, duplicate the wall in the editor and use symmetry. Verify no duplicate or stale plaque renderers. Launch, rotate the wall, switch vessels, reload, and return to the editor; plaques should follow the part and remain correctly oriented.
- For 37+ fatalities, use Next/Previous memorial page. Verify row-major order, blank slots on the last page, separate pages for two walls and saved page selection after reloading.
- Confirm a new death while the wall is loaded; its current page should refresh within approximately one second. Test missing-to-deceased, archive enable/disable, quickload and KRASH exclusion.
- Delete or destroy a wall, unload its vessel and change scenes; runtime meshes, materials, portraits and template textures should be released. Stock colliders and part mass remain unchanged.

## Outdoor memorial wall

- Enter flight near the Astronaut Complex on Kerbin. Verify the MEMORIALWALL_ASTRONAUTCOMPLEX model is on its plinth, faces 240 degrees, and has the configured -103/-108 offsets and -0.3 m ground clearance. The ordinary Astronaut Complex accident sign should also be present at its unchanged location; verify the two do not overlap.
- Check all 36 mounting positions, saved portraits, names, dates, inscriptions, empty slots, and collision with the wall/base. Check the Classic/Alternate save theme change.
- Test 0, 1, 36 and 37 fatalities, missing-only and archived casualties; use page controls. Check a new death appears without recreating the vessel.
- Enable placement controls; adjust width, height, X/Y and rotation, then Save/Close and return to flight. Verify stable positioning across scene reloads and floating-origin shifts. Confirm the ordinary signs do not shift due to the memorial's bounds.
- Return to the editor and launch a vessel containing the structural wall part; verify its separate variant and page controls still work.
- Leave Kerbin and return to KSC; verify no duplicate wall or leaked objects. Check KRASH does not update the plaques with simulated casualties.

- Compare short and long names, names with descenders, and wrapped names on both 3D wall themes and the GUI wall. Names must remain above the date, with the previous readable text size unchanged after refreshes, variant changes, resizing and rotating a wall. Confirm name/date separation and check unusually long GUI names for clipping.
- Set the memorial height to -0.3 m, save and reload; verify the wall is lowered by 0.3 m and ordinary accident sign height limits and positions are unchanged.

## Consistent plaque baselines (0.1.0.82)
- Compare the 2D Memorial Wall in both themes against 0.1.0.64: the original name positions, font styles, date/status lines and clipping are restored. The individual plaque window and indoor accident-day signs are unchanged.
- Populate the outdoor and buildable walls with short and long names, names with descenders (g, j, p, q, y), and dates with different digits and unknown dates. Compare rows: each name must share its fixed local baseline and font height, and each date must share a separate fixed baseline and height. Long names may compress horizontally only. Check both themes, different wall bearings, resizing, page switches, reloads, and floating-origin shifts.
- Open other GUI windows and change pages to exercise font atlas rebuilds. Check that glyphs remain legible after refresh; compare the typical name size to 0.1.0.79 and verify there are no missing or scrambled characters, duplicate meshes or leaks.

## Curved outdoor wall and inscription alignment (0.1.0.83)
- Compare short, long, wrapped and descender-heavy inscriptions on both 3D plaque themes. Single-line inscriptions should share their vertical baseline; wrapped inscriptions should form a centered block with consistent line spacing. Confirm names and dates retain their previous size and position. Check font atlas refresh, paging, and the flat buildable wall.
- In Outdoor Accident Sign Settings, select Curved on MEMORIALWALL_ASTRONAUTCOMPLEX. Verify all 36 anchors follow the six shallow sections, the front faces inward toward the center of the concavity, plaques stay flush and readable, and the base and cap follow the curve. Check collisions across seams. Switch between Classic and Alternate, adjust width and bearing, and verify placement and ground clearance. Switch back to Flat, save/reload both choices, and confirm other signs and the buildable flat model remain unchanged.

## Half-curve wall and rear visibility (0.1.0.84)

- Choose Half curve and compare against Curved and Flat at the same width and bearing. Check all 36 anchors, base placement and colliders. Save and reload each shape; verify old curvedMemorial=true overrides still select Curved.
- View each shape from the front, rear and side in both themes, with names, dates, multiline inscriptions, portraits and missing portraits. No letters should show through the opaque rear or from behind a neighboring section. Confirm font sizing and placement are unchanged and check after a font-atlas rebuild. Repeat with the buildable part.

## White 3D plaque lettering (0.1.0.85)

- Check names, dates, inscriptions and missing portrait labels appear white on both themes, for all outdoor shapes and the buildable wall. Check the rear is still opaque and text cannot be seen through it. Compare font sizes and baselines with 0.1.0.84.
- Switch pages/themes, trigger font atlas rebuilds, and reload flight; confirm lettering remains white and glyphs are not corrupted. Check KSP.log for any white lettering atlas readback warnings.

## Outdoor expansion
- Verify 0, 36, 37, 72 and 73 fatalities produce 1, 1, 2, 2 and 3 sections.
- Face the plaques and verify right expansion, then select Left and verify mirrored placement.
- Check flat alignment and both curved end tangents, gaps, colliders and plaque readability.
- Change theme, width, rotation and direction; save/reload and quickload fewer casualties.
- Fill a curved layout beyond its safe arc and verify section-group navigation.
- Verify buildable part paging remains unchanged.

## Outdoor overflow regression (0.1.0.87)
- With 39 fatalities, verify two physical sections, 36 and 3 plaques respectively, without page navigation. Repeat all shapes and both directions. Check KSP.log for Outdoor expansion and Outdoor section created messages.

## Three-row models (0.1.0.88)
- Verify all three shapes have 18 slots, unchanged plaque size and width, and correct ground clearance. With 39 fatalities verify three sections (18, 18, 3). Check both themes and buildable part pagination.


With 39 fatalities, switch between 3 and 6 rows for each shape: expect 18+18+3 or 36+3 plaques, correct ground clearance, no duplicate sections, and saved selection after reload. Verify left/right expansion and both themes.


## Outdoor settings headings (0.1.0.90)
- Open Outdoor Accident Sign Settings with placement controls both hidden and shown. Verify all site headings are bold, the seven renamed sites have readable labels, and a horizontal line appears immediately above Memorial Wall. Verify scrolling, placement controls, and saved overrides remain functional.

- Switch Memorial Wall Location between Astronaut Complex and Flagpole with 39 fatalities. Verify only the selected location has wall sections, the Flagpole defaults are -165/-134/60, and all plaques and wall design carry over. Edit offsets at each location, switch back, save and reload; verify independent placement and selected location persist.

- With no saved placement overrides, verify Astronaut Complex clearance is -0.1 m and Flagpole clearance is 0 m. Verify saved custom clearances still take precedence.

- Load legacy outdoor settings with memorialLocation = MEMORIALWALL and a MEMORIALWALL override node. Verify Astronaut Complex is selected and its placement is retained; save and verify the new node name is written. Verify Flagpole remains unchanged.

## Convex outdoor walls (0.1.0.96)

- Select each convex depth with both row sizes and themes. Verify outward curvature, flush plaques, collisions and ground placement. With 39 fatalities verify 3 or 2 physical sections respectively, matching tangents in both expansion directions. Verify saved shape and section-group navigation near a full circle. Switch to existing concave and flat shapes.

## Outdoor reset and 3/4 convex (0.1.0.97)

- Change placement and design settings at both memorial locations and several signs. Click Reset All to Defaults, then Confirm Reset. Verify configured values, Astronaut Complex selection, live rebuild and persistence after restart. Verify Save or Close without confirming does not reset.
- Select 3/4 convex for both row sizes and themes; verify 0.375 m outward depth, plaque alignment, collisions and expansion in both directions. Restart and verify selection persists.

## 7/8 convex (0.1.0.98)

- Select 7/8 convex for both row sizes and themes; verify 0.4375 m outward depth, plaque alignment, colliders, expansion in both directions and persistence after restart.

## Outdoor memorial presets (0.1.0.99)

- Verify exactly five choices are available: Astronaut Complex Flat and Half curve; Flagpole Curved, Convex and 7/8 convex. No separate shape selector.
- Confirm each initial placement matches the README table, with one wall location active and no duplicate sections after switching.
- Verify width, rows, expansion direction and both themes still work. Advanced position controls remain hidden by default.
- Adjust one preset, save, switch to another, return and reload; verify independent saved placement. Reset All to Defaults restores all five presets and selects Astronaut Complex Flat.
- Upgrade legacy settings at each location: verify supported shapes are mapped, unsupported shapes use the location fallback, new wall coordinates replace legacy ones, and accident sign overrides remain unchanged.
- In new-format overrides, change wallShape manually; verify the configured preset shape still takes precedence.

## Outdoor scenery / solar flux regression (0.1.0.100)

- In daylight near KSC, select Flagpole - 7/8 convex. Verify the wall appears, its colliders remain solid, and no recurring `FlightIntegrator.CalculateSunBodyFlux` exceptions occur. Repeat with three and six rows, both themes, additional expanded sections, and after save/reload or scene changes.
- Switch between all five presets and check ordinary outdoor accident signs, including collisions on EVA. Confirm wall/section logs report assigned scenery layer 15 and the detected placement layers. Confirm no scaled scenery (layer 10) placement hits are used. Check normal solar flux on nearby vessels; the patch does not modify FlightIntegrator or suppress its exceptions.
- If the exception persists, retain the placement/section log lines and full KSP.log, active vessel position, time of day and selected row count, for further investigation.
