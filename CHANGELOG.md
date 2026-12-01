## 0.1.0.100

- Assign outdoor memorial sections and accident sign colliders to KSP local scenery (layer 15), rather than inheriting an arbitrary placement raycast layer. Exclude scaled scenery from placement probes and log detected versus assigned layers to diagnose FlightIntegrator solar-flux exceptions at the 7/8 convex wall. Preserve models, placement presets and physical colliders.

## 0.1.0.99

- Limit outdoor memorial selection to five location/shape presets with independent default placement and migrate older wall overrides to the new defaults. Retain row count, width, expansion and themes.

## 0.1.0.98

- Added 7/8 convex outdoor wall models for both row counts.

## 0.1.0.97

- Added Reset All to Defaults to outdoor sign settings, including both memorial locations.
- Added 3/4 convex outdoor walls for both row counts.

## 0.1.0.96

- Add standard, half-depth and deep convex outdoor wall shapes for both row sizes, including signed curvature expansion and overlap limits.

## 0.1.0.95

- Replace MemorialWindow.cs with user-supplied source.

## 0.1.0.94

- Move three-row memorial assets and part configuration into `ThreeRows`; update runtime and generator paths for both row sizes. Internal part name unchanged.

## 0.1.0.93
- Rename the Astronaut Complex memorial node to MEMORIALWALL_ASTRONAUTCOMPLEX; migrate legacy saved location and placement overrides on load.

## 0.1.0.92
- Set default outdoor memorial ground clearance to -0.1 m at Astronaut Complex and 0 m at Flagpole.

## 0.1.0.91
- Add saved outdoor memorial location selection: Astronaut Complex (existing default) and Flagpole (-165/-134/60). Preserve independent placement offsets and move all wall sections together.

## 0.1.0.90
- Use bold, readable outdoor site headings and add a horizontal separator above the memorial wall settings. Preserve internal site identifiers.

## 0.1.0.89
- Restore six-row outdoor wall models alongside three-row models; add saved live row selection for all shapes and adjust capacity and ground offset.

## 0.1.0.88
- Regenerated flat, curved and half-curve wall models with three rows of six plaques; updated capacity, ground offset and attachment node.

# 0.1.0.87
- Give outdoor memorial sections independent placement roots, initialize expansion after parenting to KSC scenery, refresh immediately, and log physical section counts and positions for overflow diagnostics.

# 0.1.0.86
- Automatically expand outdoor memorial walls in 36-plaque sections, to the right by default or left via saved settings. Flat sections extend straight; curved sections match end tangents. Use section-group navigation only when a curved layout approaches a full circle.

# 0.1.0.85
- Render all 3D memorial plaque lettering in white using an alpha-preserving white font atlas, retaining depth testing and existing text layout.

# 0.1.0.84
- Add a half-depth (0.25 m) concave outdoor memorial model alongside the flat and existing 0.5 m curved models. Save shape selection and support legacy curvedMemorial overrides. Use depth-tested plaque lettering materials and opaque wall/plaques to prevent rear-facing text bleed-through.

# 0.1.0.83
- Use reference font metrics and centered, evenly spaced baselines for 3D plaque inscriptions. Add an optional six-section concave outdoor memorial model with rotated plaque anchors and segmented colliders, selectable in Outdoor Accident Sign Settings and saved in placement overrides. Retain flat geometry as the default and preserve placement, themes and indoor GUI typography.

# 0.1.0.82
- Restore the original 0.1.0.64 GUI memorial wall typography. Use fixed local glyph baselines and reference font heights for 3D plaque names and dates, compressing only exceptionally long lines horizontally. Refresh glyph UVs when the font atlas changes; preserve outdoor wall placement and accident signs.

# 0.1.0.81
- Restore the original plaque lettering sizes and remove repeated world-bounds fitting. Top-align names and increase the gap before the date on 3D plaques; retain the original GUI name font size with clipping. Lower the outdoor memorial to -0.3 m, retaining its X=-103 m, Y=-108 m and 240-degree bearing.

# 0.1.0.80
- Fit 3D plaque lettering within separate name and date areas, verify generated text bounds on subsequent refreshes, and clip/fit names on both GUI wall themes. Move the outdoor memorial to X=-103 m, Y=-108 m and lower its base 0.1 m; allow negative memorial clearance in configuration and settings. Keep the Astronaut Complex accident sign enabled.

