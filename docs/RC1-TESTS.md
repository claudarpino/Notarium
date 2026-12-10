# Notarium 0.9.9 RC1 — acceptance checklist

This release candidate is not a stable release. Build and automated checks must succeed, then test the actual Windows binary.

| Test | Acceptance |
|---|---|
| Start / close | No startup or shutdown error |
| Legacy score | Open and save a 0.6.x score; notes preserved |
| Voice 1–4 | Independent durations, common onset alignment |
| Mouse / piano | Same rhythmic beam grouping |
| Piano grand staff | Independent clefs and simultaneous playback |
| Orchestra | Each instrument plays intended program |
| Shared MIDI pitch | No premature note-off in overlapping voices |
| Pause/resume | Resumes at last processed event, no stuck notes |
| TAB / drums | Fret pitches and drum selection audible |
| Tuplets | Invalid resize rejected, undo works |
| MusicXML | Round-trip basic piano and orchestral scores |
| Print / PNG | Black ink, no selection marks, title and pagination |
| Recovery | Forced close; reopen and restore latest snapshot |
| Installer | Install and launch without administrator access |
| Uninstaller | Removes program and preserves user scores |

Known limits: no complete MusicXML TAB/drum interchange, internal meter/key/clef changes, professional engraving, full ornament playback, or exhaustive GUI test suite. Resume is event-based, not sample-accurate. Do not tag 1.0.0 until acceptance results are reviewed.
