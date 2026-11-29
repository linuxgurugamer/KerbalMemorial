# Kerbal Memorial

<p align="center">
  <img src="Images/Classic.png" alt="Memorial Wall" width="49%" />
  <img src="Images/Alternate.png" alt="Memorial Wall" width="49%" />
</p>


**Kerbal Memorial** is a Kerbal Space Program 1 mod that remembers the Kerbals who didn't make it home.

The mod automatically tracks crew losses, records what happened, and creates memorial plaques displaying the Kerbal's portrait, name, date of death, and a memorial inscription. It also keeps detailed accident records, casualty statistics, and optional permanent archives that survive quickloads and reverts.

A **"Days Since Last Accident"** safety sign can be displayed in the VAB and SPH, and additional outdoor signs can be placed around the KSC.

KRASH simulations are ignored automatically, and other mods can report confirmed fatalities through an optional integration API.

---

# Quick Start

When a Kerbal dies, Kerbal Memorial can automatically display a memorial plaque.

### Default behavior

- Plaques appear after **1.5 seconds** without another death, explosion or accident event.
- Plaques fade in and out over **2 seconds**.
- Close and Details are hidden during fade-in and crossfades.
- Multiple casualties are queued and displayed one after another.
- Flight Results are delayed until all memorial notifications have finished.

You can adjust or disable this behavior in **Settings / Help** or through the stock difficulty settings.

Manually opened plaques always appear immediately.

KRASH simulations, imported historical records, and previously recorded incidents do not generate popup notifications.

---

# Opening the Memorial


Open the Memorial Wall from either:

- The stock Application Launcher
- The Blizzy toolbar

![Toolbar Icon](./Images/ToolbarIcon.png)


The Memorial Wall is fully movable and resizable.

Select **Kerbal Memorial** at the bottom of the wall to open the main ledger, where you can:

- Browse fatalities, missing Kerbals, returned Kerbals, and respawned Kerbals
- View accident details
- Add personal notes
- Review statistics
- Configure accident signs
- Export data to CSV

---

# Memorial Wall

<p align="center">
  <img src="Images/MemorialWallClassic.png" alt="Memorial Wall" width="49%" />
  <img src="Images/MemorialWallAlternate.png" alt="Memorial Wall" width="49%" />
</p>

The Memorial Wall replaces the fictional plaques from the original artwork with real memorials generated from your save.

# Plaques

<p align="center">
  <img src="Images/PlaqueClassic.png" alt="Plaque" width="49%" />
  <img src="Images/PlaqueAlternate.png" alt="Plaque" width="49%" />
</p>

Each plaque can display:

- Portrait
- Name
- Status
- Date of loss
- Memorial inscription

You can scroll through all recorded casualties and active missing-person records.

Returned missing Kerbals are excluded from the wall, while respawned Kerbals remain part of the historical record.

## Themes

Two visual themes are available:

- **Classic**
- **Alternate (Industrial Metal)**

Themes can be changed from either:

- The Memorial Wall
- **Settings / Help**

---

# Individual Memorial Plaques
<p align="center">
  <img src="Images/MemorialWallClassic.png" alt="Plaque" width="49%" />
  <img src="Images/MemorialWallAlternate.png" alt="Plaque" width="49%" />
</p>

Clicking a plaque opens an individual memorial view containing:

- Portrait
- Name
- Status
- Date of loss
- Memorial inscription

Selecting **Details** opens a separate information window with:

- Full casualty information
- Flight history
- Editable notes
- Additional accident data

Closing the wall closes all associated plaque windows. Closing the details window leaves the memorial plaque open.

---

# Casualty Information

The main casualty view starts in compact mode and displays:

- Kerbal name
- Status
- Portrait
- Date of loss
- Cause
- Evidence
- Vessel
- Part
- Celestial body

If a compatible FlightTracker installation is available, both compact and full details also display the number of completed flights, recorded mission time in days, hours and minutes (using the active KSP calendar), and the number of World Firsts when greater than zero. These are FlightTracker's current career totals for the Kerbal, not a snapshot taken at death. Recorded mission time is updated by FlightTracker on vessel recovery. FlightTracker is optional; no additional fields are shown if its API is unavailable.

Enable **Show Full Details** to reveal:

- Additional event information
- Flight history
- Editable notes

Full details summarize the saved stock career log by entry type and optional target, including the recorded number of flights. Repeated entries count individually. The separate last recorded flight summary is shown when available; its entries are not added to the career totals. The summaries work without FlightTracker, including for archived and historical records with saved history. Original history remains in saved records and CSV exports.