# 0.1.0.79
- Move the outdoor memorial wall to X=-104 m, Y=-107 m, retaining its 240-degree bearing. Re-enable the Astronaut Complex accident sign at its existing location.

# 0.1.0.78
- Add a scene-only outdoor 36-plaque memorial near the Astronaut Complex, at X=-110 m, Y=-95 m, bearing 240 degrees. Share the part plaque renderer, follow the save theme, retain the model colliders, and add live placement and page controls. Disable the overlapping accident sign by default.

# 0.1.0.77
- Integrate the 36-slot structural memorial wall part with Classic/Alternate stock variants. Populate named plaque anchors from confirmed fatalities in the current ledger, including visible permanent history; update names, dates, portraits and inscriptions in the editor and flight. Add persistent per-part paging and clean up runtime render resources.

# 0.1.0.76
- Add horizontal separators above and below the career summary in both full casualty detail views.

# 0.1.0.75
- Move career and last recorded flight summaries after completed mission time and optional FlightTracker statistics in full casualty details.

# 0.1.0.74
- Move career and last recorded flight summaries to the top of the full casualty detail fields, immediately below the portrait.

# 0.1.0.73
- Always use Deaths, Flights and Recoveries as career and flight summary headings.

# 0.1.0.72
- Use Death/Deaths, Flight/Flights and Recoveries as career and flight summary headings.

# 0.1.0.71
- Summarize saved stock career and last recorded flight logs in both full casualty details views, grouping entry types and targets and counting occurrences. Preserve raw history in saved records and CSV.

# 0.1.0.70
- Track individual Kerbal mission start UT across EVA, crew transfers, vessel changes and saves; freeze the duration at confirmed death. Estimate existing missions from stock vessel MET when necessary, retain estimates in casualty records and CSV, and distinguish individual duration from completed FlightTracker career time. Correct FlightTracker details layout/repaint drawing.

# 0.1.0.69
- Replace FlightTrackerDetails with the updated user-supplied implementation.

# 0.1.0.68
- Replace FlightTrackerDetails with the supplied implementation and updated completed-flight and mission-time labels.

# 0.1.0.67
- Replace FlightTrackerWrapper with the supplied singleton-instance API binding, retryable initialization and optional FlightTracker update event helpers.

# 0.1.0.66
- Show optional FlightTracker career statistics in both Kerbal details views: completed flights, recorded mission time in days/hours/minutes, and nonzero World Firsts. Use the active calendar day length.

# 0.1.0.65
- Add the supplied reflection-based FlightTrackerWrapper.cs to the project, without a required FlightTracker dependency.

# 0.1.0.64
- Hide Details and Close during automatic plaque fade-in and crossfades; reveal them once the incoming plaque is fully visible and interactive.

# 0.1.0.63
- Wait for the configured quiet interval after the last death or accident event (including explosions) before displaying pending automatic memorial plaques. Keep visible plaques and transitions active.

# 0.1.0.62
- Classify part destruction in the stock SPLASHED situation as Drowned, preserving higher-priority terrain burial and external reports.

# 0.1.0.61
- Add Spaced as the fallback cause for unexplained confirmed orbital EVA deaths. Persist EVA hatch departure times, prefer recent departures within one calendar day, and allow later specific stock or external causes to supersede the fallback.

# 0.1.0.60
- Classify loaded part destruction at least 0.5 m below local PQS terrain as Buried. Include part altitude, terrain elevation and penetration depth; prefer this specific cause over other stock classifications while preserving external reports.

# 0.1.0.59
- Classify thermal failures as Cooked or Atomized (reported or over-limit temperature of at least 10,000 K). Refine measured impacts at least twice crash tolerance to Stomped (1), and non-impact destruction at 15 g or higher to Stomped (2). Correlate late impact reports before retaining a G-only label, and preserve authoritative external causes.

# 0.1.0.58
- Hide outdoor X/Y offsets, rotation and their explanatory text and column headings by default; add a Show position and rotation toggle. Keep width, height and mounting controls visible.

# 0.1.0.57
- Rename the Settings / Help buttons and window titles to Indoor Accident Sign Settings and Outdoor Accident Sign Settings. Add per-site live width, ground clearance and Wall/Posts controls to the outdoor window, preserving X/Y and rotation adjustments and saving the new settings with the existing overrides.

# 0.1.0.56
- Update the default outdoor sign X/Y offsets and rotation angles for all eight sites using the supplied placement settings.

# 0.1.0.55
- Add the Astronaut Complex to the configured outdoor accident sign sites.

