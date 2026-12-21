# Wild sperm whale state machine

Start in **Cruise**. Each state describes the whale’s current goal. Several [animations](ANIMATION-HANDOFF.md) can serve the same goal without changing state.

The diagram shows ordinary transitions. The [global rules](#global-transition-rules) cover danger, breathing and death.

```mermaid
stateDiagram-v2
    [*] --> Cruise
    Cruise --> Observe : interest in a visitor
    Observe --> Cruise : interest ends, visitor lost or water unsuitable
    Cruise --> Forage : prey selected
    Forage --> Cruise : attempt ends or prey lost
    Cruise --> Surface : rest chosen
    Surface --> Cruise : breath taken and ready to travel
    Surface --> Rest : breath taken and rest chosen
    Rest --> Cruise : rest ends
    Rest --> Sleep : sleep chosen and safe
    Sleep --> Cruise : wakes or loses clearance
    Flee --> Defend : defensive opportunity after initial escape
    Defend --> Flee : strike ends or is cancelled
    Flee --> Cruise : danger clears
    Dying --> DeadFloat : death roll ends
```

## Global transition rules

Apply these rules in order before ordinary transitions. They no longer apply once the whale enters Dying.

1. **Lethal damage → Dying.** This overrides every other trigger.
2. **Nonlethal damage or active aggression → Flee.** Further hits prolong danger without restarting Flee. An ongoing threat alone does not interrupt Defend. A neutral visitor approaching or following the whale does not trigger flight.
3. **Need for air → Surface.** The whale can breathe in Surface or Rest without changing state. While danger persists, it breathes in Flee and cannot start or continue Defend. If danger clears while a breath is still due, go directly to Surface.

## Ordinary transitions

| State | Trigger and destination |
| --- | --- |
| Cruise | Interest in a visitor → **Observe**. Selecting prey → **Forage**. Choosing to rest → **Surface**. Otherwise continue cruising. |
| Observe | The whale may drift past, approach, circle, swim alongside a visitor or investigate a nearby point. Losing interest, losing the visitor, diving too deep or getting too close to shore → **Cruise**. The same visitor’s continued presence alone cannot restart Observe. |
| Forage | Capture, miss, abandoned pursuit or loss of prey → **Cruise**. |
| Surface | Successful breath → **Rest** if the whale chooses to rest, otherwise **Cruise**. A failed breath leaves the whale in **Surface**. |
| Rest | End of surface rest → **Cruise**. Choosing sleep with sufficient air and room to hang upright → **Sleep**. |
| Sleep | Waking naturally or losing clearance → **Cruise** if air permits. |
| Flee | Danger clears → **Cruise** if air permits. After initial escape, a defensive opportunity against a pursuing attacker’s boat → **Defend**. |
| Defend | One strike completes, is cancelled or loses its target → **Flee**. Another strike requires a new opportunity. |
| Dying | Death roll ends → **DeadFloat**. |
| DeadFloat | Terminal state. |