Your preferred view is remembered while browsing records.

---

# Individual Mission Duration

Kerbal Memorial tracks each Kerbal's current mission independently of the vessel's mission clock. Mission starts are saved with the active game and retained across EVA, boarding, transfers, docking and undocking. Recovery ends the mission; respawned crew begin a separate mission. On confirmed death the elapsed game time is frozen in the casualty record and, when enabled, the permanent archive. Both Kerbal details views show the duration in days, hours, minutes and seconds using the active game calendar. Full details also show the mission start date and the separate vessel MET. CSV exports include the mission start UT, elapsed seconds and an estimate flag.

For a Kerbal already in flight when tracking begins, the start is estimated from the stock vessel MET and may be inaccurate after earlier vessel changes. Old fatalities without a known start or death time remain unknown. If a missing Kerbal is later confirmed dead, the elapsed duration ends at confirmation, not an inferred earlier death. FlightTracker's completed mission statistics remain separate and optional. KRASH simulation tracking is excluded.

---

# Portrait Capture

Kerbal Memorial attempts to preserve actual in-game crew portraits.

The system:

- Waits for valid crew portraits to become available
- Rejects static or corrupted images
- Preserves previously captured portraits
- Stores portraits directly in the save file

If a Kerbal dies before a valid portrait can be captured, no portrait may be available for that record.

Portraits cannot be reconstructed after death if no usable image was ever captured.

---

# Memorial Inscriptions

Each memorial receives a randomly selected inscription appropriate to the casualty's status.

## Custom inscription locations

### Fatalities

```text
GameData/KerbalMemorial/PluginData/Inscriptions/Deceased/
```

### Missing Kerbals

```text
GameData/KerbalMemorial/PluginData/Inscriptions/Missing/
```

## Rules

- One inscription per line
- Blank lines are ignored
- Markdown formatting is stripped
- Duplicate entries count only once

The mod cycles through available inscriptions without repeating them until every inscription has been used.

### Fallback text

If no missing inscription is available:

> Missing, but not forgotten

If no deceased inscriptions are available, the original notes remain visible.

---

# Days Since Last Accident Sign

![Indoor Sign](./Images/Indoor.png)

Kerbal Memorial includes a safety sign that displays the number of in-game days since the most recent incident.

The sign appears in:

- Vehicle Assembly Building (VAB)
- Space Plane Hangar (SPH)

## Features

- Live accident-day tracking
- Adjustable size
- Adjustable height
- Wall-mounted or freestanding layouts
- Separate settings for VAB and SPH

![Indoor Accident Sign Settings](./Images/IndoorAccidentSignSettings.png)
## Configuration

![Outdoor Accident Sign Settings](./Images/OutdoorAccidentSignSettings.png)

Signs can be adjusted from:

**Settings / Help → Indoor Accident Sign Settings**

Both for the VAB and SPH you can modify:

- Width (1–5 m)
- Height above ground (0.1–10 m)
- Wall or Posts mounting

Position, X/Y offsets and rotation are hidden by default. Enable **Show position and rotation** at the top of the outdoor settings window to display these fields and their explanatory text. Width, height and mounting remain visible.

Changes are applied in real time; Save or Close preserves them. Wall mounting removes the posts; use the existing placement controls to align the board with the wall. Indoor settings are available under **Settings / Help → Indoor Accident Sign Settings**.

Additional sign locations can be added through configuration files without recompiling the mod.







Changes update immediately and are saved automatically.

---

# Outdoor Signs

![Outdoor Sign](./Images/Outdoor.png)

Optional outdoor accident signs can be placed throughout the Kerbal Space Center.

## Included locations

- VAB
- SPH
- Tracking Station
- Mission Control
- Administration Building
- Astronaut Complex
- R&D Main Building
- R&D Central Building

These signs display the same accident-day counter used indoors.

## Configuration

![Outdoor Accident Sign Settings](./Images/OutdoorAccidentSignSettings.png)

Signs can be adjusted from:

**Kerbal Memorial → Outdoor Signs**

or

**Settings / Help → Outdoor Accident Sign Settings**

You can modify:

- Position
- Rotation
- Offsets
- Width (1–5 m)
- Height above ground (0.1–10 m)
- Wall or Posts mounting

Position, X/Y offsets and rotation are hidden by default. Enable **Show position and rotation** at the top of the outdoor settings window to display these fields and their explanatory text. Width, height and mounting remain visible.

Changes are applied in real time; Save or Close preserves them. Wall mounting removes the posts; use the existing placement controls to align the board with the wall. Indoor settings are available under **Settings / Help → Indoor Accident Sign Settings**.