# 0.1.0.54
- Add per-site east/north offsets and independent sign facing, with a flight-only live adjustment window and saved outdoor overrides. Render artwork on the front only; retain steel rear and colliders.

# 0.1.0.53
- Replace the outdoor sign configuration with the seven supplied facility entries. Populate the site array from all configured child nodes instead of hard-coded facilities; keep explicit building-ID matching and existing sign rendering and placement.

# 0.1.0.52
- Replace FindBuilding with the supplied diagnostic implementation. Map outdoor artwork directly onto both faces of a solid board mesh with separate steel edges and explicit texture binding, removing overlapping face/backing geometry. Add artwork and renderer diagnostics.

# 0.1.0.51
- Use the supplied VAB building ID, place outdoor signs close to the actual frontage using wall raycasts and a 1 m VAB clearance, add solid backing/post/foot colliders on scenery layers, and render readable sign artwork on both sides.

# 0.1.0.50
- Add live, freestanding accident signs outside the VAB and SPH in flight. Detect loaded facility geometry, use ground raycasts for both supports, parent to the facility for floating-origin changes, and provide independent outdoor placement overrides.

# 0.1.0.49
- Restore the original SPH post lengths and foot positions (0.1.0.46), retaining the 1.75 m VAB extension.

# 0.1.0.48
- Extend both sign posts and lower their feet another 0.25 m (1.75 m total below the floor reference).

# 0.1.0.47
- Extend both freestanding sign posts and lower their feet by 1.5 m, keeping the sign and wall mounting unchanged.

# 0.1.0.46
- Make the toolbar controller static, with owner-only cleanup. Default the VAB/SPH safety signs to freestanding two-post mounts, with independent Wall/Posts settings, immediate updates, floor-adjusted supports and saved overrides.

# 0.1.0.45
- Replace the VAB/SPH safety sign with the approved Kerbal-style hazard-striped mascot artwork. Rectify the preview and replace its sample digits with four independently updated cream-colored number cards. Retain the live counter, physical dimensions, placement and settings.

# 0.1.0.44
- Crossfade consecutive automatic death plaques at the same position, honoring the next death delay. Keep both window slots alive during the transition and hold Flight Results through the final fade-out.

# 0.1.0.43
- Fade out automatic death plaques after Close using the same configurable 0-5 second duration as fade-in (default 2 seconds). Advance the queue and release Flight Results only after dismissal completes. Manual plaques and forced cleanup remain immediate.

# 0.1.0.42
- Replaced the toolbar icon images with the new gravestone artwork provided by the user, updating both 24 px and 38 px icons under `GameData/KerbalMemorial/PluginData/Textures/`.

# 0.1.0.41
- Make automatic death plaque fade-in configurable per save in Settings / Help and stock difficulty settings: 0-5 real-time seconds, default 2.0, in 0.1-second steps. Zero disables fading; manual plaques and Flight Results deferral are unchanged.

# 0.1.0.40
- Fade in each automatic fatality plaque over one real-time second after its configured delay. Enable Close and Details after the fade. Manual plaques remain immediate; Flight Results deferral is unchanged.

# 0.1.0.39
- Make the automatic death plaque delay configurable per save in Settings / Help and stock difficulty settings: 0-5 real-time seconds, default 1.5, in 0.1-second steps. Each new death uses the current delay; Flight Results deferral remains unchanged.

# 0.1.0.38
- Randomly draw distinct inscriptions without replacement in separate persisted missing/deceased cycles. Seed old saves from assigned messages and preserve cycle progress across save/reload and permanent history.
- Add per-save Show memorial plaque on death option (default on). Disabled presentation does not defer Flight Results or queue old deaths.
- Wait one real-time second after each confirmed fatality before showing its plaque; keep Flight Results held during the delay and the existing sequential queue.

# 0.1.0.37
- Automatically show each newly confirmed death plaque, one at a time. Closing acknowledges that record; historical imports and duplicate notifications do not create popups.
- Hold the stock Flight Results dialog visually until the queue is acknowledged; preserve its data and remove the temporary visibility gate. Handle stock crash pause while results are held.

# 0.1.0.36
- Use separate PluginData/Inscriptions/Deceased and Missing pools. Persist random missing inscriptions, upgrade old fixed messages when a pool is available, and keep fallback text until then. Preserve assigned messages and switch pools on confirmed death.

