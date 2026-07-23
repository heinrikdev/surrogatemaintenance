# Surrogate Mechanoid – QEE Vat Maintenance

A small **compatibility patch** that lets the **Surrogate Mechanoid** perform the
**vat maintenance** work from **Questionable Ethics Enhanced (Continued)** — both
the organ vat and the clone (pawn) vat.

## Why it's needed
QEE's maintenance uses a custom work type (`QE_MaintainVat`). Biotech's mech work
system only covers a fixed set of vanilla work types, so a surrogate mech never
picks up vat maintenance on its own. This patch adds QEE's maintenance work givers
directly to the `Mech_Surrogate` think tree — the same technique the Surrogate
Mechanoid mod already uses for baby care and firefighting.

QEE's maintenance WorkGivers (`WorkGiver_MaintainGrower`, `WorkGiver_GrowerMaintenance`)
do not filter by pawn type, so the mech can reserve and run the job normally.

## Requirements
- [Surrogate Mechanoid](https://steamcommunity.com/sharedfiles/filedetails/?id=3246748490)
- [Questionable Ethics Enhanced (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=2850854272)
- RimWorld Biotech

## What it contains
Only XML patch operations. **No files from the patched mods are included or
redistributed** — this mod merely references them at runtime and requires both to
be installed.

## Credits
- **Surrogate Mechanoid** — Detvisor & Sovereign
- **Questionable Ethics Enhanced** — KongMD, continued by Mlie

## License
MIT (this patch only). See [LICENSE](LICENSE).