Additional sign locations can be added through configuration files without recompiling the mod.

---

# Statistics and Exports

Kerbal Memorial maintains comprehensive safety records, including:

- Fatalities
- Missing crew
- Returned personnel
- Respawned crew
- Casualty timelines
- Incident causes

Statistics follow the active save's calendar system.

## CSV Export

Exports are written to:

```text
<savename>/KerbalMemorial/
```

All visible records are included, regardless of filtering.

---

# Save Modes

## Save-Game Mode (Default)

Records are stored directly in the save file and follow normal quickload and revert behavior.

## Permanent History Mode

Permanent History stores records separately in:

```text
saves/<save>/KerbalMemorial/Casualties.cfg
```

This archive survives quickloads and reverts.

### Notes

- Repeating a fatal mission after a revert creates a new incident.
- Reloading an already-recorded incident does not create duplicates.
- Archived records are labeled **Archived**.
- Disabling Permanent History only hides the archive; it does not delete it.

---

# How Fatalities Are Recorded

A death is recorded only when there is clear evidence that a Kerbal has died.

Examples include:

- Crew-killed events
- Dead roster status
- Confirmed reports from supported mods

A Kerbal marked only as **Missing** is not considered dead.

If a missing Kerbal later returns alive, their status becomes **Returned**.

Respawned Kerbals remain in history as past casualties.

---

# Imported Historical Casualties

Kerbal Memorial can import previously deceased or missing Kerbals.

Imported records contain:

- Unknown dates
- Unknown circumstances
- No popup notifications

If stock KSP has already removed a Kerbal from its records, that Kerbal cannot be reconstructed.

---

# Cause Classification

Kerbal Memorial attempts to identify likely causes of death using stock KSP events.

Supported classifications include:

- **Cooked** — stock overheating failure.
- **Atomized** — stock overheating failure with a reported temperature of at least 10,000 K, or an over-limit internal/skin temperature of at least 10,000 K.
- **Stomped (1)** — reported impact speed at least twice the occupied part's crash tolerance.
- **Stomped (2)** — destruction at 15 g or more without matching impact evidence.
- **Buried** — part destroyed at least 0.5 m below local PQS terrain, measured at the part origin (not sea level). Overrides other stock causes when detected; unavailable terrain data retains the ordinary classification.
- **Spaced** — unexplained confirmed EVA death while orbiting. A recorded hatch departure within one game-calendar day and fresh game-time context give Probable confidence; older/unknown departures or recent real-time-only context during warp give Possible confidence. Known stock causes and external reports take precedence; this label does not prove starvation.
- **Drowned** — part destroyed while its vessel is in the stock SPLASHED situation. Takes priority over other stock causes except Buried; external reports remain authoritative. This label does not prove suffocation or a stock drowning mechanic.
- Excessive G-forces
- Over-pressure
- Ground impact
- Splashdown impact
- Vessel collisions
- Part failures
- Joint failures

EVA incidents receive specialized classifications when sufficient evidence exists; the finer classifications also apply to EVA. The report's explicit temperature/speed measurement is preferred to its numeric event parameter. If a usable impact speed is unavailable, generic impact classifications remain available. Stomped (2) is corrected if a matching stock impact report arrives within the existing casualty correlation window. High G-force alone never creates a fatality.

> These classifications are best-effort approximations, not definitive accident investigations.

External API reports always take priority over automatic classification.

---

# Mod Integration

Other KSP mods can report fatalities directly to Kerbal Memorial.

Include:

```text
Integration/KerbalMemorialWrapper.cs
```

in your project.

## Example

```csharp
using KerbalMemorialIntegration;

bool recorded =
    KerbalMemorialWrapper.ReportDeath(
        crew,
        "Life support failure",
        "YourModName");
```

The API records a casualty only. It does **not**:

- Kill the Kerbal
- Change gameplay
- Modify save data outside the memorial system

KRASH simulations are excluded automatically.

---

# Life Support Mod Support

Kerbal Memorial does not currently include built-in adapters for life-support mods.

Planned integrations include:

- IFI Life Support
- KickLifeSupport
- Snacks
- TAC Life Support
- USI-LS

These integrations would allow those mods to report confirmed fatalities directly to the memorial tracker.

---

# What Kerbal Memorial Does Not Do

Kerbal Memorial is entirely passive.

It does **not**:

- Change game difficulty
- Modify roster behavior
- Alter physics
- Affect respawn rules
- Penalize the player
- Kill Kerbals

Its sole purpose is to record, preserve, and memorialize the history of your space program.