# 0.1.0.35
- Synchronize the stock and Blizzy toolbar states through shared wall open/close callbacks. Closing child windows leaves the toolbar active; pause and F2 preserve the open state.

# 0.1.0.34
- Assign "Missing, but not forgotten" to unconfirmed missing crew, including existing records and archives. Replace temporary inscriptions on confirmed death and clear them on return.

# 0.1.0.33
- Backfill missing inscriptions when the Memorial Wall loads its list, including older saved and archived fatalities; immediately assign inscriptions to newly imported fatalities. Preserve saved messages and retry empty pools on the existing schedule.

# 0.1.0.32
- Replace README.md with the updated supplied text.

# 0.1.0.31
- Remove build.ps1.
- Replace README.md with the supplied text.

# 0.1.0.30
- Add stock-event classifications for overheating, excessive G-force/pressure, water impact, vessel collisions, structural failure, aerodynamic breakup, EVA accidents and unloaded-vessel terrain impacts.
- Correlate evidence by crew, part/vessel and a short real-time and game-time window; prioritize specific evidence and retain external API causes.
- Joint-break aerodynamic classification uses a probable 10 kPa dynamic-pressure heuristic; ambiguous collision reports remain generic collisions.

# 0.1.0.29
- Open the Memorial Wall first from either toolbar. Add a Kerbal Memorial button to the wall footer and remove the Memorial Wall button from the main window.
- Closing the main window leaves the wall open; closing the wall or toggling the toolbar off closes all associated windows.

# 0.1.0.28
- Add a standalone reflection-based KerbalMemorialWrapper.cs for optional death reporting by other mods; preserve the existing public API.
- Open the individual plaque directly from either memorial wall theme. Add Details to the plaque and remove View Memorial Plaque from Kerbal Information. Close child windows when the plaque or wall closes.

# 0.1.0.27
- Exclude KRASH simulations from casualty tracking, roster imports, external death reports and permanent archive updates using optional runtime detection.
- Enlarge individual plaque inscriptions in both themes, wrap within the central 80% of the panel and retain scrolling for exceptionally long messages.

# 0.1.0.26
- Automatically backfill missing inscriptions for existing confirmed fatalities, including historical imports, respawned fatalities and archived records. Retry when files become available and preserve existing inscriptions across live/archive copies.

