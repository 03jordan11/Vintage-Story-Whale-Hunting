# Sperm whale properties

The proposed whale inherits from Vintage Story’s `EntityAgent`. These five properties describe its physical condition. The [state machine](SPERM-WHALE-STATE-MACHINE.md) defines its behavior.

| Property | Purpose | Source |
| --- | --- | --- |
| Health | How much damage the whale can sustain | Reuse vanilla `EntityBehaviorHealth`. |
| Saturation | How full the whale is and when it needs to forage | Custom nutrition behavior. |
| Oxygen | How long the whale can stay submerged | Custom breathing behavior that checks air at the blowhole. |
| Stamina | Energy available for swimming, fleeing and defending | Custom stamina behavior. |
| Body condition | Long-term nutritional health that may affect carcass yield | Custom nutrition behavior, based on vanilla animal weight. |

Two additional properties come from vanilla. Configure **weight** for physical mass and inherit **HerdId** from `EntityAgent` for pod membership.

## Proposed architecture

```text
EntitySpermWhale → EntityWhale → EntityAgent
├── EntityBehaviorHealth          (vanilla)
├── EntityBehaviorWhaleBreathing  (custom)
├── EntityBehaviorWhaleNutrition  (custom)
├── EntityBehaviorWhaleStamina    (custom)
└── WhaleStateMachine             (shared by whale species)
```
