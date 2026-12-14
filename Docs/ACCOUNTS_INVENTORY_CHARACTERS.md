# StandYou account, inventory and character foundation

This milestone adds Unity C# data and persistence foundations.

## Included
- Player profile model: account ID, username, level, XP, match stats, coins and selected character.
- Local profile store using Unity persistent data path.
- ScriptableObject item definitions with item type, rarity, icon and preview prefab references.
- Inventory with ownership, quantities, equip-by-item-type and local JSON persistence.
- ScriptableObject character definitions and a character selection service.
- Wallet with local currency balance operations.

## Unity setup
1. Create a scene and add an empty GameObject named `StandYouSystems`.
2. Add `StandYouLocalAccountStore`, `StandYouInventory`, `StandYouWallet` and `StandYouCharacterSelection`.
3. Assign the account store reference to the wallet and character selection components.
4. Create item assets using **Assets > Create > StandYou > Inventory Item** and add them to the inventory catalog.
5. Create character assets using **Assets > Create > StandYou > Character** and add them to the character list.
6. Build UI screens that call these services.

## Important limitations
These are local prototype systems, not production online accounts. Profile and inventory JSON files are stored on the player's device and can be edited by that player. Do not use this storage for competitive rankings, purchases, valuable item ownership, passwords or authentication tokens.

A real shared account system, friends list, cloud inventory, matchmaking and economy require a trusted backend with secure authentication, server-side validation, database storage and anti-cheat protections. The client must never decide authoritative currency or item ownership in a live online game.