# 0.1.0.25
- Choose and save a random memorial inscription from PluginData/Inscriptions/*.txt when a new fatality is confirmed. Skip Markdown headings and list formatting. Keep the inscription separate from casualty notes.
- Display saved inscriptions on individual plaques in either theme; retain notes for older records without an inscription. Include the inscription in CSV exports.

# 0.1.0.24
- Hide all Memorial windows while KSP is paused; restore their previous open state on resume. Keep F2 visibility independent of pause state.

# 0.1.0.23
- Add a View Memorial Plaque button to the Kerbal Information window. The new individual plaque follows the current wall theme and displays the selected casualty's saved portrait, name, date, and notes.
- Use the supplied Classic individual plaque art with sample data removed, and adapt the existing cleaned Alternate industrial plaque art into a matching large plaque template.

# 0.1.0.22
- Move the toolbar icon textures into PluginData/Textures and update their paths.
- Rename the toolbar field to toolbarController.

# 0.1.0.21
- Add Classic/Alternate theme selection and a hide-theme-button option to Settings / Help and stock difficulty settings, using the existing per-save preferences.
- Synchronize the wall theme button with those settings.
- Make plaques in both wall themes clickable; open a separate Kerbal Information window with the shared summary/full-detail view, portrait and notes.

# 0.1.0.20
- Simplify the main Memorial tab casualty detail panel to name/status, portrait, fatality confirmation date, cause, evidence, vessel name, part and body. Add a Show/Hide Full Details button for the remaining fields, notes and history.

# 0.1.0.19
- Remove all sample portraits, names and dates from the alternate wall and plaque artwork.
- Give the alternate theme its own plaque layout, white left-aligned typography and silver divider; remove translucent sample-plaque masking and Classic plaque fallback.
- Reset scroll position when switching themes.

# 0.1.0.18
- Fix the invalid literal newline in the Classic Memorial Wall fallback heading.

# 0.1.0.17
- Add an alternate Memorial Wall theme based on the user-supplied industrial wall image.
- Keep the existing wall as the Classic theme and add a Theme toggle button in the Memorial Wall window to switch between Classic and Alternate styles.
- Use the supplied image as the alternate wall frame/background and a cropped plaque style while continuing to generate the actual casualties dynamically from the ledger.

# 0.1.0.16
- Replace the memorial wall background tile drawing with a single procedurally generated stone panel so the wall surface appears continuous instead of visibly repeating in rectangular blocks.
- Regenerate the wall background texture at the current wall size and cache it until the window size changes materially.

# 0.1.0.15
- Fix the Memorial Wall shrinking and flickering by using a fixed-size ClickThroughBlocker GUIWindow instead of GUILayoutWindow; preserve the requested dimensions independently of drag events.
- Populate the plaque list immediately when opening, even before the next Layout event.

# 0.1.0.14
- Add a separate, scrollable Memorial Wall window using decorative artwork cropped from the original Kerbal Memorial Wall image, with dynamic bronze plaques containing saved portraits, names, dates and loss status.
- Include confirmed fatalities (including respawns) and currently missing crew; exclude ordinary returned MIA records. Honor the permanent history setting.

# 0.1.0.13
- Replace the old pixel-grid lettering and seven-segment numbers with smooth anti-aliased bold type and printed number cards.
- Embed the high-resolution board and digit atlas in the DLL; use an uncompressed 2048 x 2048 power-of-two texture with mipmaps, trilinear filtering, 16x anisotropic filtering and a small negative mip bias. Keep the existing 3:2 physical aspect ratio, card behavior and placement settings.

# 0.1.0.12
- Apply and save each sign slider adjustment immediately; remove Apply and preserve untouched settings.
- Add DAYS to the right of the four hanging number cards, keeping the lower two lines unchanged.

# 0.1.0.11
- Replace the four sign settings text fields with sliders in 0.1 m increments: width 1.0–5.0 m, height 0.1–10.0 m. Show and save one decimal place.
- Clamp legacy values to slider bounds when opening the window; only Apply writes overrides. Legacy values are still supported through the configuration files.

# 0.1.0.10
- Add a separate Accident Sign Settings window with independent VAB/SPH width in meters and floor clearance controls.
- Apply and save changes without restarting KSP; update the existing editor sign transform without regenerating its artwork. Store installation-level overrides in PluginData/SignSettings.cfg.

# 0.1.0.9
- Update jenkins.txt to the supplied build configuration.

# 0.1.0.8
- Move the editor safety sign to 2 m above the detected scenery floor (bottom edge), retaining its alignment with the flag.
- Add independent width in meters and floor clearance settings for VAB and SPH, plus an optional floor Y override. Keep flag-relative size and legacy flag-gap placement available.

# 0.1.0.7
- Reduce the default VAB and SPH safety sign width and height by 50%, preserving the aspect ratio, artwork and gap below the flag.

# 0.1.0.6
- Replace the accident sign's first-line number string with four hanging day cards using white seven-segment digits on green cards; leading zeros now appear as blank cards.
- Increase the procedural sign texture resolution and enable mipmaps, trilinear filtering and anisotropic filtering to reduce visible pixelation in the editor scene.

# 0.1.0.5
- Add a three-line, dynamically updated safety sign beneath the stock background flag in the VAB and SPH.
- Display completed game days since the latest dated current-timeline incident; before the first recorded accident count from UT zero, and use dashes if the date is unknown.
- Add separate sign placement settings for both editors.

# 0.1.0.4
- Display time since the last incident and the Statistics tab fatality timer in completed game days only, using the active KSP calendar.

# 0.1.0.3
- Wait for each living Kerbal's avatar to finish the stock static overlay before capturing; require two usable frames and reject blank/static images.
- Prefer the actual avatar render target; casualty events only use the previously saved portrait. Reject detectable legacy static on load/display.

# 0.1.0.2
- Center Close at the bottom of the window; retain Export CSV and corner resizing.
- Capture each active vessel crew portrait starting at flight readiness, retry as stock renders it, and refresh saved portraits on flight entry. Save the image with the scenario and copy it into each casualty record.
- Show live in-game time since the latest dated current-timeline incident in the upper right on all tabs.

# 0.1.0.1
- Allow dragging from unused window areas; preserve normal controls and corner resizing.
- Replace X with a labelled Close button.
- Capture and persist actual crew portraits; show the selected casualty portrait in the detail panel.

# 0.1.0.0
- Initial source release: casualty ledger, stock event tracking, loaded/unloaded context, scenario persistence, optional permanent archive, toolbar window, statistics, notes, CSV and integration API.
